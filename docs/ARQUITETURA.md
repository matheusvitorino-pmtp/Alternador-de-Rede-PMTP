# Arquitetura — Alternador de Rede PMTP

## 1. Visão geral

O Alternador de Rede PMTP é um aplicativo interno para Windows que troca o computador entre dois perfis de rede:

- **Prefeitura**: IPv4 fixo, DNS interno e proxy `192.168.9.119:8080`.
- **Casa**: IPv4/DNS por DHCP e proxy desligado.

A TI configura os perfis. O usuário escolhe o cartão e clica em **Aplicar perfil**.

O aplicativo foi feito para poucas máquinas, sem servidor próprio. A configuração é um arquivo local; a distribuição pode ser manual, por GPO ou pelo GLPI.

## 2. Componentes

```text
┌─────────────────────────────────────────────────────────────┐
│ Sessão do usuário (token padrão, sem elevação)              │
│                                                             │
│  AlternadorRedePMTP.exe (WinForms)                          │
│   - tela principal e cartões de perfil                      │
│   - editor de configuração (somente via UAC)                │
│   - proxy do usuário (HKCU / WinINet)                       │
│   - notificação InternetSetOption                           │
│   - diagnóstico                                             │
└──────────────────────────┬──────────────────────────────────┘
                           │ Named pipe + JSON
┌──────────────────────────▼──────────────────────────────────┐
│ Serviço AlternadorRedePMTP (LocalSystem)                    │
│   - valida a configuração                                   │
│   - seleciona o adaptador                                   │
│   - aplica IPv4, DNS, sufixo e WinHTTP                      │
│   - snapshot e rollback                                     │
│   - grava estado e logs                                     │
└──────────────────────────┬──────────────────────────────────┘
                           │
┌──────────────────────────▼──────────────────────────────────┐
│ C:\ProgramData\AlternadorRedePMTP\                          │
│   config.json   state.json   logs\                          │
└─────────────────────────────────────────────────────────────┘
```

### Por que um serviço?

Usuário padrão não pode alterar IP, DNS ou WinHTTP. O serviço roda como `LocalSystem` e aplica somente perfis previstos na configuração. Assim o usuário troca de perfil sem UAC.

O proxy de navegador (WinINet/HKCU) é aplicado pela interface, pois é uma configuração por usuário e não exige privilégio.

## 3. Fluxo de troca

1. A interface consulta `GetStatus` e `ListProfiles`.
2. O usuário escolhe o perfil e confirma.
3. A interface guarda o proxy atual do usuário (HKCU).
4. A interface envia `ApplyProfile` ao serviço.
5. O serviço valida a configuração, o perfil e o adaptador.
6. O serviço guarda um snapshot da configuração de máquina.
7. O serviço aplica:
   - IP fixo ou DHCP;
   - gateway;
   - DNS;
   - sufixo DNS;
   - proxy WinHTTP;
   - `ipconfig /flushdns` e, no perfil Prefeitura, `/registerdns`.
8. O serviço verifica IP/gateway/DNS e retorna o resultado.
9. A interface aplica/remove o proxy HKCU e chama `InternetSetOption`.
10. A interface mostra o resultado e atualiza o status.
11. Em falha de aplicação, o serviço tenta restaurar o snapshot.

## 4. Estrutura de arquivos

