# Projeto "Rede Fácil" — Alternador de Perfil de Rede e Proxy

**Prefeitura Municipal — documento de planejamento**

| Item | Valor |
|---|---|
| Versão | 1.0 (proposta para validação) |
| Data | 04/12/2026 |
| Nome provisório | Rede Fácil |
| Órgão responsável | TI / Infraestrutura |
| Público-alvo | Diretoria de TI, rede, segurança, suporte e desenvolvimento |
| Status | Planejamento — nenhum código foi desenvolvido |

---

## 1. Resumo executivo

Hoje a Prefeitura usa o NetSetMan para alternar o computador entre a rede corporativa (IPv4 fixo e DNS interno) e a rede particular (DHCP, sem configuração). O NetSetMan resolve a troca de IP e DNS, mas **não altera o proxy**. Na Prefeitura o acesso à internet passa pelo proxy HTTP `192.168.9.119:8080`; fora dela esse proxy não existe. O resultado é conhecido:

- ao chegar em casa, o usuário fica sem internet ou precisa mexer manualmente no proxy;
- ao voltar para a Prefeitura, o proxy desligado impede acesso a sites e serviços;
- cada troca manual gera chamado, erro e retrabalho;
- o Firefox, que também tem configuração própria de proxy, piora o cenário.

A proposta é criar um aplicativo próprio da Prefeitura, instalado uma vez, com **dois perfis prontos: "Prefeitura" e "Casa"**. A TI configura IP, máscara, gateway, DNS e proxy; o usuário final apenas clica no perfil desejado. Um serviço Windows privilegiado aplica as configurações sem pedir senha de administrador, uma configuração assinada digitalmente impede que o usuário invente IP ou proxy, e cada troca fica registrada para auditoria e suporte.

O levantamento de 30/11/2026 aponta **587 computadores ativos**, sendo **80 notebooks**, **34 Windows 7**, **1 Windows 8.1** e, no recorte de edições, **26 Windows Home** (sem GPO). Isso influencia duas decisões importantes: usar uma tecnologia compatível com o parque legado e ter uma implantação que funcione também fora do domínio, via GLPI.

**Recomendação:** desenvolver o MVP em 8 semanas, com piloto de 15 máquinas e rollout em ondas. O projeto não é apenas um EXE: é um pequeno produto interno com configuração assinada, serviço, instalador, gerador de configuração por máquina, documentação e processo de manutenção.

---

## 2. Contexto e problema

### 2.1 Cenário atual

| Contexto | Rede | IP/DNS | Proxy |
|---|---|---|---|
| Prefeitura | Corporativa | IPv4 fixo, gateway e DNS internos | `192.168.9.119:8080` |
| Casa | Particular | DHCP | Não existe / deve ficar desligado |

- O NetSetMan atende bem a troca de IP/DNS, mas não o proxy.
- A auditoria de proxy de 02/12/2026 na máquina `GAB-RECEPCAO` (`192.168.9.63`) mostrou:
  - o proxy Squid usa autenticação (realm `"Controle de acesso Internet PMTP"`);
  - Chrome e Edge guardam credenciais de proxy nos perfis dos usuários;
  - o Firefox tinha proxy configurado manualmente (`moz-proxy://192.168.9.119:8080`) em perfis antigos;
  - o Windows Credential Manager não tinha credenciais de proxy;
  - a máquina é compartilhada por vários perfis Windows.
- Isso significa que **não basta trocar o proxy do Windows**: é preciso tratar autenticação, Firefox e perfis múltiplos.
- Há indícios de mais de uma sub-rede corporativa (por exemplo, `192.168.9.x` e `192.168.52.x`), então o IP corporativo **não pode ser um valor único** para toda a Prefeitura.

### 2.2 Dores

1. Usuário em casa sem internet porque o proxy continua ligado.
2. Usuário na Prefeitura sem acesso porque o proxy foi desligado.
3. Configuração manual incorreta de IP, DNS ou proxy.
4. Falta de padrão e de auditoria sobre quem alterou o quê.
5. Suporte gasta tempo explicando passos que deveriam ser automáticos.
6. Firefox e aplicativos com proxy próprio continuam quebrados mesmo quando o Windows está correto.

### 2.3 O que já existe e pode ser reaproveitado

- GLPI 10.0.28 em `192.168.9.16`, com agente instalado na maioria do parque.
- Deploy de pacotes e tarefas pelo GLPI Agent, já usado em rotinas reais.
- Inventário de hardware, sistema operacional e usuários.
- Conhecimento interno de rede, proxy Squid e GPO.
- O NetSetMan pode ser mantido como contingência durante o piloto e removido depois.

---

## 3. Objetivos

### 3.1 Objetivo geral

Disponibilizar um aplicativo mantido pela Prefeitura que permita ao usuário alternar, com segurança e sem privilégios administrativos, entre o perfil de rede da Prefeitura e o perfil de rede particular, aplicando de forma consistente IPv4, DNS e proxy.

### 3.2 Objetivos específicos

- Configuração centralizada pela TI: o usuário não digita IP, DNS ou proxy.
- Troca em no máximo dois cliques, sem UAC e sem senha de administrador.
- Aplicação consistente de IP, máscara, gateway, DNS, sufixo e proxy.
- Proxy aplicado em todas as camadas relevantes: WinINet (Edge/Chrome/IE), WinHTTP (serviços) e Firefox via política.
- Verificação do resultado e reversão automática em caso de falha.
- Registro de auditoria de cada troca.
- Funcionamento offline, inclusive em casa.
- Atualização de configuração sem reinstalar o aplicativo.
- Interface simples, em português, acessível e com diagnóstico para o suporte.
- Implantação por GPO e/ou GLPI, cobrindo também máquinas Home e legadas.

### 3.3 Não objetivos da versão 1

- Gerenciar VPN, firewall, certificados, Wi-Fi ou 802.1X.
- Substituir GPO, GLPI, antivírus ou sistema de inventário.
- Armazenar senhas de proxy.
- Gerenciar proxy de aplicativos que têm configuração própria (Java, Git, npm, Docker etc.), além do que for mapeado.
- Suportar Linux ou macOS.
- Alterar IPv6 por padrão.
- Criar múltiplos perfis por localidade já na primeira versão (a arquitetura deve permitir).
- Dar suporte a roaming entre sub-redes corporativas diferentes na v1: o perfil Prefeitura usa o IP cadastrado para a máquina; se um notebook for levado para outra unidade com outra sub-rede, será necessário um perfil específico (fase 2) ou DHCP local.
- Fazer controle remoto ou executar comandos arbitrários.
- Ser um mecanismo de segurança contra usuário mal-intencionado; o app é uma ferramenta de conveniência e padronização. Bloqueio de proxy exige GPO/firewall/NAC.

---

## 4. Premissas e restrições

| # | Premissa/restrição | Impacto |
|---|---|---|
| P1 | O parque é majoritariamente Windows 10/11, com 34 Windows 7 e 1 Windows 8.1 | Escolha de tecnologia compatível |
| P2 | 80 notebooks, 59 mini PCs e 448 desktops | Suporte a Wi-Fi, dock e múltiplos adaptadores |
| P3 | 26 máquinas Windows Home não recebem GPO | Implantação também por GLPI |
| P4 | O proxy corporativo exige autenticação | Credenciais não serão armazenadas pelo app; depende de SSO ou login no navegador |
| P5 | O IP corporativo varia por máquina/sub-rede | Configuração por máquina, não um IP único |
| P6 | O usuário pode ser administrador local ou usuário padrão | O serviço privilegiado resolve os dois casos |
| P7 | A TI consegue assinar binários e configurações | Necessário certificado de code signing e chave de assinatura de config |
| P8 | O computador pode ficar offline em casa | Configuração e troca devem ser locais |
| P9 | A configuração pode ser atualizada por GPO/GLPI | Não é necessário servidor próprio do app |
| P10 | A troca de perfil é uma ação do usuário | MVP manual; sugestão automática pode vir depois |

---

## 5. Alternativas avaliadas

| Alternativa | Vantagens | Limitações | Decisão |
|---|---|---|---|
| NetSetMan + script para proxy | Baixo desenvolvimento; ferramenta conhecida | Script precisa de admin, pouca UX, sem auditoria, Firefox continua manual, dois mecanismos | Não recomendada como solução final |
| PAC/WPAD automático | Sem instalar app; proxy escolhido por rede | Não troca IP/DNS; suporte a PAC varia; autenticação e fallback imprevisíveis; não resolve o problema inteiro | Pode complementar, mas não substitui |
| GPO com preferências por faixa de IP | Centralizado | GPO não é aplicada em casa; refresh demora; não cobre Home; não troca IP | Não recomendada |
| Aplicativo próprio + serviço (escolhido) | UX simples, sem UAC, auditável, cobre IP/DNS/proxy, funciona offline | Exige desenvolvimento e manutenção | **Escolhida** |
| Mudar a rede corporativa para DHCP com reserva + alternar só proxy | Reduz muito a complexidade | Depende da rede e de mudança operacional; não elimina o proxy | **Oportunidade recomendada**, se viável |
| Solução de mercado | Menos desenvolvimento | Licenciamento, suporte e aderência limitada ao proxy/localidade | Avaliar somente se o custo interno inviabilizar |

