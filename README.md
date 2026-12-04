# Alternador de Rede PMTP

Aplicativo interno da Prefeitura de Três Pontas para alternar o computador entre dois perfis de rede:

- **Prefeitura**: IPv4 fixo, DNS interno e proxy `192.168.9.119:8080`.
- **Casa**: IPv4/DNS por DHCP e proxy desligado.

A TI configura os perfis. O usuário abre o atalho, escolhe o cartão e clica em **Aplicar perfil**.

![Tela principal](docs/img/tela-principal.png)

**Fornecedor:** Prefeitura Municipal de Três Pontas — DTI.

## Identidade visual

- Verde institucional escuro no cabeçalho e nos botões.
- Brasão da Prefeitura de Três Pontas no cabeçalho.
- Ícone do executável com o brasão.
- Fonte e layout em português.

## Como funciona

- A interface roda com o token do usuário e aplica o proxy do navegador (HKCU/WinInet).
- O serviço Windows `AlternadorRedePMTP` roda como `LocalSystem` e aplica IPv4, DNS e WinHTTP.
- Assim o usuário troca de perfil sem UAC.
- A configuração fica em `C:\ProgramData\AlternadorRedePMTP\config.json`.
- O serviço só aceita perfis existentes na configuração; não aceita IP/proxy arbitrário pelo pipe.

## Download

- **MSI (recomendado):** [`dist/AlternadorRedePMTP-1.0.2.msi`](dist/AlternadorRedePMTP-1.0.2.msi)
- **Pacote ZIP (script):** [`dist/AlternadorRedePMTP-1.0.2.zip`](dist/AlternadorRedePMTP-1.0.2.zip)
- Hashes: [`dist/SHA256-MSI.txt`](dist/SHA256-MSI.txt) e [`dist/SHA256.txt`](dist/SHA256.txt)

## Requisitos

- Windows 7 SP1, 8.1, 10 ou 11 (x86/x64).
- .NET Framework 4.0 ou superior (Windows 10/11 já possui).
- Conta de administrador para instalar e configurar.

