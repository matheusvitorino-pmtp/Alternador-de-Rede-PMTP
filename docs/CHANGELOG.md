# Changelog — Alternador de Rede PMTP

## 1.1.0 — 04/12/2026

### Interface

- Redesign visual completo inspirado no Fluent Design e no Windows 11.
- Cabeçalho institucional mais compacto, com brasão, DTI, versão e identificação de uso interno.
- Painel de status da conexão com perfil, IP, gateway, DNS, DHCP, proxy e estado do serviço.
- Indicadores visuais para operacional, configuração incompleta, serviço indisponível e processamento.
- Cartões de perfil redesenhados, com ícone, descrição, informações principais de rede e destaque de seleção.
- Rodapé reorganizado com ações secundárias discretas e botão **Aplicar perfil** em destaque.
- Tela de configuração administrativa com navegação lateral entre os perfis Prefeitura e Casa.
- Editor de perfil dividido em seções de identificação, IPv4, DNS e proxy.
- Campos manuais continuam desabilitados automaticamente no modo DHCP.
- Janela de autenticação do proxy redesenhada e integrada à identidade visual.
- Carregamento do status e dos perfis em segundo plano, sem bloquear a janela.
- Componentes visuais reutilizáveis: ModernCard, ModernButton, StatusBadge, SectionPanel, ModernTextBox, ModernComboBox, IconDisc e BusyIndicator.

### Preservado

- Arquitetura do serviço Windows e protocolo Named Pipe.
- Formato do `config.json` e identificadores dos perfis.
- Lógica de aplicação de IP, DNS, gateway e proxy.
- Mecanismo de atualização, login de proxy e verificação SHA-256.
- Elevação administrativa da configuração e permissões existentes.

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

### Corrigido

- Perfil Casa passa a aplicar DHCP em todos os adaptadores físicos.
- Ícone do brasão na janela principal e na configuração.
- Pacote MSI com fornecedor institucional.

## 1.0.0 — 04/12/2026

- Primeira versão do Alternador de Rede PMTP.
