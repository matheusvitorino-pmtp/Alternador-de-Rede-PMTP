# Manual do administrador — Alternador de Rede PMTP

Este manual é para a equipe de TI que instala e configura o aplicativo.

![Configuração da TI](img/configuracao.png)

## 1. Pré-requisitos

- Windows 7 SP1, 8.1, 10 ou 11 (x86/x64).
- .NET Framework 4.0 ou superior. Windows 10/11 já possui.
- Conta de administrador local para instalar e configurar.
- O computador precisa estar na rede da Prefeitura no momento da configuração inicial, para capturar o IP/DNS corretos.

## 2. Compilar (se necessário)

Na pasta do projeto, abra o PowerShell e execute:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Clean
powershell -ExecutionPolicy Bypass -File .\build-msi.ps1 -Clean
```

Saída:

```text
bin\AlternadorRedePMTP.exe
bin\AlternadorRedePMTP.Service.exe
AlternadorRedePMTP.zip
dist\AlternadorRedePMTP-1.0.1.msi
```

O build usa o `csc.exe` do .NET Framework já instalado. O MSI usa o WiX Toolset 3.14; o script baixa as binários em `tools\wix314` se necessário. Não é necessário Visual Studio.

## 3. Instalar

### Opção A — MSI (recomendada)

Dê duplo clique em `dist\AlternadorRedePMTP-1.0.1.msi` ou execute:

```powershell
msiexec /i .\dist\AlternadorRedePMTP-1.0.1.msi
```

O MSI:

- instala em `C:\Program Files (x86)\AlternadorRedePMTP`;
- cria `C:\ProgramData\AlternadorRedePMTP\config.json` se ainda não existir;
- registra o serviço `AlternadorRedePMTP` como automático;
- inicia o serviço;
- cria atalhos no menu Iniciar e na área de trabalho pública;
- preserva a configuração em upgrades e na desinstalação.

Para instalar em silêncio:

```powershell
msiexec /i .\dist\AlternadorRedePMTP-1.0.1.msi /qn
```

### Opção B — Script PowerShell

1. Copie a pasta `bin` ou o ZIP para o computador.
2. Abra o **PowerShell como administrador**.
3. Execute:

```powershell
powershell -ExecutionPolicy Bypass -File .\Instalar.ps1
```

O script:

- copia os arquivos para `C:\Program Files\AlternadorRedePMTP`;
- cria `C:\ProgramData\AlternadorRedePMTP\config.json`;
- restringe a escrita da configuração a administradores/SYSTEM;
- cria e inicia o serviço `AlternadorRedePMTP`;
- cria atalhos na área de trabalho e no menu Iniciar.

Verifique:

```powershell
sc.exe query AlternadorRedePMTP
```

O estado deve ser `RUNNING`.

## 4. Configurar os perfis

1. Abra **Alternador de Rede PMTP**.
2. Clique em **Configurar**. O Windows pedirá UAC.
3. Aba **Prefeitura**:
   - Clique em **Capturar rede atual** (rodapé) ou **Capturar configuração atual** (dentro do formulário).
   - Confira o IP, a máscara, o gateway e os DNS capturados.
   - Se o computador estiver em DHCP e a rede corporativa exigir IP fixo, mude o modo para **IP fixo** e preencha os dados.
   - Confira o proxy. O padrão é `192.168.9.119:8080`.
   - O **Filtro do adaptador** pode ficar vazio ou conter parte da descrição do adaptador (ex.: `Realtek`).
4. Aba **Casa**:
   - Modo **DHCP**.
   - Proxy desmarcado.
5. Clique em **Salvar**.
6. Volte à tela principal e clique em **Atualizar**.

### Capturar a rede atual

O botão lê o adaptador ativo (Ethernet ou Wi-Fi) e preenche:

- IP;
- máscara;
- gateway;
- DNS 1 e DNS 2;
- tipo de adaptador;
- filtro do adaptador.

Ele **não altera** a rede. É somente leitura.

Se o computador estiver em DHCP, o modo capturado será DHCP. Ajuste manualmente se a Prefeitura exigir IP fixo.

### Proxy

O proxy é aplicado em dois níveis:

- **WinINet/HKCU** (Edge, Chrome, IE): aplicado pela interface;
- **WinHTTP/HKLM** (serviços): aplicado pelo serviço.

O app **não armazena senha de proxy**. Se o Squid pedir autenticação, o navegador exibirá o prompt; o usuário deve usar a própria conta/senha.

### Firefox

O Firefox não usa o proxy do Windows por padrão. Use o botão **Preparar Firefox** no rodapé da configuração. Ele grava uma política em:

```text
C:\Program Files\Mozilla Firefox\distribution\policies.json
```

Depois, feche e abra o Firefox. Se o Firefox estiver instalado em outro caminho, configure manualmente para usar as configurações de proxy do sistema.

## 4.1 Atualizações

O botão **Atualizações** na tela principal consulta o `version.json` do repositório pela API do GitHub, com fallback para o arquivo bruto:

```text
https://api.github.com/repos/matheusvitorino-pmtp/Alternador-de-Rede-PMTP/contents/version.json?ref=main
```

Se a versão do manifesto for maior que a instalada, o aplicativo baixa o MSI, confere o SHA-256 e abre o instalador. O Windows pedirá elevação uma vez. A configuração é preservada.

Para publicar uma nova versão:

1. Altere a versão em `src/UI/AssemblyInfo.cs`, `src/Service/AssemblyInfo.cs` e `build-msi.ps1`.
2. Gere o MSI.
3. O `build-msi.ps1` atualiza `version.json` com a nova versão, URL e SHA-256.
4. Publique o MSI em `dist` e o `version.json` no `main` do GitHub.

## 5. Testar

1. Na tela principal, selecione **Prefeitura** e clique em **Aplicar perfil**.
2. Confirme:
   - IP/gateway/DNS corretos;
   - proxy WinHTTP configurado;
   - Edge/Chrome abrindo sites;
   - sistemas internos acessíveis.
3. Selecione **Casa** e teste em uma rede particular (ou apenas confirme a mudança para DHCP).
4. Volte para **Prefeitura**.

> Faça o primeiro teste em uma máquina de laboratório ou em uma máquina que possa ficar sem rede por alguns minutos. A troca de IP pode interromper conexões abertas.

## 6. Atualizar

1. Pare o serviço:

```powershell
Stop-Service AlternadorRedePMTP
```

2. Substitua os arquivos em `C:\Program Files\AlternadorRedePMTP` pela nova versão.
3. Inicie o serviço:

```powershell
Start-Service AlternadorRedePMTP
```

Ou execute novamente o `Instalar.ps1` (ele recria o serviço e preserva a configuração).

A configuração fica em `C:\ProgramData\AlternadorRedePMTP\config.json` e não é sobrescrita pelo instalador.

## 7. Backup

Copie:

- `C:\ProgramData\AlternadorRedePMTP\config.json`
- `C:\ProgramData\AlternadorRedePMTP\logs\` (se precisar de histórico)

A configuração não contém senhas.

## 8. Desinstalar

### MSI

Use **Aplicativos e recursos** ou:

```powershell
msiexec /x .\dist\AlternadorRedePMTP-1.0.1.msi /qn
```

A configuração e os logs são mantidos. Para remover tudo, apague `C:\ProgramData\AlternadorRedePMTP`.

### Script PowerShell

```powershell
powershell -ExecutionPolicy Bypass -File .\Desinstalar.ps1
```

Por padrão, a configuração e os logs são mantidos. Para remover tudo:

```powershell
powershell -ExecutionPolicy Bypass -File .\Desinstalar.ps1 -RemoveConfig
```

A desinstalação não altera a rede atual. Se a máquina estiver no perfil Prefeitura, ela continuará com IP fixo/proxy até que alguém altere manualmente ou reinstale.

## 9. Diagnóstico

### Sem alterar a rede

```powershell
& 'C:\Program Files\AlternadorRedePMTP\AlternadorRedePMTP.Service.exe' --diagnose
```

Mostra:

- caminho da configuração;
- validação;
- perfis;
- adaptador escolhido;
- consulta WMI;
- estado atual.

### Serviço em modo console

```powershell
& 'C:\Program Files\AlternadorRedePMTP\AlternadorRedePMTP.Service.exe' --console
```

Útil para testar o pipe sem instalar o serviço. Pressione ENTER para encerrar.

### Logs

- Serviço: `C:\ProgramData\AlternadorRedePMTP\logs\service-AAAAMMDD.log`
- Interface: `%LOCALAPPDATA%\AlternadorRedePMTP\ui-AAAAMMDD.log`

## 10. Problemas comuns

| Sintoma | Causa provável | Ação |
|---|---|---|
| "Serviço indisponível" | Serviço não instalado/parado | `sc.exe query`; iniciar ou reinstalar |
| "Configuração incompleta" | IP/gateway vazios ou inválidos | Abrir Configurar e capturar/preencher |
| "Nenhum adaptador físico ativo" | Cabo/Wi-Fi desconectado ou filtro errado | Verificar link e filtro do adaptador |
| Proxy não funciona | Proxy exige autenticação ou política sobrescreve | Testar no navegador; verificar GPO/política |
| Firefox continua sem internet em casa | Proxy manual no Firefox | Usar **Preparar Firefox** ou configurar proxy do sistema |
| Sem internet em casa | Perfil Prefeitura ativo | Trocar para Casa |
| Sem rede na Prefeitura | Perfil Casa ativo e rede sem DHCP | Trocar para Prefeitura |
| "Acesso negado" ao salvar | Configuração sem UAC | Abrir Configurar e aceitar a elevação |

## 11. Segurança

- A configuração é protegida por ACL; usuários comuns não escrevem nela.
- O modo administrador exige UAC.
- O serviço só aplica perfis previstos; não aceita IP/proxy arbitrário pelo pipe.
- Não há assinatura digital nesta versão. Para um parque maior, ver a seção de evolução no plano do projeto.
- O app não gerencia senhas de proxy.

## 12. Identidade visual

O aplicativo usa o verde institucional e o brasão da Prefeitura de Três Pontas:

- cabeçalho verde escuro;
- brasão no cabeçalho;
- ícone do executável com o brasão;
- botões e seleção em verde.

Para trocar o brasão:

1. Substitua `src\UI\assets\brasao.png` (PNG com transparência).
2. Gere o ícone:

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\make-icon.ps1
```

3. Recompile.