> **Oportunidade:** se a rede corporativa puder usar DHCP com reservas por MAC (ou DHCP por sub-rede), o perfil "Prefeitura" fica apenas "DHCP + DNS + proxy ligado". Isso elimina a geração de IP por máquina e reduz boa parte do risco operacional. Vale uma avaliação formal da rede antes de fechar o escopo.

---

## 6. Escopo funcional

### 6.1 Perfis

A versão 1 terá dois perfis visíveis e um perfil de emergência interno.

| Configuração | Prefeitura | Casa | Emergência (interno) |
|---|---|---|---|
| IPv4 | Estático, por máquina | DHCP | DHCP |
| Máscara/gateway | Fixos, por máquina | DHCP | DHCP |
| DNS | Servidores internos, por sub-rede | DHCP | DHCP |
| Sufixo DNS | Interno (se necessário) | Automático/DHCP | Automático |
| Proxy WinINet (usuário) | Ligado | Desligado | Desligado |
| Proxy WinHTTP (máquina) | Ligado | Desligado | Desligado |
| Bypass | Faixas internas e domínios internos | Não se aplica | Não se aplica |
| PAC | Remover, se existir | Remover | Remover |
| Adaptador-alvo | Ethernet física com link | Adaptador físico ativo (Ethernet ou Wi-Fi) | Adaptador físico ativo |
| Pós-troca | Limpar DNS, registrar DNS, notificar | Limpar DNS, notificar | Limpar DNS |

O perfil de emergência não aparece na tela normal; serve para "Rede automática (DHCP, sem proxy)" quando a configuração estiver inválida ou o usuário estiver em uma rede desconhecida.

### 6.2 O que o aplicativo altera

| Item | Onde | Observação |
|---|---|---|
| Endereço IPv4, máscara e gateway | Configuração do adaptador | Estático ou DHCP |
| Servidores DNS e sufixo | Configuração do adaptador | DHCP ou lista fixa |
| Proxy do usuário (WinINet) | `HKCU\Software\Microsoft\Windows\CurrentVersion\Internet Settings` | `ProxyEnable`, `ProxyServer`, `ProxyOverride`, `AutoConfigURL` |
| Proxy de serviços (WinHTTP) | Configuração WinHTTP da máquina | `netsh winhttp` ou API nativa |
| Notificação de mudança | API `InternetSetOption` | Para Edge/Chrome/IE perceberem |
| Cache DNS | `ipconfig /flushdns` / API | Evita resolução antiga |
| Registro DNS | `ipconfig /registerdns` | Ignorar falha fora do domínio |
| Estado do perfil | Registro/HKLM e arquivo de estado | Para reconciliação no logon |

**Não altera:** IPv6, perfis de Wi-Fi, VPN, firewall, rotas estáticas, credenciais, senhas, arquivos de usuário, configurações de navegador além do proxy, mapeamentos de rede e impressoras.

### 6.3 Configuração feita pela TI

O modo administrador deve permitir:

- Criar, editar, duplicar, habilitar/ocultar e ordenar perfis.
- Capturar a configuração atual da máquina como base para um perfil.
- Selecionar o adaptador por tipo/descrição/MAC, com lista dos adaptadores presentes.
- Editar IPv4, máscara, gateway, DNS, sufixo, proxy, bypass e PAC.
- Testar gateway, DNS, porta do proxy, acesso HTTP pelo proxy e URL interna.
- Validar os dados antes de salvar.
- Gerar e assinar a configuração.
- Exportar pacote de configuração para GPO/GLPI.
- Editar a configuração de uma máquina específica (overlay de IP).
- Ver o preview do que será alterado (transparência).
- Registrar quem alterou, quando e qual versão.

O modo administrador exige **elevação (UAC) + chave de assinatura**. Ser administrador local não basta para alterar a configuração válida, porque o serviço só aceita configuração assinada pela TI.

### 6.4 Operação pelo usuário

- Ícone na bandeja e atalho "Rede Fácil".
- Janela com status atual: perfil aplicado, IP, DNS, proxy e última alteração.
- Dois cartões grandes: **Prefeitura** e **Casa**.
- Botão "Aplicar perfil selecionado" (ou clique direto no cartão).
- Confirmação curta antes de aplicar.
- Tela de progresso com checklist:
  - adaptador encontrado;
  - link ativo;
  - IP aplicado;
  - DNS aplicado;
  - proxy configurado;
  - gateway responde;
  - intranet/internet responde.
- Resultado em linguagem simples, com "Tentar novamente", "Desfazer" e "Falar com a TI".
- Detecção de rede da Prefeitura e sugestão de troca.
- Diagnóstico que gera um ZIP para o suporte.
- Primeira execução sem configuração: mensagem "Computador não configurado. Informe a TI o nome da máquina e o MAC".

### 6.5 Detecção e sugestão

- **Detecção da Prefeitura:** combinação de gateway configurado + resolução de nome interno + URL de saúde interna, com timeout curto. Não depender de ping a site público.
- **Detecção de casa/rede desconhecida:** ausência dos sinais corporativos + presença de gateway/DHCP.
- **Sugestão:** ao iniciar, no logon e quando a rede mudar, mostrar aviso:
  - "Rede da Prefeitura detectada. Você está no perfil Casa. Aplicar Prefeitura?"
  - "Você não parece estar na Prefeitura. Mudar para Casa?"
- **Automático:** opcional na versão 2; no MVP, apenas sugerir. Auto-troca pode deixar a máquina sem rede se a detecção errar.
- **Limitação:** se a Prefeitura não tiver DHCP e a máquina estiver no perfil Casa, ela pode não ter IP para detectar a rede corporativa. Nesse caso, o usuário verá "Sem rede" e poderá escolher Prefeitura manualmente. Esse cenário precisa ser validado no piloto.

### 6.6 Auditoria e logs

Registrar por troca:

- data/hora;
- usuário (nome e SID) e sessão;
- computador;
- perfil de origem e destino;
- adaptador utilizado;
- IP/DNS/proxy anteriores e novos (sem senhas);
- resultado (sucesso, falha, reversão);
- código/mensagem de erro;
- duração;
- versão do app e da configuração.

Formato JSONL/CSV local, com rotação (por exemplo, 10 MB × 5 arquivos) e retenção configurável (padrão 90 dias). Eventos críticos também no Event Log do Windows. Exportação para ZIP de diagnóstico.

### 6.7 Atualização de configuração

- Configuração em arquivo assinado, versionado e vinculado à máquina.
- Serviço valida a assinatura, o esquema e a versão antes de aplicar.
- Se a nova configuração for inválida, mantém a última configuração boa e registra o erro.
- Atualização por GPO (máquinas do domínio) e GLPI (Home/legado).
- Não há auto-update do executável na versão 1; atualização do app por MSI. A configuração é atualizada separadamente.

---

## 7. Requisitos

### 7.1 Requisitos funcionais

| ID | Requisito | Prioridade |
|---|---|---|
| RF-01 | TI cria e assina perfis com IP, DNS, proxy e bypass | Must |
| RF-02 | Usuário troca de perfil sem credenciais de administrador | Must |
| RF-03 | Aplicar IPv4 estático ou DHCP no adaptador correto | Must |
| RF-04 | Aplicar DNS estático ou DHCP, com sufixo opcional | Must |
| RF-05 | Aplicar/remover proxy WinINet por usuário | Must |
| RF-06 | Aplicar/remover proxy WinHTTP por máquina | Must |
| RF-07 | Aplicar bypass e remover PAC quando o perfil for Casa | Must |
| RF-08 | Notificar o sistema e os navegadores sobre a mudança | Must |
| RF-09 | Verificar o resultado e reverter em falha de aplicação | Must |
| RF-10 | Registrar auditoria e diagnóstico | Must |
| RF-11 | Detectar rede corporativa e sugerir troca | Should |
| RF-12 | Ícone na bandeja, início automático e janela única | Must |
| RF-13 | Perfil de emergência (DHCP, sem proxy) | Must |
| RF-14 | Suportar múltiplos adaptadores, dock e Wi-Fi | Must |
| RF-15 | Reconciliar o proxy do usuário no logon (máquina compartilhada) | Must |
| RF-16 | Atualizar configuração sem reinstalar o app | Must |
| RF-17 | Exportar diagnóstico para o suporte | Must |
| RF-18 | Restaurar última configuração / desinstalar com segurança | Should |
| RF-19 | Modo administrador com captura da configuração atual | Should |
| RF-20 | Suportar mais de dois perfis no futuro | Should |

