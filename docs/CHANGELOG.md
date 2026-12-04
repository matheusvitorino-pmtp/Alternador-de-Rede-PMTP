# Changelog — Alternador de Rede PMTP

## 1.0.3 — 04/12/2026

### Corrigido

- Verificação de atualização no GitHub com **TLS 1.2**, corrigindo o erro “Não foi possível criar um canal seguro para SSL/TLS”.
- Compatibilidade com o .NET Framework 4.0 no parâmetro de segurança de transporte.

## 1.0.2 — 04/12/2026

### Adicionado

- Versão e link **atualizar** no canto inferior esquerdo, no estilo da referência visual.
- Login de proxy sob demanda ao verificar/baixar atualizações:
  - tenta autenticação integrada do Windows;
  - se o proxy responder 407, abre uma janela para usuário/senha;
  - a senha não é armazenada.
- Consulta de atualização pela API do GitHub, com fallback para o `version.json` bruto.

### Corrigido

- Ícone do brasão na janela principal e na configuração.
- DHCP aplicado em todos os adaptadores físicos no perfil Casa.
- Cache do manifesto de atualização.

## 1.0.1 — 04/12/2026

### Adicionado

- Botão **Atualizações** no aplicativo:
  - consulta o manifesto `version.json` no GitHub;
  - compara a versão instalada;
  - baixa o MSI, confere o SHA-256 e inicia a instalação.
- Ícone do brasão aplicado também na janela e no executável, não apenas no cabeçalho.

### Corrigido

- Perfil **Casa** agora aplica DHCP em **todos os adaptadores físicos** (Ethernet e Wi-Fi), não apenas em um. Isso corrige o caso de notebook com cabo e Wi-Fi em que o Ethernet permanecia com IP fixo.
- `ipconfig /release` e `/renew` recebem mais tempo para concluir a renovação DHCP.
- Melhor identificação de adaptadores sem IPv4 durante a troca para DHCP.

## 1.0.0 — 04/12/2026

Primeira versão interna.

### Adicionado

- Aplicativo WinForms com dois perfis: Prefeitura e Casa.
- Identidade visual da Prefeitura de Três Pontas:
  - verde institucional escuro;
  - brasão no cabeçalho;
  - ícone do executável com o brasão.
- Serviço Windows `AlternadorRedePMTP` para aplicar IP/DNS/WinHTTP sem UAC.
- Aplicação de IPv4 fixo e DHCP.
- Aplicação de DNS e sufixo.
- Proxy WinINet por usuário (Edge/Chrome/IE).
- Proxy WinHTTP por máquina.
- Bypass de proxy.
- Snapshot e rollback em caso de falha.
- Estado do último perfil e logs.
- Editor de configuração com captura da rede atual.
- Botão para preparar o Firefox (`policies.json`).
- Instalador MSI (WiX 3.14), com serviço, ACL, configuração persistente e atalhos.
- Instalador e desinstalador PowerShell (alternativa).
- Script de build com `csc.exe` e geração de ZIP.
- Script de build do MSI.
- Diagnóstico por linha de comando (`--diagnose`) e modo console (`--console`).
- Documentação: plano, arquitetura, manual do administrador, manual do usuário e testes.

### Limitações conhecidas

- Sem assinatura digital da configuração.
- Sem senha de proxy armazenada.
- Um adaptador por perfil.
- Sem roaming entre sub-redes corporativas.
- Sem atualização automática.
- Firefox depende de política ou configuração manual.
