# Testes — Alternador de Rede PMTP

## Versão 1.1.0

### Interface principal

- [x] Janela principal abre sem erros com a nova identidade visual.
- [x] Cabeçalho exibe brasão, título, DTI, versão e indicação de uso interno.
- [x] Painel de status carrega perfil, IP, gateway, DNS, DHCP, proxy e serviço.
- [x] Estado de configuração incompleta é exibido com aviso visual.
- [x] Cartões Prefeitura e Casa exibem ícone, descrição e informações de rede.
- [x] Seleção de perfil funciona por clique e atualiza o destaque visual.
- [x] Layout permanece utilizável no tamanho mínimo da janela (900 × 700).
- [x] Rodapé mantém versão, link **atualizar**, Diagnóstico e ações secundárias.
- [x] Botão **Aplicar perfil** permanece como ação principal.
- [x] Link **atualizar** abre a janela de autenticação do proxy quando o proxy responde 407.

### Configuração administrativa

- [x] Configuração exige elevação administrativa.
- [x] Navegação entre os perfis Prefeitura e Casa funciona.
- [x] Aba Casa exibe os campos manuais desabilitados no modo DHCP.
- [x] Identificação, IPv4, DNS e Proxy permanecem editáveis conforme o modo.
- [x] Capturar rede atual e Preparar Firefox continuam disponíveis.
- [x] Salvamento, validações e cancelamento preservados.

### Compatibilidade e integração

- [x] Compilação com o `csc.exe` do .NET Framework 4.0.
- [x] Serviço Windows, Named Pipe e formato do `config.json` inalterados.
- [x] Atualização por MSI e verificação SHA-256 inalteradas.
- [x] Ícone do brasão preservado na janela e no executável.

### Pendências de campo

- [ ] Validar a troca para **Casa** na máquina `192.168.9.47`, conferindo `ipconfig /all`.
- [ ] Validar o login real do proxy com credenciais válidas e a conclusão da atualização.
- [ ] Validar a instalação do MSI 1.1.0 em máquina limpa.

As versões anteriores não contêm o redesign visual nem todas as correções atuais.