```text
AlternadorRedePMTP\
  build.ps1                       compila com csc.exe do .NET Framework
  Instalar.ps1                    instala serviço, arquivos, ACL e atalhos
  Desinstalar.ps1                 remove serviço e arquivos
  config.exemplo.json             configuração inicial
  README.md
  installer\Product.wxs           definição do MSI (WiX)
  build-msi.ps1                   compila o MSI
  tools\make-icon.ps1             gera o .ico a partir do brasão
  src\Shared\
    AppConfig.cs                  modelo, validação, caminhos
    JsonHelper.cs                 serialização JSON
    Protocol.cs                   contrato UI <-> serviço
    Logger.cs                     logs
    NetworkInfo.cs                leitura de adaptadores/DHCP
  src\Service\
    Program.cs                    entrada do serviço, --console, --diagnose
    ServiceHost.cs                ServiceBase
    PipeServer.cs                 pipe nomeado e comandos
    AdapterSelector.cs            escolha do adaptador
    NetworkApplier.cs             WMI, snapshot, rollback
    WinHttpProxy.cs               proxy WinHTTP
    StatusProvider.cs             estado atual
    StateStore.cs                 último perfil aplicado
  src\UI\
    Program.cs                    entrada da interface, --admin
    MainForm.cs                   tela principal
    AdminForm.cs                  configuração da TI
    ProfileEditor.cs              editor de um perfil
    ProfileCard.cs                cartão de perfil
    ServiceClient.cs              cliente do pipe
    ProxyManager.cs               proxy HKCU/WinInet
    FirefoxPolicy.cs              políticas.json do Firefox
    Branding.cs                   brasão e identidade visual
    Theme.cs                      cores e fontes
    assets\brasao.png             brasão
    assets\brasao.ico             ícone do executável
  docs\
```

## 5. Configuração

Arquivo: `C:\ProgramData\AlternadorRedePMTP\config.json`

Exemplo de campos:

```json
{
  "SchemaVersion": 1,
  "ConfigVersion": 2,
  "PipeName": "AlternadorRedePMTP",
  "Profiles": [
    {
      "Id": "prefeitura",
      "Name": "Prefeitura",
      "Description": "Rede corporativa - IP fixo, DNS interno e proxy",
      "Mode": "static",
      "Ip": "192.168.9.105",
      "Mask": "255.255.255.0",
      "Gateway": "192.168.9.9",
      "Dns1": "192.168.9.22",
      "Dns2": "192.168.9.23",
      "DnsSuffix": "",
      "AdapterType": "ethernet",
      "AdapterMatch": "",
      "ProxyEnabled": true,
      "ProxyServer": "192.168.9.119:8080",
      "ProxyBypass": "<local>;localhost;127.*;10.*;172.16.*;192.168.*",
      "Visible": true
    },
    {
      "Id": "casa",
      "Name": "Casa",
      "Description": "Rede particular - DHCP, sem proxy",
      "Mode": "dhcp",
      "AdapterType": "any",
      "ProxyEnabled": false,
      "Visible": true
    }
  ]
}
```

### Validação

- IP, máscara e gateway são obrigatórios no modo fixo.
- O gateway precisa estar na mesma sub-rede do IP.
- O IP não pode ser endereço de rede/broadcast.
- DNS é opcional, mas se informado precisa ser IPv4 válido.
- Proxy no formato `host:porta`, sem usuário/senha.
- Pelo menos um perfil visível.

### Proteção

Nesta versão não há assinatura digital da configuração. A proteção é:

- ACL do `C:\ProgramData\AlternadorRedePMTP`: usuários só leem; administradores e SYSTEM escrevem;
- edição somente pelo `AlternadorRedePMTP.exe --admin`, que exige UAC;
- o serviço só aceita IDs de perfil existentes na configuração.

Para um parque maior, a evolução prevista é configurar assinatura digital e geração centralizada (ver `PLANO-PROJETO.md`).

## 6. Protocolo do pipe

Pipe: `\\.\pipe\AlternadorRedePMTP`

Uma requisição JSON por conexão:

```json
{ "Command": "applyprofile", "ProfileId": "casa", "UserName": "usuario" }
```

Resposta:

```json
{
  "Ok": true,
  "Message": "Perfil \"Casa\" aplicado.",
  "Detail": "Adaptador: Ethernet...",
  "Status": { },
  "Profiles": [ ]
}
```

Comandos:

| Comando | Função |
|---|---|
| `ping` | Teste |
| `getstatus` | Estado atual da máquina |
| `listprofiles` | Perfis visíveis |
| `applyprofile` | Aplica um perfil |
| `reloadconfig` | Valida a configuração novamente |