### 7.2 Requisitos não funcionais

| ID | Requisito |
|---|---|
| RNF-01 | Windows 7 SP1, 8.1, 10 e 11; x86/x64 conforme inventário |
| RNF-02 | Troca concluída em até 15 segundos no caso normal |
| RNF-03 | Funcionar offline |
| RNF-04 | Sem UAC para o usuário final |
| RNF-05 | Interface em português, simples, acessível por teclado e com alto contraste |
| RNF-06 | Baixo consumo de memória/CPU; sem impacto perceptível no boot |
| RNF-07 | Instalação silenciosa por MSI e desinstalação limpa |
| RNF-08 | Logs com rotação e retenção configurável |
| RNF-09 | Código e build reproduzíveis, com versionamento e documentação |
| RNF-10 | Não depender de internet para aplicar perfil |
| RNF-11 | Compatível com antivírus/EDR e com AppLocker/WDAC |
| RNF-12 | Manutenção simples: configuração separada do binário |

### 7.3 Requisitos de segurança

| ID | Requisito |
|---|---|
| RS-01 | Configuração assinada digitalmente; serviço rejeita config inválida ou adulterada |
| RS-02 | Config vinculada à máquina (hostname/UUID) para evitar cópia indevida |
| RS-03 | Serviço só aceita IDs de perfil previstos; nunca aceita IP/proxy arbitrário do cliente |
| RS-04 | Pipe nomeado com ACL, validação de entrada, limite de tamanho e timeout |
| RS-05 | Nenhuma senha de proxy no app, na configuração ou nos logs |
| RS-06 | Binários assinados e com timestamp |
| RS-07 | Pasta de configuração com ACL restrita; usuários só leem |
| RS-08 | Logs sem conteúdo de navegação e sem credenciais |
| RS-09 | Chave privada de assinatura fora da máquina do usuário (token/HSM/estação da TI) |
| RS-10 | Rotação de chave e revogação documentadas |
| RS-11 | Operações administrativas exigem elevação + chave, não apenas grupo Administradores |
| RS-12 | Log de tentativas negadas (perfil oculto, config inválida, adulteração) |

---

## 8. Arquitetura proposta

### 8.1 Visão geral

```text
┌──────────────────────────────────────────────────────────────┐
│ Sessão do usuário (token padrão, sem elevação)               │
│                                                              │
│  RedeFacil.exe (WPF + bandeja)                               │
│   - mostra status e perfis                                   │
│   - aplica proxy HKCU do usuário                             │
│   - notifica navegadores                                     │
│   - solicita troca ao serviço                                │
└───────────────────────────┬──────────────────────────────────┘
                            │ Named pipe (JSON, ACL)
┌───────────────────────────▼──────────────────────────────────┐
│ Serviço RedeFacil (LocalSystem)                              │
│   - valida config assinada e vínculo da máquina              │
│   - aplica IPv4, DNS, sufixo e WinHTTP                       │
│   - faz snapshot, verifica e reverte                         │
│   - grava auditoria e estado                                 │
└───────────────────────────┬──────────────────────────────────┘
                            │
┌───────────────────────────▼──────────────────────────────────┐
│ C:\ProgramData\Prefeitura\RedeFacil\                         │
│   config.rfconfig (assinado)  |  lastgood  |  logs  |  backup│
└──────────────────────────────────────────────────────────────┘

Administração:
RedeFacil.Admin.exe (elevado + chave)
   → gera/assina config → publica em GPO/GLPI
```

### 8.2 Por que um serviço Windows

Usuários padrão não podem alterar IP, DNS ou WinHTTP. As alternativas seriam:

- pedir UAC a cada troca: ruim de usabilidade e inviável para usuário sem credencial administrativa;
- dar permissões de rede ao usuário: risco de segurança;
- agendar tarefa elevada: funciona, mas é mais frágil e menos auditável que um serviço.

O serviço é o menor componente confiável: roda como `LocalSystem`, não escuta rede, não executa comandos arbitrários e só aplica perfis previamente assinados. A superfície de ataque fica concentrada em um binário pequeno e assinado.

### 8.3 Divisão de responsabilidades

| Componente | Responsabilidade | Privilégio |
|---|---|---|
| `RedeFacil.exe` | UI, bandeja, status, proxy do usuário (HKCU), notificação, diagnóstico | Usuário |
| `RedeFacil.Service.exe` | IP, DNS, sufixo, WinHTTP, snapshot, rollback, estado, auditoria | LocalSystem |
| `RedeFacil.Admin.exe` | Editar/capturar/testar/assinar configuração | Administrador + chave |
| `RedeFacil.ConfigCli.exe` | Geração em lote e assinatura para implantação | Estação segura da TI |
| MSI | Instalar serviço, app, atalhos, pastas, Event Log | Administrador |

**Decisão:** o proxy WinINet é gravado pela UI, pois é `HKCU` e não exige privilégio. O serviço cuida do que é `HKLM`/máquina. Se no futuro for necessário aplicar proxy antes do logon ou em sessões sem UI, o serviço pode usar o token do usuário ativo (`WTSQueryUserToken` + `HKU`) e um helper de notificação; isso fica para a fase 2.

### 8.4 Fluxo de uma troca

1. UI consulta o status do serviço e o estado atual.
2. Usuário escolhe "Casa" e confirma.
3. UI guarda o snapshot do proxy HKCU atual.
4. UI envia `ApplyProfile("casa")` ao serviço.
5. Serviço valida:
   - assinatura e versão da configuração;
   - vínculo com a máquina;
   - existência e visibilidade do perfil;
   - ausência de outra troca em andamento (mutex).
6. Serviço guarda snapshot da configuração de máquina:
   - IPv4/DHCP, DNS, sufixo, WinHTTP.
7. Serviço localiza o adaptador correto e verifica o link.
8. Serviço aplica DHCP (ou estático) e DNS.
9. Serviço aplica/remove WinHTTP.
10. Serviço limpa cache DNS e tenta renovar/registrar.
11. Serviço verifica IP, gateway e DNS; retorna resultado.
12. UI aplica o proxy HKCU (liga/desliga), remove PAC e chama `InternetSetOption`.
13. UI verifica o proxy e mostra o checklist.
14. UI envia `CompleteSwitch` com o resultado do proxy; serviço consolida a auditoria.
15. Em falha de aplicação, o serviço restaura o snapshot. Em falha de conectividade, não reverte automaticamente: mostra diagnóstico e oferece "Desfazer", porque reverter para o perfil anterior pode não resolver (por exemplo, DHCP sem resposta em casa).

### 8.5 Seleção de adaptador

Regras:

- Identificar por `InterfaceDescription`, tipo (Ethernet/Wi-Fi), MAC e status de link; nunca por nome exibido apenas, que muda com dock e idioma.
- Excluir adaptadores virtuais: Hyper-V, VMware, VirtualBox, loopback, Bluetooth, VPN, túneis.
- **Prefeitura:** Ethernet física com link ativo; se houver mais de uma, usar a regra de descrição/MAC da configuração; se ambíguo, pedir confirmação administrativa.
- **Casa:** adaptador físico ativo (Ethernet ou Wi-Fi); se ambos ativos, aplicar DHCP nos dois ou no que tiver rota padrão, conforme regra validada no piloto.
- **Dock:** MAC pode mudar; preferir descrição/tipo e confirmar com o usuário/admin.
- **VPN ativa:** avisar que a troca pode derrubar a VPN; não trocar automaticamente.
- **Sem link:** bloquear com mensagem clara ("Conecte o cabo ou o Wi-Fi") em vez de aplicar às cegas.

> Essa regra precisa ser validada com os 80 notebooks e com os docks usados na Prefeitura. É um dos pontos que mais gera chamado se ficar genérico.

### 8.6 Camada de aplicação de rede

- Encapsular tudo em uma interface (`INetworkConfigurator`) para permitir testes e trocar a implementação.
- Leitura por APIs nativas/.NET (`NetworkInterface`, WMI) e não por parsing de texto localizado do `netsh`.
- Escrita por WMI (`Win32_NetworkAdapterConfiguration`) ou `netsh` com argumentos controlados; verificar código de saída e reler o estado.
- Validar:
  - IP dentro da sub-rede;
  - gateway dentro da sub-rede;
  - DNS válido;
  - máscara/prefixo coerente;
  - proxy no formato `host:porta`.
- Não garantir detecção de conflito de IP por ping (pode ser bloqueado); no máximo avisar. Conflito real deve ser tratado pela rede.
- DHCP: renovar com timeout; se falhar, mostrar erro e permitir tentar de novo.
- IPv6: não alterar.
- Sufixo DNS: configurável; se não for necessário, deixar o padrão do DHCP/domínio. No perfil Casa, limpar o sufixo específico da conexão configurado pela Prefeitura, para não atrasar resoluções externas.

