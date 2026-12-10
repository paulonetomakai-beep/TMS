# Contabilidade

Área contabilística do mesmo ERP. Requisitos: FR-ACC-01 a FR-ACC-10. Não é um produto ligado por exportação obrigatória. Recebe os efeitos da operação.

## Objectivo

Manter plano de contas, diários, lançamentos equilibrados, razão, balancetes, períodos, apuramento, encerramento e demonstrações, com rasto até ao frete, à factura, ao stock, ao combustível, à manutenção ou ao salário que lhes deu origem.

## Essencial e futuro

Essencial: o que a secção 2.8 lista em contabilidade, mais a configuração de impostos e taxas e a moeda de referência.

Futuro: sistemas fiscais e contabilísticos externos (FR-FUT-08). A primeira versão contabiliza dentro do SARES-ERP. Não entrega um ficheiro legal específico, porque o formato legal não foi indicado (DEC-009, DEC-079).

## Entidades

Plano de contas, Conta, Diário, Período, Lançamento, Linha de lançamento. As facturas, recebimentos, pagamentos, movimentos de stock valorizados, abastecimentos e processamentos são origens, não diários paralelos.

## Lançamento

```mermaid
flowchart LR
  A[Documento ou operacao de origem] --> B[Lancamento proposto]
  B --> C{Linhas equilibradas e periodo aberto}
  C -->|Sim| D[Lancamento registado]
  C -->|Nao| E[Recusa]
  D --> F[Razao e balancete]
  F --> G[Demonstracoes]
  G --> H[Apuramento e encerramento]
```

## Processos

### Configurar

| | |
| --- | --- |
| Entradas | Contas, diários, períodos, impostos e taxas, moeda. |
| Saídas | Estrutura pronta a receber lançamentos. |
| Validações | Nenhuma conta nacional é inserida pelo produto. Kwanza é a moeda de referência inicial. Períodos não se sobrepõem de forma que um mesmo lançamento caiba em dois; o calendário concreto é configuração. |
| Consequências | As outras áreas podem mapear os seus efeitos para contas. Sem mapeamento, o efeito financeiro fica visível na origem e o lançamento automático não é inventado para uma conta imaginária: fica pendente de configuração, de forma explícita. |

### Lançar a partir da operação

| | |
| --- | --- |
| Entradas | Factura de cliente confirmada, nota de crédito, recebimento, factura de fornecedor, pagamento, custo de combustível, custo de manutenção, processamento salarial, ajuste de stock quando houver valor. |
| Saídas | Lançamento com origem. |
| Validações | RN-08, RN-10, RN-52. Período aberto. Imposto só se houver configuração (RN-23). |
| Consequências | Razão e balancete incluem o lançamento. A origem continua navegável. |

### Lançar manualmente

| | |
| --- | --- |
| Entradas | Diário, período, linhas. |
| Saídas | Lançamento. |
| Validações | RN-08. Quem lança tem permissão de contabilidade. |
| Consequências | Também entra no razão. A origem é o próprio lançamento manual. |

### Apurar e encerrar

| | |
| --- | --- |
| Entradas | Período e saldos. |
| Saídas | Apuramento de resultados e período encerrado, quando o utilizador autorizado o fizer. |
| Validações | O grau de automatismo é DEC-098. O que fica bloqueado depois do fecho é DEC-035. Até lá, o mínimo é: um período marcado como encerrado não recebe lançamentos novos. |
| Consequências | Demonstrações podem ser produzidas com os saldos desse período. O modelo oficial das demonstrações é DEC-079: o sistema tem de conseguir apresentar resultados, balanço e a demais demonstração que a configuração descrever, sem trazer um modelo angolano pré-definido. |

«Demonstrações financeiras» está confirmado como capacidade. Os nomes e as rubricas legais não.

## Equilíbrio

A soma dos débitos do lançamento é igual à soma dos créditos. Não há lançamento de uma linha só. A especificação não escolhe nomenclatura de débito e crédito alternativa; o princípio pedido é o equilíbrio.

## Dependências

Todas as áreas que geram valor. Finanças é a origem mais directa. WMS contribui quando o stock tem valor. Sem DEC-022, ajustes de quantidade existem e o lançamento de valor correspondente espera pelo método.

Filiais: os lançamentos pertencem à empresa. Consolidação entre filiais é DEC-087. Não foi criado um plano de contas por filial.

## Critérios de aceitação

AC-ACC-01 a AC-ACC-04.