O pipe tem ACL para usuários autenticados, SYSTEM e Administradores. O serviço não expõe comandos arbitrários.

## 7. Aplicação de rede

### Adaptador

- Considera Ethernet e Wi-Fi físicos com link ativo.
- Ignora adaptadores virtuais, VPN, loopback, Hyper-V, VMware, Bluetooth etc.
- `AdapterType`: `ethernet`, `wifi` ou `any`.
- `AdapterMatch`: texto contido na descrição/nome (opcional).
- Se houver mais de um candidato, prefere o que tem gateway padrão e Ethernet.

### IPv4/DNS

- Usa WMI `Win32_NetworkAdapterConfiguration`.
- Fixo: `EnableStatic`, `SetGateways`, `SetDNSServerSearchOrder`, `SetDNSDomain`.
- DHCP: `EnableDHCP`, limpeza de DNS/sufixo, `RenewDHCPLease`.
- Snapshot antes da troca; rollback em caso de exceção.

### Proxy

- **WinINet/HKCU**: `ProxyEnable`, `ProxyServer`, `ProxyOverride`; remove `AutoConfigURL`; `InternetSetOption`.
- **WinHTTP/HKLM**: `netsh winhttp set proxy` ou `reset proxy`.
- **Firefox**: botão administrativo grava `policies.json` com `ProxySettings.Mode = "system"`.

## 8. Identidade visual

- Verde institucional escuro no cabeçalho e botão principal.
- Brasão da Prefeitura de Três Pontas no cabeçalho e no ícone do executável.
- Cores:
  - primário `#0F5132`;
  - destaque `#198754`;
  - fundo `#F3F7F4`;
  - seleção `#E8F3EC`.
- O brasão fica embutido no executável como recurso (`brasao.png`) e o ícone é gerado por `tools\make-icon.ps1`.

## 9. Build

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Clean
powershell -ExecutionPolicy Bypass -File .\build-msi.ps1 -Clean
```

O primeiro script usa `csc.exe` do .NET Framework 4.0 e gera:

- `bin\AlternadorRedePMTP.exe`
- `bin\AlternadorRedePMTP.Service.exe`
- `AlternadorRedePMTP.zip`

O segundo usa WiX Toolset 3.14 (baixado automaticamente para `tools\wix314`) e gera:

- `dist\AlternadorRedePMTP-1.0.3.msi`

## 10. Instalação

### MSI

O MSI é a forma recomendada. Ele:

- instala em `C:\Program Files (x86)\AlternadorRedePMTP`;
- cria `C:\ProgramData\AlternadorRedePMTP`;
- aplica ACL (SYSTEM/Administradores full, Usuários leitura no arquivo);
- registra o serviço `AlternadorRedePMTP` como automático;
- mantém a configuração em upgrades e na desinstalação.

O serviço, ao iniciar, cria os atalhos no menu Iniciar público e na área de trabalho pública.

### Script PowerShell

```powershell
powershell -ExecutionPolicy Bypass -File .\Instalar.ps1
```

O script copia para `C:\Program Files\AlternadorRedePMTP`, cria a configuração, aplica ACL, registra o serviço e cria atalhos.

## 11. Limitações atuais

- Um adaptador por perfil.
- Sem roaming entre sub-redes corporativas diferentes.
- Sem assinatura digital da configuração.
- Sem armazenamento de senha de proxy.
- Firefox depende de política ou configuração manual.
- Sem atualização automática; atualização por substituição do executável/serviço.

## 12. Próximos passos recomendados

1. Validar a troca real em uma máquina de teste (IP fixo/DHCP e proxy).
2. Configurar SSO (Kerberos/NTLM) no Squid, se possível.
3. Criar política de Firefox via GPO para o domínio.
4. Avaliar DHCP com reservas para eliminar IP fixo por máquina.
5. Se o parque crescer, implementar configuração assinada e geração centralizada.
