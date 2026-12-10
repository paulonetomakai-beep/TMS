# CRM

Área comercial do mesmo ERP. Não tem clientes, fretes nem facturas próprios. Requisitos: FR-CRM-01 a FR-CRM-13.

## Objectivo

Registar a relação com o cliente desde a prospecção até ao contrato, e mostrar o que a operação e as finanças já fizeram por esse cliente: serviços, reclamações, satisfação e rentabilidade.

## Essencial e futuro

Essencial: cadastro, classificação, contactos, histórico, prospecção, oportunidades, pedidos de cotação, propostas, serviços, tarifários, contratos, acompanhamento, reclamações, histórico de serviços, satisfação, rentabilidade por cliente.

Futuro: portal do cliente (FR-FUT-05). A satisfação não implica inquérito automático (DEC-030).

## Entidades

Usa Cliente, Contacto, Oportunidade, Pedido de cotação comercial, Proposta, Serviço, Tarifário, Contrato, Reclamação, Registo de satisfação.

Lê Frete, Factura de cliente, Recebimento e custos ligados ao cliente. Não os copia.

## Ciclo comercial

O documento-fonte não fixa estados do funil (DEC-076). O ciclo mínimo, só com os actos nomeados:

```mermaid
flowchart LR
  A[Prospeccao] --> B[Oportunidade]
  B --> C[Pedido de cotacao]
  C --> D[Proposta]
  D --> E[Contrato]
  E --> F[Servico executado no TMS]
  F --> G[Historico e rentabilidade]
  G --> H[Reclamacao ou satisfacao]
```

Não há estado «ganho» ou «perdido» enquanto DEC-076 não o disser. Uma oportunidade pode existir sem proposta. Um contrato pode existir sem oportunidade prévia registada: o texto não obriga o funil completo em todos os clientes.

## Processos

### Constituir cliente

| | |
| --- | --- |
| Entradas | Identificação, classificação, contactos. |
| Saídas | Cliente único utilizável pelo TMS e por contas a receber. |
| Validações | RN-41. Classificação vem da taxonomia configurada; se ainda não existir, o cliente pode ser registado e a classificação fica por preencher (DEC-053). |
| Consequências | O mesmo cliente aparece na cotação, no frete e no saldo. |

### Cotar e contratar

| | |
| --- | --- |
| Entradas | Cliente, serviços, tarifário, condições que a empresa registe no contrato. |
| Saídas | Pedido de cotação comercial, proposta, contrato. |
| Validações | RN-54: este pedido não é uma cotação de compras. RN-28: o preço vem do tarifário configurado. O sistema não inventa uma fórmula de preço em falta (DEC-054). |
| Consequências | O TMS pode abrir uma solicitação ao abrigo do contrato e do serviço. |

### Reclamar e avaliar satisfação

| | |
| --- | --- |
| Entradas | Cliente, descrição, ligação opcional a um frete ou serviço do histórico. |
| Saídas | Reclamação ou registo de satisfação. |
| Validações | A reclamação não altera o estado do frete por si. Não abre automaticamente uma ocorrência operacional (DEC-075). |
| Consequências | Fica no histórico de relacionamento. |

### Ver rentabilidade

| | |
| --- | --- |
| Entradas | Receitas e custos já reconhecidos para o cliente. |
| Saídas | Análise pedida em FR-CRM-13. |
| Validações | RN-56. Custos indirectos só entram depois de DEC-023. |
| Consequências | Nenhuma escrita operacional. É leitura. |

## Dependências

Depende da organização (empresa e filiais) e alimenta o TMS. Depende de finanças para saldo e rentabilidade. Documentos de cliente e contratos usam a gestão documental.

## Critérios de aceitação

AC-CRM-01 a AC-CRM-04 em [14-testing-and-acceptance-criteria.md](../14-testing-and-acceptance-criteria.md).
