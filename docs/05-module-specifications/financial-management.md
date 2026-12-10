# Gestão financeira

Contas a receber, contas a pagar, tesouraria e controlo financeiro. A contabilidade propriamente dita está em [accounting.md](accounting.md). Requisitos: FR-FIN-01 a FR-FIN-14. Processos P1, P4, P5 e P6 no troço do valor.

## Objectivo

Transformar fretes, compras, combustível e salários em facturas, recebimentos, pagamentos, saldos, caixa e análise de rentabilidade, sem documentos financeiros paralelos aos da operação.

## Essencial e futuro

Essencial: facturação, notas de crédito, recebimentos, saldos e antiguidade de clientes, controlo de crédito, facturas e pagamentos a fornecedores, obrigações, caixa, bancos, movimentos, reconciliação, fluxos de caixa, receitas, despesas, custos directos e indirectos, centros de custo, orçamentos, execução orçamental, rentabilidade por cliente, frete e viatura, análise por departamento.

Futuro: serviços bancários (FR-FUT-07) e sistemas fiscais externos (FR-FUT-08). A reconciliação da primeira versão não depende de extracto automático (DEC-046).

## Entidades

Factura de cliente, Nota de crédito, Recebimento, Factura de fornecedor, Pagamento, Conta de caixa, Conta bancária, Movimento financeiro, Reconciliação, Orçamento, Centro de custo.

Cliente, Fornecedor, Frete e Ordem de compra são os de origem.

## Factura de cliente

```mermaid
flowchart LR
  A[Frete encerrado ou servico a facturar] --> B[Factura em preparacao]
  B --> C[Factura confirmada]
  C --> D[Recebimento]
  D --> E[Saldo]
  C --> F[Efeito contabilistico]
  C --> G[Nota de credito se houver correccao]
```

Enquanto não está confirmada, pode ser corrigida por quem tenha permissão. Depois de confirmada, RN-07 recusa a alteração directa.

O que a factura contém no mínimo: cliente, linhas ligadas a frete ou serviço, valores, moeda, impostos configurados, estado. Agrupar vários fretes é DEC-044. O sistema deve permitir ligar a linha ao frete; não obriga uma factura por frete enquanto a decisão não existir.

## Processos

### Facturar e receber

| | |
| --- | --- |
| Entradas | Cliente, fretes ou serviços, tarifário já aplicado, comprovativo de que o encerramento operacional aconteceu quando o serviço é um frete. |
| Saídas | Factura, saldo, recebimento, movimento de tesouraria. |
| Validações | RN-41, RN-45, RN-07, RN-10. Controlo de crédito é calculado e mostrado (FR-FIN-04). Não bloqueia o frete nem a factura até DEC-020. |
| Consequências | A receita do frete e a rentabilidade do cliente lêem esta factura. O recebimento reduz o saldo e aumenta a conta de tesouraria escolhida. |

### Nota de crédito

| | |
| --- | --- |
| Entradas | Cliente e valor. Ligação à factura quando a nota corrige uma factura. |
| Saídas | Nota de crédito e novo saldo. |
| Validações | Não edita a factura confirmada. |
| Consequências | Efeito contabilístico próprio. Efeito no frete: DEC-045. |

### Pagar a fornecedores

| | |
| --- | --- |
| Entradas | Factura de fornecedor vinda de compras, conta de tesouraria. |
| Saídas | Obrigação, pagamento, saldo. |
| Validações | RN-46. O pagamento não cria uma segunda dívida. |
| Consequências | Tesouraria diminui. Contabilidade recebe o efeito. |

### Tesouraria

| | |
| --- | --- |
| Entradas | Recebimentos, pagamentos e outros movimentos de caixa ou bancos. |
| Saídas | Saldos, reconciliação, fluxo de caixa. |
| Validações | Cada movimento tem conta, valor, sentido, data e origem quando nasce de factura, recebimento ou pagamento. A reconciliação marca movimentos internos contra o que a empresa registar como extracto manual. Sem FR-FUT-07 não há obtenção automática. |
| Consequências | O fluxo de caixa mostra entradas e saídas registadas. Previsão para além dos movimentos conhecidos não foi pedida como algoritmo. |

### Orçar e analisar

| | |
| --- | --- |
| Entradas | Orçamento por período e por centro de custo ou departamento; movimentos reais classificados. |
| Saídas | Execução orçamental, rentabilidade, análise por departamento. |
| Validações | RN-56. Indirectos e composição do custo do frete esperam por DEC-023 e DEC-041. Exceder o orçamento não bloqueia a operação, porque essa política é DEC-033. |
| Consequências | Leitura de gestão. Não altera facturas. |

## Moeda

Valores de referência em Kwanza (RN-24). Um documento noutra moeda só existe se essa moeda estiver configurada. A conversão contabilística é DEC-010: até lá, a especificação não define diferença cambial.

## Dependências

CRM e TMS para o que se factura ao cliente. Compras para o que se deve a fornecedores. Combustível, manutenção e RH para custos. Contabilidade para lançamentos. Documentos para a evidência da factura e do pagamento (RN-10).

## Critérios de aceitação

AC-FIN-01 a AC-FIN-06.
