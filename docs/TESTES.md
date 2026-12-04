# Testes e validação — Alternador de Rede PMTP

Data da validação inicial: 04/12/2026.

Versão 1.0.3: versão/atualizar no rodapé, login de proxy sob demanda, TLS 1.2 para o GitHub e correção de DHCP em múltiplos adaptadores. A validação da troca DHCP na máquina `192.168.9.47` deve ser feita em campo, com a versão 1.0.3 instalada. As versões anteriores não contêm todas as correções.

## 1. Ambiente usado

- Windows 11 Pro (máquina de desenvolvimento `DTIS`).
- .NET Framework 4.x.
- Adaptador Ethernet Realtek PCIe GbE.
- IP corporativo de teste: `192.168.9.105/24`, gateway `192.168.9.9`, DNS `192.168.9.22` e `192.168.9.23`.
- Proxy corporativo de teste: `192.168.9.119:8080`.
- WinHTTP original da máquina de teste: `127.0.0.1:3128` (restaurado após os testes).

## 2. O que foi validado

| Item | Resultado |
|---|---|
| Compilação do executável e do serviço | OK |
| Geração do ZIP | OK |
| Ícone e brasão embutidos | OK |
| Instalação por `Instalar.ps1` | OK |
| Criação/início do serviço `AlternadorRedePMTP` | OK |
| ACL do `ProgramData` (Usuários somente leitura) | OK |
| Serviço em modo console | OK |
| Pipe nomeado (`GetStatus`, `ListProfiles`, `ApplyProfile`) | OK |
| Validação de configuração (IP/máscara/gateway/proxy) | OK |
| Consulta WMI do adaptador | OK |
| Aplicação real do perfil Prefeitura (IP/DNS/WinHTTP) | OK |
| Aplicação real do perfil Casa (DHCP + WinHTTP direto) | OK |
| Reaplicação do perfil Prefeitura após Casa | OK |
| Interface principal com brasão e verde institucional | OK |
| Editor de configuração com brasão | OK |
| Geração do MSI com WiX 3.14 | OK |
| Instalação do MSI em `Program Files (x86)` | OK |
| Serviço instalado/iniciado pelo MSI | OK |
| ACL do `config.json` no MSI (Usuários somente leitura) | OK |
| Atalhos públicos criados pelo serviço | OK |
| Desinstalação do MSI | OK |
| Remoção dos atalhos públicos na desinstalação | OK |
| Configuração preservada na desinstalação | OK |
| Restauração do proxy WinHTTP original após os testes | OK |

## 3. Evidências

### Perfil Prefeitura

Resposta do serviço:

```text
Perfil "Prefeitura" aplicado.
Adaptador: Ethernet (Realtek PCIe GbE Family Controller)
Modo: IP fixo 192.168.9.105
Proxy: 192.168.9.119:8080
IP confirmado: 192.168.9.105
```

Estado depois da aplicação:

- IP: `192.168.9.105`
- Gateway: `192.168.9.9`
- DNS: `192.168.9.22`, `192.168.9.23`
- DHCP: `Nao`
- WinHTTP: `Proxy 192.168.9.119:8080`

### Perfil Casa

Resposta do serviço:

```text
Perfil "Casa" aplicado.
Adaptador: Ethernet (Realtek PCIe GbE Family Controller)
Modo: DHCP
Proxy: desligado
```

Estado depois da aplicação:

- DHCP habilitado: `Sim`
- WinHTTP: `Direto`
- O IP permaneceu `192.168.9.105` na janela curta de teste, pois a máquina estava na rede corporativa; em uma rede doméstica o DHCP entrega o endereço local. O teste específico em rede doméstica ainda deve ser feito no piloto.

### Restauração

Após os testes, o WinHTTP foi restaurado para:

```text
Servidor(es) Proxy: 127.0.0.1:3128
Ignorar Lista: localhost;127.0.0.1;*.local;192.168.*
```

O IP/DNS da máquina foi restaurado para o perfil Prefeitura.

## 4. Testes pendentes no ambiente real

Estes testes dependem da rede e do parque:

- [ ] Troca para Casa em uma residência real (DHCP doméstico).
- [ ] Autenticação no proxy Squid (básica/NTLM/Kerberos).
- [ ] Edge/Chrome com credenciais de proxy salvas.
- [ ] Firefox com `policies.json`.
- [ ] Notebook com Wi-Fi e dock.
- [ ] Windows 7 SP1 e Windows 8.1.
- [ ] Windows Home.
- [ ] Máquina compartilhada por vários usuários.
- [ ] GPO que eventualmente sobreponha o proxy.
- [ ] Reinício/Fast Startup em cada perfil.
- [ ] Rollback após falha forçada.
- [ ] Desinstalação e reinstalação preservando configuração.

## 5. Roteiro mínimo para o piloto

1. Instalar em uma máquina de teste.
2. Capturar a configuração da rede corporativa.
3. Testar Prefeitura → Casa → Prefeitura.
4. Reiniciar em cada perfil.
5. Testar navegador, sistema interno e proxy.
6. Testar com um notebook em casa.
7. Coletar logs e feedback.
8. Só então liberar para as demais máquinas.

## 6. Observações

- Durante os testes, a troca real de IP foi feita com o mesmo IP da máquina, para evitar perda de conectividade. O perfil Casa foi aplicado e revertido em seguida.
- O `WinHTTP` da máquina de desenvolvimento foi restaurado ao valor original.
- O MSI foi instalado e desinstalado em modo silencioso; o serviço foi criado/iniciado, os atalhos públicos foram criados e removidos, e o `config.json` permaneceu como esperado.
- O teste de rede doméstica real é indispensável antes do rollout.
