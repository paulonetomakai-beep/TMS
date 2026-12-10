# Compras e fornecedores

Área de abastecimento do mesmo ERP. Requisitos: FR-PRC-01 a FR-PRC-09. Processo P4.

## Objectivo

Ir da necessidade interna ao fornecedor, à comparação, à ordem, à recepção de bens ou à confirmação do serviço, e à factura que contas a pagar e a contabilidade reconhecem.

## Essencial e futuro

Essencial: cadastro de fornecedores, requisições, aprovações, pedidos de cotação, comparação de propostas, ordens de compra, recepção, contratação de serviços, facturas de fornecedores e avaliação.

Futuro: portal de fornecedores (FR-FUT-06).

## Entidades

Fornecedor, Requisição, Aprovação, Pedido de cotação a fornecedor, Proposta de fornecedor, Ordem de compra, Linha, Recepção, Factura de fornecedor, Avaliação.

Artigo, Armazém e Ordem de trabalho são referenciados, não recriados.

## Ciclo

O ciclo completo está em P4. Uma compra de serviço de manutenção pode não ter recepção em armazém: a confirmação do serviço substitui a entrada de stock e a factura segue na mesma para contas a pagar.

```mermaid
flowchart TD
  A[Necessidade] --> B[Requisicao]
  B --> C[Aprovacao]
  C --> D[Cotacoes]
  D --> E[Ordem]
  E --> F[Recepcao de bens ou confirmacao de servico]
  F --> G[Factura do fornecedor]
```

O texto não diz que toda a compra tem de passar por três cotações. Diz que o sistema cobre pedidos de cotação e comparação. Uma ordem sem cotação prévia não está proibida nem tornada obrigatória. Fica registado como flexibilidade não fechada: a empresa pode exigir cotação por configuração, mas esse parâmetro não foi pedido de forma explícita. Não crio a obrigação.

## Processos

### Requisitar e aprovar

| | |
| --- | --- |
| Entradas | Artigo ou serviço, quantidade, motivo, origem (armazém, manutenção, combustível ou outra área interna). |
| Saídas | Requisição aprovada ou recusada. |
| Validações | Há um acto de aprovação (FR-PRC-03). Limites de valor: DEC-019. Quem pede e quem aprova devem poder ser pessoas diferentes, pela separação proposta. |
| Consequências | Só a requisição aprovada deve seguir para ordem. O documento-fonte não descreve compra de excepção sem aprovação; por isso a especificação não abre esse atalho. |

### Cotar e encomendar

| | |
| --- | --- |
| Entradas | Fornecedores, propostas, requisição aprovada. |
| Saídas | Comparação e ordem de compra. |
| Validações | RN-54. Fornecedor único (RN-42). |
| Consequências | A ordem é compromisso. Não altera stock (RN-55) nem cria dívida até à factura. |

### Receber bens

| | |
| --- | --- |
| Entradas | Ordem, quantidades, conferência do WMS. |
| Saídas | Recepção e movimento de stock. |
| Validações | A recepção é a do WMS, não uma recepção paralela em compras. |
| Consequências | A quantidade disponível muda no armazém. A factura pode referenciar a recepção. |

### Contratar serviço

| | |
| --- | --- |
| Entradas | Fornecedor, serviço, ligação à ordem de manutenção quando for oficina. |
| Saídas | Serviço confirmado e custo na ordem de manutenção, se essa for a origem. |
| Validações | RN-49. |
| Consequências | Não há entrada em armazém. Há obrigação quando a factura chega. |

### Factura e avaliação

| | |
| --- | --- |
| Entradas | Factura do fornecedor, histórico de entregas e serviços. |
| Saídas | A mesma factura em contas a pagar. Registo de avaliação, se a empresa avaliar. |
| Validações | RN-46. Critérios de avaliação não são impostos (DEC-031). |
| Consequências | Pagamento e lançamento seguem no financeiro. |

Combustível comprado a fornecedor usa este fornecedor e esta factura, para não haver um circuito de compras invisível (especificação de combustível).

## Dependências

WMS, CMMS, combustível, finanças, contabilidade, documentos. CRM não gere fornecedores.

## Critérios de aceitação

AC-PRC-01 a AC-PRC-04.
