# Gestão de combustível

Área de combustível do mesmo ERP. Requisitos: FR-FUEL-01 a FR-FUEL-12. Processo P6.

## Objectivo

Ligar o combustível comprado ao depósito, à viatura que o consumiu, ao custo dessa viatura e à contabilidade, e tornar visíveis o consumo médio, o custo por quilómetro, a reconciliação e os desvios.

## Essencial e futuro

Essencial: compras e recepção, fornecedores, depósitos, movimentos, abastecimentos, consumo por viatura, consumo por motorista quando aplicável, quilometragem, consumo médio, custo por quilómetro, reconciliação, detecção de consumos anormais, despesas e relatórios.

Futuro: dispositivos de monitorização e telemática (FR-FUT-01, FR-FUT-03). A quilometragem da primeira versão é a que a frota ou o abastecimento registam (DEC-070).

## Entidades

Fornecedor, Depósito, Movimento de combustível, Abastecimento, Viatura, Motorista. Custo e lançamento são os do financeiro.

DEC-014 impede tratar já o depósito como posição WMS ou como stock totalmente separado sem o dizer. Os actos de stock de combustível existem de qualquer forma: entrada, saída e reconciliação têm de ser rastreáveis. Se a decisão for unificar, estes actos passam a ser movimentos do artigo combustível no WMS, sem segundo saldo.

## Ciclo

```mermaid
flowchart LR
  A[Compra ao fornecedor] --> B[Recepcao no deposito]
  B --> C[Existencia]
  C --> D[Abastecimento da viatura]
  D --> E[Consumo e custo]
  E --> F[Contabilidade]
  C --> G[Reconciliacao]
  E --> H[Consumo medio e custo por km]
  E --> I[Sinal de anomalia]
```

## Processos

### Comprar e receber

| | |
| --- | --- |
| Entradas | Fornecedor, quantidade, valor, depósito. |
| Saídas | Compra e entrada em depósito. |
| Validações | Fornecedor único (RN-42). A entrada é movimento rastreável. Imposto sobre combustível não é calculado por uma regra embutida (RN-32). |
| Consequências | O depósito aumenta. A despesa pode ser contabilizada. Se a compra seguir o circuito de compras, a factura de fornecedor é a de P4. O documento-fonte pede compras de combustível e também o módulo de compras. A leitura integrada é: a compra de combustível não tem um segundo fornecedor nem uma segunda factura. |

### Abastecer

| | |
| --- | --- |
| Entradas | Viatura, quantidade, valor, depósito ou compra directa, quilometragem, motorista se aplicável. |
| Saídas | Abastecimento e redução do depósito quando o combustível saiu de depósito. |
| Validações | RN-50. A viatura existe na frota. O motorista, se vier preenchido, existe na área consolidada. Não se exige motorista enquanto DEC-025 não disser que aquele abastecimento o exige. |
| Consequências | A ficha da viatura passa a mostrar o consumo. O custo operacional existe. |

### Medir e reconciliar

| | |
| --- | --- |
| Entradas | Abastecimentos, quilometragem da viatura, existências do depósito, contagem ou medição que a empresa registe. |
| Saídas | Consumo médio, custo por quilómetro, diferença de reconciliação, sinal de consumo anormal. |
| Validações | Consumo médio e custo por quilómetro só se calculam quando há quilometragem e quantidade ou valor. Sem denominador, o indicador fica sem resultado, não com um zero enganador. O limiar de anomalia é RN-27. O método de reconciliação é DEC-069: até lá, a especificação exige que entradas, saídas e existência possam ser comparadas, e não fixa a fórmula da perda. |
| Consequências | Relatórios de despesas. Lançamento da diferença apenas quando o método e a conta estiverem definidos. Não há sanção automática ao motorista. |

## Dependências

Frota, fornecedores, finanças, contabilidade. RH só quando o motorista é indicado. Compras para não duplicar a factura. WMS apenas se DEC-014 unificar o stock.

## Critérios de aceitação

AC-FUEL-01 a AC-FUEL-04.