### 8.7 Camada de proxy

**WinINet (por usuário):**

- `ProxyEnable` = 1/0.
- `ProxyServer` = `192.168.9.119:8080`.
- `ProxyOverride` = lista de bypass separada por `;`.
- `AutoConfigURL` removida no modo fixo e no modo Casa.
- `AutoDetect` = 0 no modo Casa para evitar tentativa de WPAD.
- Após gravar, chamar `InternetSetOption` com `INTERNET_OPTION_SETTINGS_CHANGED` e `INTERNET_OPTION_REFRESH`.

**WinHTTP (por máquina):**

- Configurar com `netsh winhttp set proxy` ou API `WinHttpSetDefaultProxyConfiguration`.
- No perfil Casa, `netsh winhttp reset proxy`.
- Ler o estado por API, não por parsing de `netsh winhttp show proxy` (saída localizada).

**Firefox:**

- O correto é uma política empresarial fixando "usar proxy do sistema" (`ProxySettings` com `Mode: "system"`).
- Em máquinas do domínio: GPO/ADMX ou `policies.json`.
- Em máquinas Home: `policies.json` instalado pelo MSI/GLPI.
- Se não for possível, o Firefox continuará com proxy manual e precisará ser tratado como exceção no piloto. Não é aceitável editar `prefs.js` de cada perfil como solução principal.

**Autenticação do proxy:**

- O app **não armazena senha**. A autenticação é responsabilidade do navegador/SSO.
- Recomendação forte: avaliar Kerberos/NTLM no Squid para login transparente com a conta do Windows. Isso melhora Edge/Chrome, Firefox e aplicativos que usam WinHTTP.
- Se o proxy continuar com autenticação básica, o navegador exibirá o prompt e o usuário poderá salvar a credencial; o app deve orientar e testar o retorno 407, sem capturar a senha.
- Aplicativos que acessam internet por conta própria (Windows Update, antivírus, GLPI Agent, Java, Git etc.) precisam de matriz própria; alguns podem não autenticar no proxy. Isso é uma dependência de infraestrutura, não do EXE.

**Bypass:**

- Incluir `<local>`, `localhost`, `127.*`, faixas internas (`10.*`, `172.16.*` a `172.31.*`, `192.168.*`) e domínios internos.
- Confirmar com a rede se o acesso a sistemas internos deve ser direto; em geral, sim, para evitar prompt de proxy.
- O formato do bypass do WinHTTP é diferente do WinINet; testar os dois.

**PAC:**

- Suportado como opção (`mode: pac`), mas não é o padrão.
- No perfil Casa, remover `AutoConfigURL`.
- Não usar PAC como substituto da troca de IP.

### 8.8 Configuração e assinatura

**Arquivo:** `C:\ProgramData\Prefeitura\RedeFacil\config.rfconfig`

**Formato:** envelope JSON com payload e assinatura. A assinatura é feita sobre os bytes exatos do payload (UTF-8), evitando problemas de canonicalização.

```json
{
  "keyId": "ti-2026-01",
  "algorithm": "RSA-SHA256",
  "payload": "eyJzY2hlbWFWZXJzaW9uIjoxLCJjb25maWdWZXJzaW9uIjo0Miw...",
  "signature": "base64..."
}
```

**Payload de exemplo (valores ilustrativos — confirmar com a rede):**

```json
{
  "schemaVersion": 1,
  "configVersion": 42,
  "generatedAt": "2026-12-04T09:00:00-03:00",
  "machine": {
    "hostname": "GAB-RECEPCAO",
    "binding": "hostname"
  },
  "profiles": [
    {
      "id": "prefeitura",
      "name": "Prefeitura",
      "description": "Rede corporativa - IP fixo, DNS interno e proxy",
      "visible": true,
      "adapter": {
        "type": "ethernet",
        "descriptionContains": ["Intel", "Realtek", "I219", "I211"],
        "requireLink": true
      },
      "ipv4": {
        "mode": "static",
        "address": "192.168.9.63",
        "prefixLength": 24,
        "gateway": "192.168.9.1",
        "dns": ["192.168.9.10", "192.168.9.11"],
        "dnsSuffix": "pmtp.gov.br"
      },
      "proxy": {
        "mode": "fixed",
        "server": "192.168.9.119:8080",
        "bypass": ["<local>", "localhost", "127.*", "10.*", "172.16.*", "192.168.*", "*.pmtp.gov.br"],
        "winhttp": true
      }
    },
    {
      "id": "casa",
      "name": "Casa",
      "description": "Rede particular - DHCP e sem proxy",
      "visible": true,
      "adapter": {
        "type": "activePhysical",
        "requireLink": true
      },
      "ipv4": {
        "mode": "dhcp",
        "dns": "dhcp"
      },
      "proxy": {
        "mode": "none",
        "winhttp": true
      }
    }
  ],
  "options": {
    "confirmBeforeSwitch": true,
    "suggestOnNetworkChange": true,
    "autoSwitch": false,
    "blockCasaOnCorporateNetwork": false,
    "corporateProbe": {
      "gateway": "192.168.9.1",
      "dnsName": "intranet.pmtp.gov.br",
      "httpUrl": "http://intranet.pmtp.gov.br/health",
      "timeoutMs": 1500
    }
  },
  "support": {
    "phone": "Ramal da TI",
    "email": "ti@pmtp.gov.br"
  },
  "logging": {
    "retentionDays": 90,
    "maxFileMB": 10
  }
}
```

> Os valores de IP, gateway, DNS, sufixo e URL acima são **ilustrativos**. A lista de bypass do exemplo não cobre todas as faixas `172.16.0.0/12`; ela deve ser gerada a partir da lista real da rede. O `192.168.*` no bypass inclui a própria sub-rede corporativa e deve ser confirmado com a equipe de rede.

**Regras:**

- `configVersion` sempre crescente; o serviço recusa versão menor (proteção contra replay), salvo operação administrativa explícita.
- `machine.binding` pode ser `hostname`, `uuid` ou `any`; o padrão é `hostname`.
- Perfil com `visible: false` não aparece e o serviço recusa a troca.
- O serviço rejeita campos desconhecidos, valores fora de faixa, proxy com `@` (credencial embutida), tamanho excessivo e listas muito grandes.
- Não usar regex arbitrária vinda da configuração; usar correspondência estruturada (tipo, contém, MAC exato) para evitar ReDoS e injeção.
- Comandos são montados com lista de argumentos, nunca por concatenação de shell; o nome do adaptador vem da enumeração do sistema, não do texto da config.

**Chaves:**

- Par de chaves RSA-3072/SHA-256 ou ECDSA P-256.
- Chave pública embutida no serviço; suporte a múltiplos `keyId` para rotação.
- Chave privada em token USB/HSM ou estação offline da TI; nunca no computador do usuário.
- ConfigTool assina com certificado/chave; o serviço não precisa da chave privada.

**Distribuição:**

- Uma configuração por máquina, gerada a partir de um template + inventário (IP, gateway, DNS, adaptador, hostname).
- GPO copia `\\servidor\configs\%COMPUTERNAME%.rfconfig` para a pasta local no boot, renomeando para `config.rfconfig`.
- GLPI instala o pacote e copia a configuração correspondente com o mesmo nome final.
- O serviço tem `FileSystemWatcher` para recarregar quando o arquivo mudar; valida antes de aplicar.
- Configuração anterior é preservada como `lastgood`.
- Se a configuração da máquina não existir, o app mostra "não configurado" e o perfil de emergência.

**Por que por máquina e não um único arquivo global:**

- O IP/gateway/DNS varia por sub-rede e por máquina.
- Um arquivo global com todos os IPs seria grande e exigiria re-assinar tudo a cada mudança.
- Um template + gerador em lote resolve o volume com pouco esforço.
- Se a rede migrar para DHCP com reservas, o template fica quase global e o esforço cai bastante.

### 8.9 Geração de configuração em lote

1. Coletar do GLPI (ou de um coletor via deploy) por máquina:
   - hostname, UUID, MAC, adaptador;
   - IP, máscara, gateway, DNS, sufixo;
   - tipo (desktop/notebook), sistema operacional, entidade.
2. Validar e normalizar em uma planilha/CSV mestre.
3. Aplicar o template de perfis (proxy, bypass, opções).
4. Gerar um `.rfconfig` por máquina.
5. Assinar em lote na estação segura.
6. Publicar no compartilhamento e agendar GPO/GLPI.
7. Guardar o CSV e os artefatos versionados para auditoria.

Se o GLPI não tiver IP confiável, rodar um coletor somente leitura (padrão já usado na auditoria de proxy) para capturar `ipconfig /all`, `netsh interface ipv4 show config`, `netsh winhttp show proxy` e o proxy dos navegadores. Isso é uma tarefa da fase 0, não do app.