## Compilar

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Clean
powershell -ExecutionPolicy Bypass -File .\build-msi.ps1 -Clean
```

Saída:

```text
bin\AlternadorRedePMTP.exe
bin\AlternadorRedePMTP.Service.exe
AlternadorRedePMTP.zip
dist\AlternadorRedePMTP-1.0.2.msi
```

O build usa o `csc.exe` do .NET Framework instalado no Windows. O MSI usa o WiX Toolset 3.14; o `build-msi.ps1` baixa as binários em `tools\wix314` se ainda não existirem.

## Instalar

### Opção A — MSI (recomendada)

Dê duplo clique em:

```text
dist\AlternadorRedePMTP-1.0.2.msi
```

Ou, em silêncio:

```powershell
msiexec /i .\dist\AlternadorRedePMTP-1.0.2.msi /qn
```

O MSI é por máquina, instala em `C:\Program Files (x86)\AlternadorRedePMTP`, registra o serviço, cria a configuração em `C:\ProgramData\AlternadorRedePMTP` e cria atalhos no menu Iniciar e na área de trabalho pública. A configuração existente não é sobrescrita em upgrades, e permanece após a desinstalação.

### Opção B — Script PowerShell

1. Copie a pasta `bin` ou o ZIP para o computador.
2. Abra o PowerShell **como administrador**.
3. Execute:

```powershell
powershell -ExecutionPolicy Bypass -File .\Instalar.ps1
```

O script copia os arquivos para `C:\Program Files\AlternadorRedePMTP`, cria a configuração, ajusta as permissões, registra o serviço e cria os atalhos.

Verifique:

```powershell
sc.exe query AlternadorRedePMTP
```

## Configurar

1. Abra o **Alternador de Rede PMTP**.
2. Clique em **Configurar** (UAC).
3. Na aba **Prefeitura**, clique em **Capturar rede atual**.
4. Confira IP, máscara, gateway, DNS e proxy.
5. Na aba **Casa**, mantenha **DHCP** e proxy desmarcado.
6. Clique em **Salvar**.
7. Volte à tela principal e clique em **Atualizar**.

O proxy padrão é `192.168.9.119:8080`. O app **não armazena senha de proxy**; se o Squid pedir autenticação, o navegador exibirá o prompt.

O botão **Preparar Firefox** grava uma política para o Firefox usar o proxy do sistema. Feche e abra o Firefox depois.

## Usar

1. Abra o atalho.
2. Selecione **Prefeitura** ou **Casa**.
3. Clique em **Aplicar perfil** e confirme.

O proxy do usuário (Edge/Chrome/IE) é aplicado pela interface. IP/DNS/WinHTTP são aplicados pelo serviço.

## Atualizações

O botão **Atualizações** consulta o arquivo `version.json` no GitHub. Se houver versão mais nova:

1. mostra a versão e as notas;
2. baixa o MSI;
3. confere o SHA-256;
4. inicia o instalador e fecha o aplicativo.

A instalação do MSI pede elevação do Windows uma vez. Depois de concluir, abra o aplicativo novamente. A configuração é preservada.

## Serviço, configuração e logs

```powershell
sc.exe query AlternadorRedePMTP
```

- Configuração: `C:\ProgramData\AlternadorRedePMTP\config.json`
- Estado: `C:\ProgramData\AlternadorRedePMTP\state.json`
- Logs do serviço: `C:\ProgramData\AlternadorRedePMTP\logs`
- Logs da interface: `%LOCALAPPDATA%\AlternadorRedePMTP`

Diagnóstico sem alterar a rede:

```powershell
& 'C:\Program Files\AlternadorRedePMTP\AlternadorRedePMTP.Service.exe' --diagnose
```

Modo console do serviço:

```powershell
& 'C:\Program Files\AlternadorRedePMTP\AlternadorRedePMTP.Service.exe' --console
```

## Desinstalar

### MSI

Use **Aplicativos e recursos** do Windows ou:

```powershell
msiexec /x .\dist\AlternadorRedePMTP-1.0.2.msi /qn
```

A configuração e os logs são mantidos. Para remover tudo, apague manualmente `C:\ProgramData\AlternadorRedePMTP`.

### Script PowerShell

```powershell
powershell -ExecutionPolicy Bypass -File .\Desinstalar.ps1
```

Por padrão, a configuração e os logs são mantidos. Para remover tudo:

```powershell
powershell -ExecutionPolicy Bypass -File .\Desinstalar.ps1 -RemoveConfig
```

## Documentação

- [Plano do projeto](docs/PLANO-PROJETO.md)
- [Arquitetura](docs/ARQUITETURA.md)
- [Manual do administrador](docs/MANUAL-ADMIN.md)
- [Manual do usuário](docs/MANUAL-USUARIO.md)
- [Testes e validação](docs/TESTES.md)
- [Changelog](docs/CHANGELOG.md)

## Estrutura

```text
src\Shared\   configuração, protocolo, logs e informações de rede
src\Service\  serviço Windows, pipe, WMI e WinHTTP
src\UI\       WinForms, editor, proxy do usuário, brasão e tema
docs\         plano, arquitetura, manuais e testes
tools\        geração do ícone a partir do brasão
```

## Limitações desta versão

- Sem assinatura digital da configuração; a proteção é ACL + modo administrador.
- Não armazena senha de proxy.
- Um adaptador por perfil.
- Sem roaming entre sub-redes corporativas diferentes.
- Sem atualização automática.
- Firefox depende de política ou configuração manual.
- O app é uma ferramenta de conveniência/padronização, não um controle de segurança contra usuário mal-intencionado.

## Repositório

https://github.com/matheusvitorino-pmtp/Alternador-de-Rede-PMTP

**Uso interno — Prefeitura de Três Pontas / DTI.**