### 8.10 Estado e reconciliação

- Estado em `HKLM\SOFTWARE\Prefeitura\RedeFacil`: perfil atual, última aplicação, versão da config, último resultado.
- No boot/logon, o serviço verifica se a configuração de máquina ainda corresponde ao perfil atual; se não, registra "fora do padrão".
- No logon, a UI aplica o proxy HKCU correspondente ao perfil atual, corrigindo máquinas compartilhadas e perfis novos.
- Se o usuário trocar o proxy manualmente, a UI mostra "Fora do padrão" e oferece "Reaplicar". Não é necessário monitorar a cada minuto; verificar ao abrir a janela e no logon.
- Em máquina compartilhada, a troca de IP vale para todos; o proxy é por usuário e é reconciliado no logon de cada um.

### 8.11 API do serviço (pipe nomeado)

| Operação | Descrição | Autorização |
|---|---|---|
| `GetStatus` | Estado atual, adaptadores, perfil, config, última troca | Usuário autenticado |
| `ListProfiles` | Perfis visíveis (sem dados sensíveis) | Usuário autenticado |
| `ApplyProfile(profileId)` | Aplicar perfil permitido | Usuário autenticado |
| `CompleteSwitch(result)` | Consolidar resultado do proxy do usuário | Usuário autenticado |
| `RestoreLast` | Restaurar último snapshot | Usuário autenticado (com confirmação) |
| `GetDiagnostics` | Gerar dados de diagnóstico | Usuário autenticado |
| `ReloadConfig` | Recarregar config assinada | Serviço/admin |
| `GetConfigInfo` | Versão, keyId, hostname binding | Usuário autenticado |

- Pipe: `\\.\pipe\RedeFacil`.
- ACL: usuários autenticados podem conectar; o serviço valida o SID e o perfil.
- Limite de mensagem, timeout e uma operação por vez.
- Não expor "executar comando", "aplicar IP X" ou "salvar configuração arbitrária".
- Registrar tentativas negadas.

### 8.12 Falhas e recuperação

| Falha | Comportamento |
|---|---|
| Serviço parado | UI mostra erro claro, oferece diagnóstico; não tenta aplicar IP |
| Config inválida/adulterada | Serviço mantém `lastgood`, registra e avisa a UI |
| Adaptador não encontrado | Não aplica; mostra adaptadores detectados e orienta |
| Link down | Bloqueia com mensagem; permite tentar de novo |
| DHCP sem resposta | Mantém DHCP, mostra erro e opções; não reverte para IP fixo automaticamente |
| Proxy inacessível | Aplica mesmo assim, mostra alerta e testa de novo; não reverte automaticamente |
| IP em uso | Pode não ser detectável; mostrar aviso e log; suporte intervém |
| VPN ativa | Avisa e pede confirmação; evita troca automática |
| Falha no rollback | Log crítico, perfil de emergência e instruções de suporte |
| Config ausente | App "não configurado" + perfil de emergência |
| Chave comprometida | Procedimento de incidente: revogar, publicar nova chave, re-assinar configs |

**Script de recuperação:** `Reset-RedeFacil.ps1` (admin) para voltar a DHCP + proxy desligado, útil em suporte e desinstalação. Não fica disponível como botão comum para evitar troca acidental; o perfil de emergência cobre o usuário.

---

## 9. Interface e experiência do usuário

### 9.1 Tela principal (wireframe)

```text
┌──────────────────────────────────────────────────────────────┐
│  Rede Fácil — Prefeitura Municipal                 [—][□][X] │
├──────────────────────────────────────────────────────────────┤
│  Status: ● Perfil Prefeitura aplicado                        │
│  IP 192.168.9.63  •  DNS 192.168.9.10  •  Proxy 192.168.9.119│
│                                                              │
│  ┌───────────────────────────┐  ┌───────────────────────────┐│
│  │  🏢 Prefeitura            │  │  🏠 Casa                  ││
│  │  Rede corporativa         │  │  Rede particular          ││
│  │  IP fixo + proxy          │  │  DHCP, sem proxy          ││
│  │  [ Selecionar ]           │  │  [ Selecionar ]           ││
│  └───────────────────────────┘  └───────────────────────────┘│
│                                                              │
│  [ Aplicar perfil selecionado ]                              │
│  ☑ Avisar quando a rede mudar                                │
│                                                              │
│  Última alteração: 04/12/2026 09:12 — por jhade.silva        │
│  [ Ajuda ]   [ Diagnóstico ]   [ Sair ]                      │
└──────────────────────────────────────────────────────────────┘
```

### 9.2 Progresso

```text
Aplicando perfil Casa...

✔ Adaptador Ethernet encontrado
✔ Cabo conectado
✔ IP e DNS obtidos por DHCP
✔ Proxy do Windows desligado
✔ Proxy de serviços desligado
✔ Gateway responde
✔ Internet responde

Perfil Casa aplicado com sucesso.
[ Concluir ]   [ Ver detalhes ]
```

### 9.3 Estados de status

- **Aplicado:** configuração atual corresponde ao perfil.
- **Parcial:** parte aplicada (ex.: IP ok, proxy pendente).
- **Fora do padrão:** alguém alterou manualmente.
- **Sem rede:** link down ou sem gateway.
- **Rede desconhecida:** não é Prefeitura nem casa; oferecer escolha.
- **Config inválida:** aviso e contato com TI.
- **Não configurado:** primeira execução.

### 9.4 Mensagens (exemplos)

- "Você está na rede da Prefeitura, mas o perfil Casa está ativo. Deseja voltar para o perfil Prefeitura?"
- "Não encontramos a rede da Prefeitura. Se você está em casa, use o perfil Casa."
- "O proxy exige autenticação. Ao abrir o navegador, informe seu usuário e senha da rede. O aplicativo não armazena sua senha."
- "Não foi possível obter IP por DHCP. Verifique o cabo/Wi-Fi e tente novamente."
- "A configuração deste computador não é válida. A TI foi avisada; use o perfil de emergência enquanto isso."

### 9.5 Acessibilidade e simplicidade

- Navegação por teclado e leitor de tela.
- Alto contraste e escala de fonte do Windows.
- Textos curtos, sem jargão.
- Ícones + texto (não depender só de cor).
- Não bloquear o logon; iniciar minimizado na bandeja.
- Uma instância por sessão.

### 9.6 Modo administrador

- Executável separado, não exposto no menu do usuário.
- UAC + chave de assinatura.
- Editor com abas: Perfis, Esta máquina, Proxy, Opções, Publicação.
- Botão "Capturar configuração atual".
- Lista de adaptadores com tipo, MAC, link e IP.
- Testes integrados.
- Preview das alterações.
- Validação e assinatura.
- Geração em lote por linha de comando para a TI.

---

## 10. Tecnologia recomendada

### 10.1 Stack

| Camada | Escolha | Motivo |
|---|---|---|
| UI | WPF (C#) | Nativo no Windows, acessível, sem runtime extra no .NET Framework |
| Serviço | Windows Service (.NET Framework 4.8) | Estável, disponível em Win7+, sem dependência de runtime moderno |
| IPC | Named pipes + JSON | Simples, seguro, sem servidor HTTP |
| Config | JSON + assinatura RSA/ECDSA | Auditável, versionável, legível |
| Instalador | WiX Toolset (MSI) | Adequado a GPO/GLPI, instalação silenciosa, upgrade |
| Testes | xUnit + scripts PowerShell/Pester | Unitário + integração em VM |
| Build | Git + pipeline interno | Versionamento, assinatura, artefatos reproduzíveis |
| Logs | JSONL + Event Log | Fácil de coletar e filtrar |

### 10.2 .NET Framework 4.8 vs .NET 10

| Critério | .NET Framework 4.8 | .NET 10 LTS |
|---|---|---|
| Windows 7 SP1 / 8.1 | Sim | Não |
| Windows 10/11 | Sim | Sim |
| Runtime | Incluído no Windows moderno; instalável no legado | Self-contained (~dezenas/centenas de MB) ou runtime |
| Tamanho do pacote | Menor | Maior |
| Modernidade/segurança | Adequada, mas legado | Melhor |
| Recomendação | **Primária**, por causa das 34 máquinas Win7 + 1 Win8.1 | Alternativa se a TI excluir o legado |

**Decisão pendente:** se a TI decidir que Windows 7/8.1 não receberão o app, .NET 10 passa a ser a escolha preferencial. Caso contrário, .NET Framework 4.8 permite uma única base de código para todo o parque.

### 10.3 Por que não PowerShell

- Execução bloqueada por política em parte do parque.
- Antivírus/EDR costuma tratar scripts com mais suspeita.
- UX, bandeja, serviço, assinatura e instalador ficam mais frágeis.
- PowerShell é ótimo para o coletor e o script de recuperação, não para o produto principal.

### 10.4 Assinatura de código

- Certificado de code signing (interno ou público) para EXEs, DLLs e MSI.
- Hash SHA-256 e timestamp.
- Windows 7 precisa de suporte a SHA-2 atualizado; validar nas 34 máquinas.
- Sem assinatura, SmartScreen/antivírus e políticas de aplicação tendem a bloquear.
- Certificado interno exige distribuir a CA/publisher nas máquinas; certificado público ajuda na reputação do SmartScreen.
- Guardar o certificado e a chave com a TI; documentar validade e renovação.

---

## 11. Segurança e modelo de ameaças

| Ameaça | Impacto | Controle |
|---|---|---|
| Usuário edita a config para outro IP/proxy | Alto | Assinatura digital + vínculo com hostname + ACL |
| Usuário chama o serviço com IP arbitrário | Alto | Serviço só aceita ID de perfil previsto; validação de esquema |
| Config antiga reintroduzida (replay) | Médio | `configVersion` crescente + última boa |
| Pipe falsificado/serviço falso | Médio | ACL, primeira instância, validação do servidor, binários assinados |
| Administrador local mal-intencionado | Alto | Fora do escopo do app; AppLocker/WDAC/EDR e auditoria |
| Malware lê logs | Médio | Sem senhas; ACL; retenção curta |
| Credencial de proxy exposta | Alto | App nunca armazena; navegador/SSO; logs mascarados |
| Bypass do proxy ao escolher Casa no escritório | Médio | Opção de bloqueio por detecção + log; não é barreira de segurança |
| Config corrompida | Médio | Última boa + perfil de emergência + validação |
| Chave privada comprometida | Alto | Token/HSM, rotação, procedimento de incidente |
| Dependência de terceiros comprometida | Médio | Dependências fixadas, build reproduzível, SBOM |

**Pontos importantes:**

- O app **não é um controle de segurança**. Usuários padrão já podem alterar o proxy do próprio perfil pelas Configurações do Windows. Se a Prefeitura precisa impedir bypass de proxy, isso deve ser feito por GPO/firewall/NAC, não pelo EXE.
- O app pode, opcionalmente, recusar o perfil Casa quando detectar a rede corporativa (`blockCasaOnCorporateNetwork`). Isso reduz acidentes, mas não é infalível e pode gerar chamados; decidir após o piloto.
- A autenticação do proxy é o ponto mais sensível. Se o Squid permitir SSO (Kerberos/NTLM), a experiência fica muito melhor e o suporte cai. Se não, o usuário continuará vendo prompt de senha no navegador ao voltar para a Prefeitura.

**LGPD:** os logs contêm usuário, máquina, IP e perfil. São dados pessoais/técnicos com finalidade de segurança e suporte. Definir base legal, retenção, acesso restrito e informação aos usuários; preferencialmente validar com o encarregado de dados (DPO) da Prefeitura. Não registrar conteúdo de navegação nem credenciais.

---

## 12. Implantação e operação

### 12.1 Fase 0 — descoberta (obrigatória antes do desenvolvimento)

1. Rodar `gpresult /h` e verificar GPOs de proxy/IP/DNS e políticas de navegador.
2. Coletar `ipconfig /all`, `netsh interface ipv4 show config`, `netsh winhttp show proxy`, proxy do IE/Chrome/Edge e Firefox em uma amostra por entidade/sub-rede.
3. Confirmar o método de autenticação do Squid (básico, NTLM, Kerberos) e se há SSO.
4. Confirmar se o proxy é obrigatório para Windows Update, Defender, GLPI Agent, antivírus e aplicativos internos.
5. Levantar IP/gateway/DNS/MAC por máquina (GLPI ou coletor).
6. Confirmar quantas sub-redes/sites corporativos existem e se há DHCP em algum.
7. Verificar usuários administradores locais, versões de .NET, arquitetura (x86/x64), service pack do Windows 7 (SP1) e políticas de aplicação.
8. Verificar uso do Firefox e se há política/ADMX.
9. Confirmar certificado de code signing e processo de assinatura.
10. Fazer PoC técnica em VM: serviço + troca de IP + proxy + WinHTTP + rollback.

**Entregável:** relatório de descoberta com matriz de decisão e config inicial.

### 12.2 Empacotamento e distribuição

- MSI por máquina, com serviço, app, atalhos, pastas e Event Log.
- Configuração separada, assinada, por máquina.
- **Domínio:** GPO de instalação (startup script ou software installation) + cópia da config por `%COMPUTERNAME%`.
- **Home/legado sem GPO:** GLPI Deploy (já usado com sucesso na Prefeitura).
- Evitar instalar duas vezes (GPO + GLPI); definir uma fonte por grupo.
- Config no compartilhamento somente leitura; assinatura validada no destino.
- Testar instalação silenciosa, upgrade e desinstalação.
- NetSetMan: manter instalado apenas como contingência durante o piloto; orientar a não usar os dois para a mesma troca e remover após a estabilização, para evitar conflito de IP.

### 12.3 Piloto

- 15 máquinas:
  - 4 desktops corporativos;
  - 4 notebooks (dock e Wi-Fi);
  - 2 Windows 7;
  - 2 Windows Home;
  - 1 máquina compartilhada (ex.: recepção, como a `GAB-RECEPCAO`);
  - 2 usuários de TI.
- Duração: 2 semanas.
- Métricas: sucesso na primeira tentativa, tempo de troca, chamados, falhas de proxy, feedback.
- Critério de saída: ≥95% de trocas bem-sucedidas, nenhum problema crítico aberto, documentação pronta.

### 12.4 Rollout em ondas

| Onda | Público | Quantidade aprox. | Objetivo |
|---|---|---:|---|
| 0 | TI e suporte | 10 | Validar operação e runbook |
| 1 | Recepção/GAB + uma entidade | 30 | Validar máquina compartilhada e sub-rede |
| 2 | Entidades por sub-rede | 150 | Validar diversidade de IP/DNS |
| 3 | Demais máquinas | ~340 | Cobertura total |
| 4 | Legado (Win7/8.1/Home) | ~60 | Tratamento assistido |

Após 2 semanas estáveis na onda 3, desinstalar o NetSetMan e comunicar o novo fluxo.

### 12.5 Atualizações

- **App:** novo MSI assinado, major upgrade; versão visível no "Sobre".
- **Config:** novo arquivo assinado; pode ser atualizado sem tocar no app.
- **Chave:** rotação com múltiplas chaves públicas; re-assinar configs.
- **Proxy:** mudança de IP/porta exige novo template + regeneração + publicação; testar em piloto antes.
- **Rollback:** manter MSI e config anteriores; script de recuperação; procedimento documentado.

### 12.6 Suporte

- Guia de 1 página para o usuário.
- FAQ: proxy pede senha, sem internet em casa, sem rede na Prefeitura, como voltar, navegador que não reconheceu a mudança (fechar e abrir).
- Script de diagnóstico que gera ZIP.
- Runbook para TI: serviço, config, logs, assinatura, rollback.
- Escalonamento: suporte → infraestrutura de rede (proxy/DNS) → desenvolvimento.
- Revisão mensal de logs e falhas; ajustes de configuração.

### 12.7 Processo de mudança de configuração

1. Solicitante (rede/TI) informa a mudança (proxy, DNS, IP, bypass).
2. Responsável pela configuração atualiza o template/inventário.
3. Gera e assina em ambiente controlado.
4. Testa em 2 máquinas de piloto.
5. Publica via GPO/GLPI.
6. Acompanha logs por 48h.
7. Registra versão, autor, data e justificativa.

**Custódia da chave:** pelo menos duas pessoas designadas; backup selado; registro de uso; nunca em e-mail, share comum ou repositório.

---

## 13. Plano de testes

### 13.1 Matriz de ambientes

| Dimensão | Valores |
|---|---|
| Sistema | Windows 7 SP1, 8.1, 10 22H2, 11 23H2/24H2/25H2/26H2 (e builds antigos do parque) |
| Edição | Pro, Education, Home |
| Domínio | Domínio PMTP, fora do domínio, usuário local |
| Privilégio | Usuário padrão, administrador local |
| Hardware | Desktop, notebook, dock, Wi-Fi, múltiplas NICs |
| Rede | Prefeitura, casa, rede desconhecida, sem link, VPN |
| Proxy | Sem autenticação, com autenticação, proxy fora do ar |
| Config | Válida, inválida, ausente, versão antiga, adulterada |

### 13.2 Casos funcionais

| ID | Cenário | Resultado esperado |
|---|---|---|
| T01 | Usuário padrão troca Prefeitura → Casa | DHCP, DNS DHCP, proxy WinINet/WinHTTP off, <15s, sem UAC |
| T02 | Troca Casa → Prefeitura | IP/DNS fixos, proxy on, bypass aplicado |
| T03 | Reiniciar em cada perfil | Configuração persiste; UI reconcilia o proxy |
| T04 | Máquina compartilhada, dois usuários | Cada usuário recebe o proxy correto no logon |
| T05 | Notebook com dock | Adaptador correto; sem aplicar no virtual |
| T06 | Wi-Fi em casa | DHCP no adaptador ativo; proxy off |
| T07 | VPN ativa | Aviso e confirmação; não troca sozinho |
| T08 | Proxy com autenticação | Aplica; navegador pede credencial; app não armazena |
| T09 | Proxy fora do ar | Aplica e mostra diagnóstico; não reverte automaticamente |
| T10 | DHCP sem resposta | Erro claro; permite tentar de novo/desfazer |
| T11 | Config adulterada | Serviço recusa, usa última boa, registra |
| T12 | Serviço parado | UI informa; não aplica pela metade |
| T13 | Atualização de config via GPO/GLPI | Nova versão aplicada sem reinstalar |
| T14 | Desinstalação | Serviço removido; máquina permanece utilizável; instruções claras |
| T15 | Reinício rápido (Fast Startup) | Estado consistente |
| T16 | Firefox com política de sistema | Proxy acompanha o Windows |
| T17 | Sem link | Bloqueia com mensagem |
| T18 | IP em uso/conflito | Aviso/erro; suporte consegue diagnosticar |
| T19 | Windows 7/8.1 | Instala, abre e troca |
| T20 | Windows Home | Instala via GLPI, abre e troca |

### 13.3 Casos de segurança

- Config sem assinatura, assinatura inválida, chave desconhecida.
- Config de outra máquina (hostname diferente).
- Replay de config antiga.
- Chamada direta ao pipe com perfil inexistente/oculto.
- Tentativa de injetar caracteres no nome do adaptador/proxy.
- Leitura da config/logs por usuário padrão.
- Verificação de que nenhum log contém senha ou URL com credencial.

### 13.4 Critérios de aceitação

1. Usuário padrão faz a troca nos dois sentidos sem UAC.
2. A troca leva ≤15s no caso normal.
3. IP, DNS, gateway, WinINet e WinHTTP conferem com o perfil.
4. Firefox segue o proxy do sistema (ou exceção documentada e aprovada).
5. Config adulterada é rejeitada e a última boa é mantida.
6. Logs permitem reconstruir quem trocou, quando e com qual resultado.
7. Reinício e Fast Startup mantêm o estado.
8. Funciona em Win7, Win8.1, Win10 e Win11, Home e domínio.
9. Atualização de config chega por GPO/GLPI sem reinstalar.
10. Diagnóstico exporta informações suficientes para o suporte.
11. Nenhuma senha é solicitada, armazenada ou registrada pelo app.
12. Desinstalação/recuperação deixa a máquina em estado conhecido.

### 13.5 Métricas do piloto

- Taxa de sucesso na primeira tentativa.
- Tempo médio de troca.
- Chamados por usuário/semana, comparados com a linha de base de chamados de proxy anteriores ao projeto.
- Falhas de proxy/autenticação.
- Falhas de adaptador/dock.
- Satisfação dos usuários (rápida pesquisa).

---

## 14. Cronograma e esforço

### 14.1 Cronograma

| Fase | Duração | Entregas |
|---|---|---|
| 0. Descoberta e PoC | 1 semana | Relatório de rede/GPO/proxy, matriz de apps, PoC, decisão de stack |
| 1. Núcleo | 2 semanas | Serviço, config/assinatura, IP/DNS/WinHTTP, snapshot/rollback, logs |
| 2. Interface | 2 semanas | WPF, bandeja, status, detecção/sugestão, ConfigTool |
| 3. Empacotamento | 1 semana | MSI assinado, GPO/GLPI, gerador de config, diagnóstico |
| 4. Testes e piloto | 2 semanas | Matriz de testes, piloto 15 máquinas, correções, docs |
| 5. Rollout | 2 a 4 semanas | Ondas, treinamento, descomissionamento do NetSetMan |

**Total de desenvolvimento:** ~8 semanas de calendário com um desenvolvedor dedicado e apoio parcial de QA/infra, podendo chegar a 10–12 semanas em regime parcial. Reservar 20% de buffer. **Rollout:** +2 a 4 semanas.

### 14.2 Esforço estimado

| Perfil | Dias |
|---|---:|
| Desenvolvimento (serviço, UI, config, instalador) | 30–38 |
| Testes/QA | 8–12 |
| Documentação e implantação | 5–8 |
| Gerência de projeto e reuniões | 4–6 |
| **Total** | **47–64 pessoas-dia** |

### 14.3 Dependências

- Respostas às perguntas P0 da seção 18.
- Acesso a uma máquina de teste de cada grupo (Win7, Win10, Win11, Home, notebook).
- Certificado de code signing e chave de assinatura de config.
- Limpeza/ajuste de GPO de proxy e política de Firefox.
- Inventário de IP/gateway/DNS por máquina.
- Definição do método de autenticação do proxy (SSO ou prompt).

### 14.4 Custos

- Desenvolvimento interno: horas da equipe (ou contratação, se não houver capacidade).
- Certificado de code signing: interno (se houver PKI) ou público; custo anual.
- Token USB/HSM para a chave de assinatura.
- VMs/máquinas de teste (podem ser reaproveitadas).
- Licenças: nenhuma obrigatória (WPF/.NET/WiX são gratuitos).
- Suporte/manutenção: 2–4 horas/mês + mudanças de configuração.

---

## 15. Riscos e mitigação

| # | Risco | Prob. | Impacto | Mitigação |
|---|---|---|---|---|
| R1 | GPO ou política de navegador sobrescreve o proxy | Alta | Alto | Auditar `gpresult`/políticas na fase 0; remover proxy do GPO ou alinhar; app verifica e registra |
| R2 | Proxy Squid sem SSO; prompt de senha incomoda | Alta | Médio | Avaliar Kerberos/NTLM; manter credencial salva no navegador; orientar usuários |
| R3 | Firefox com proxy manual | Média | Alto | Política "usar proxy do sistema" via GPO/policies.json; exceções documentadas |
| R4 | IP fixo por máquina em 587 máquinas | Alta | Médio | Gerador a partir do GLPI/coletor; recomendação de DHCP com reservas |
| R5 | Windows 7/8.1 sem suporte | Média | Médio | .NET 4.8; testar SHA-2/assinatura; plano de upgrade |
| R6 | 26 máquinas Home sem GPO | Média | Baixo | GLPI Deploy; instalação assistida |
| R7 | Antivírus/EDR bloqueia serviço/pipe | Média | Médio | Assinar binários, testar com AV, whitelist se necessário |
| R8 | Usuário escolhe Casa no escritório e bypassa proxy | Média | Médio | Opção de bloqueio por detecção; log; não é barreira de segurança |
| R9 | Volta à Prefeitura no perfil Casa e sem DHCP | Média | Médio | Aviso "sem rede", troca manual; avaliar DHCP corporativo |
| R10 | Dock/Wi-Fi/múltiplas NICs | Média | Médio | Regras de adaptador, confirmação, piloto com notebooks |
| R11 | Chave de assinatura comprometida | Baixa | Alto | Token/HSM, custódia dupla, rotação, auditoria |
| R12 | Serviço falha e deixa máquina sem rede | Baixa | Alto | Snapshot/rollback, recovery, perfil de emergência, script |
| R13 | Escopo cresce (VPN, Wi-Fi, múltiplos sites) | Alta | Médio | Fases; lista explícita de não objetivos |
| R14 | Mudança de proxy/IP sem comunicação | Média | Baixo | Processo de mudança, versão, piloto, logs |
| R15 | Baixa adesão dos usuários | Média | Médio | UI simples, comunicação, treinamento, piloto |

---

## 16. Operação e manutenção

### 16.1 Rotina

- Revisar logs de falha semanalmente no primeiro mês; depois mensal.
- Acompanhar versão de config instalada por máquina (GLPI/inventário ou script).
- Revisar validade do certificado de code signing e da chave de config.
- Testar restauração de config e script de recuperação a cada trimestre.
- Manter o template e o inventário de IP atualizados.

### 16.2 Documentação necessária

- Guia do usuário (1 página).
- Guia do administrador (config, assinatura, publicação).
- Runbook de suporte (status, logs, diagnóstico, rollback).
- Runbook de segurança (chaves, incidente, rotação).
- Documento de arquitetura e esquema de config.
- Plano de testes e relatório do piloto.
- Registro de decisões (ADRs) do projeto.

### 16.3 Propriedade

- **Produto:** TI/Desenvolvimento.
- **Rede/proxy:** Infraestrutura de rede.
- **Configuração:** responsável designado pela TI, com aprovação da rede.
- **Chave privada:** custódia da segurança/TI.
- **Suporte:** service desk + infraestrutura.

Se o desenvolvimento for terceirizado, o contrato deve prever código-fonte, documentação, direitos de uso, garantia, atualizações e entrega das chaves/segredos.

---

## 17. Entregáveis

1. Documento de requisitos e arquitetura (este documento, atualizado).
2. Relatório da fase 0 (GPO, proxy, autenticação, inventário de IP).
3. PoC técnica validada.
4. Código-fonte do app, serviço, ConfigTool e CLI.
5. Esquema de configuração versionado.
6. Instalador MSI assinado.
7. Configurações assinadas por máquina + gerador em lote.
8. Scripts de diagnóstico e recuperação.
9. Matriz/relatório de testes.
10. Relatório do piloto.
11. Guias do usuário, administrador e suporte.
12. Plano de rollout e comunicação.
13. Runbook de chaves e incidentes.
14. Repositório com build reproduzível e versionamento.

---

## 18. Decisões pendentes e perguntas para a TI

As respostas abaixo mudam escopo, prazo e arquitetura. As marcadas **P0** precisam ser respondidas antes do desenvolvimento.

| # | Pergunta | Por que importa | Suposição atual |
|---|---|---|---|
| Q1 **P0** | O proxy Squid usa autenticação básica, NTLM ou Kerberos? É possível habilitar SSO com a conta do Windows? | Define se o usuário verá prompt e se serviços conseguirão autenticar | Autenticação existe; SSO a confirmar |
| Q2 **P0** | Existe GPO/política de navegador configurando proxy (IE/Edge/Chrome/Firefox)? | Se existir, ela pode sobrescrever o app | Não assumir; auditar |
| Q3 **P0** | O IP corporativo continuará fixo por máquina ou pode migrar para DHCP com reserva? | Muda o esforço de configuração de 587 máquinas para quase zero | Fixo por máquina |
| Q4 **P0** | Windows 7/8.1 (35 máquinas) devem receber o app? | Define .NET 4.8 vs .NET 10 | Sim, .NET 4.8 |
| Q5 **P0** | Há certificado de code signing e chave para assinar config? Quem custodia? | Sem isso, distribuição e confiança ficam comprometidas | Certificado interno ou público a definir |
| Q6 **P0** | Quantas sub-redes/sites corporativos existem? Quais gateways/DNS? | O IP/gateway/DNS varia; afeta o gerador e a detecção | Mais de uma (ex.: 192.168.9.x e 192.168.52.x) |
| Q7 | Notebooks usam Wi-Fi em casa e Ethernet/dock na Prefeitura? O perfil Casa deve aplicar DHCP nos dois adaptadores? Notebooks circulam entre unidades com sub-redes diferentes? | Define a regra de adaptador e se haverá roaming | Sim; validar no piloto; roaming fica para fase 2 |
| Q8 | O Firefox é usado? Há ADMX/política? | Sem política, ele continuará com proxy manual | Uso relevante; política a criar |
| Q9 | Quais aplicativos precisam de internet e podem não usar o proxy do sistema (Windows Update, Defender, GLPI, Java, Git, antivírus)? | Podem falhar com autenticação/proxy | Mapear na fase 0 |
| Q10 | Deve ser possível trocar para Casa na rede da Prefeitura? | Impacta bypass de proxy e suporte | Sim no MVP; avaliar bloqueio |
| Q11 | Qual a retenção de logs e o aval do DPO/LGPD? | Logs têm usuário/IP | 90 dias, acesso restrito |
| Q12 | Quem aprova mudanças de configuração e como? | Processo e auditoria | TI + rede |
| Q13 | Máquinas compartilhadas: o perfil deve seguir o último usuário ou o logon? | Define reconciliação | Reconciliar por usuário no logon |
| Q14 | Como instalar nas 26 máquinas Home? GLPI está OK? | Sem GPO | GLPI Deploy |
| Q15 | Qual o domínio/sufixo DNS interno e uma URL de saúde interna? | Detecção e config | `pmtp.gov.br` / intranet (confirmar) |
| Q16 | Quais faixas/domínios devem ficar fora do proxy? | Bypass correto | 10/8, 172.16/12, 192.168/16, domínio interno |
| Q17 | O que fazer ao desinstalar: manter ou restaurar DHCP/sem proxy? | Evitar máquina sem rede | Restaurar DHCP/sem proxy com confirmação |
| Q18 | Marca/nome do app, ícone e contato de suporte | UX e comunicação | "Rede Fácil", contato da TI |

---

## 19. Próximos passos

1. **Validar este documento** com TI, rede, segurança e suporte (reunião de 1h).
2. **Responder às perguntas P0** da seção 18.
3. **Executar a fase 0** (1 semana): GPO, proxy/auth, inventário de IP, Firefox, aplicativos, PoC.
4. **Decidir** stack (.NET 4.8 vs .NET 10), política de Casa no escritório e estratégia de IP (fixo vs DHCP).
5. **Aprovar** orçamento, responsáveis e cronograma.
6. **Iniciar o sprint 1** somente após a PoC e as decisões P0.

### Critério de go/no-go

- Proxy autenticado com caminho viável (SSO ou prompt compreensível).
- Nenhuma GPO/política que invalide a troca.
- Inventário de IP/gateway/DNS confiável ou plano para obtê-lo.
- Certificado/chave disponíveis.
- Piloto aprovado pela rede e pelo suporte.

---

## 20. Anexos

### Anexo A — Retrato do parque (inventário GLPI de 30/11/2026)

| Grupo | Quantidade | Observação |
|---|---:|---|
| Computadores ativos | 587 | Base do levantamento |
| Desktops | 448 | Tipo Desktop no inventário |
| Notebooks/laptops | 80 | Wi-Fi/dock |
| Mini PCs | 59 | Verificar adaptador/uso |
| Windows 11 | 317 | Inclui 25H2, 26H2, 24H2, 23H2 |
| Windows 10 | 193 | Inclui 22H2 e builds antigos |
| Windows 7 | 34 | Fora de suporte; .NET 4.8 |
| Windows 8.1 | 1 | Fora de suporte |
| Linux | 42 | Fora do escopo deste app |
| Windows Home | 26 | Recorte transversal (não somar); sem GPO; usar GLPI |

Fontes: `levantamento-inventario-2026-11-30.csv` e relatório de atualização do agente GLPI. Números aproximados por classificação do nome do sistema operacional no GLPI.

> **Observação de ciclo de vida:** além do Windows 7/8.1, boa parte do Windows 10 do parque está fora do suporte padrão da Microsoft (o 22H2 encerrou em outubro/2025, sujeito a ESU). O app pode continuar funcionando nesses sistemas, mas isso não substitui um plano de atualização do parque. O projeto deve registrar esse risco para a gestão.

### Anexo B — Achados relevantes da auditoria de proxy (02/12/2026)

- Máquina `GAB-RECEPCAO`, IP `192.168.9.63`.
- Proxy Squid `192.168.9.119:8080`, realm `"Controle de acesso Internet PMTP"`.
- Chrome/Edge com credenciais de proxy salvas por perfil de usuário.
- Firefox com proxy manual em perfis antigos.
- Credential Manager sem entradas de proxy.
- Máquina com múltiplos perfis Windows e uso compartilhado.

**Implicações para o projeto:**

1. O app não deve tentar copiar/gerenciar senhas de navegador.
2. Firefox precisa de política para usar o proxy do sistema.
3. O proxy HKCU deve ser reconciliado por usuário no logon.
4. A autenticação do proxy é dependência externa; SSO é a melhor saída.
5. Logs e suporte precisam distinguir "proxy configurado" de "proxy autenticado".

### Anexo C — Glossário

| Termo | Significado |
|---|---|
| DHCP | Protocolo que entrega IP/DNS automaticamente |
| DNS | Serviço que traduz nomes em endereços IP |
| Gateway | Rota de saída da rede local |
| Proxy | Servidor intermediário de acesso à internet |
| WinINet | API de internet do Windows usada por Edge/Chrome/IE |
| WinHTTP | API de HTTP para serviços do Windows |
| PAC | Arquivo de configuração automática de proxy |
| GPO | Política de grupo do domínio |
| MSI | Formato de instalador do Windows |
| UAC | Controle de conta de usuário (elevação) |
| SSO | Login único/integrado com a conta do Windows |
| Snapshot | Cópia do estado antes da troca, para rollback |
| Última boa | Última configuração válida conhecida |

### Anexo D — Referências técnicas (para a fase de desenvolvimento)

- Documentação Microsoft: WinINet `InternetSetOption`, WinHTTP `WinHttpSetDefaultProxyConfiguration`, WMI `Win32_NetworkAdapterConfiguration`, WTS `WTSQueryUserToken`, named pipes.
- Documentação WiX Toolset para MSI.
- Documentação Firefox Enterprise Policies (`ProxySettings`).
- Documentação GLPI Agent Deploy.
- Normas internas de segurança, LGPD e gestão de mudanças da Prefeitura.

---

**Fim do documento.**
