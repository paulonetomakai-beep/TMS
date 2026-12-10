# 06 — Processos empresariais

Os processos abaixo são os seis fluxos pedidos na secção 3 do documento-fonte, mais o ciclo documental que a secção 2.10 torna transversal. Cada um indica entradas, saídas, validações e consequências. Onde o texto não chega, a validação remete para uma decisão em aberto em vez de inventar um passo.

Entidades partilhadas: ver [08-data-model.md](08-data-model.md). Regras: [07-business-rules.md](07-business-rules.md).

## Mapa de dependência

```mermaid
flowchart LR
  subgraph comercial [Comercial]
    CRM[CRM]
  end
  subgraph operacao [Operacao]
    TMS[TMS]
    FLT[Frota]
    HR[RH]
    WMS[WMS]
    CMMS[CMMS]
    FUEL[Combustivel]
  end
  subgraph abastecimento [Abastecimento]
    PRC[Compras]
  end
  subgraph valor [Valor]
    FIN[Financas]
    ACC[Contabilidade]
  end
  CRM --> TMS
  FLT --> TMS
  HR --> TMS
  TMS --> FIN
  WMS --> TMS
  CMMS --> FLT
  CMMS --> WMS
  CMMS --> PRC
  PRC --> WMS
  PRC --> FIN
  FUEL --> FLT
  FUEL --> FIN
  FIN --> ACC
  HR --> FIN
```

A gestão documental não é uma caixa paralela: liga-se a cada acto que produz evidência.

## P1 — Do cliente à contabilidade

Fluxo confirmado: Cliente → CRM → Cotação → Contrato → TMS → Frete → Entrega → Facturação → Recebimento → Contabilidade.

```mermaid
flowchart TD
  A[Cliente e contacto] --> B[Oportunidade e pedido de cotacao]
  B --> C[Proposta]
  C --> D[Contrato e tarifario]
  D --> E[Solicitacao de transporte]
  E --> F[Frete planeado e executado]
  F --> G[Entrega e comprovativo]
  G --> H[Encerramento operacional]
  H --> I[Factura de cliente]
  I --> J[Recebimento]
  J --> K[Lancamento contabilistico]
  H --> L[Custos e receita do frete]
  L --> M[Rentabilidade do frete e do cliente]
```

| | |
| --- | --- |
| Entradas | Cliente, contacto, pedido comercial, serviço, tarifário ou contrato, solicitação de transporte, execução do frete, comprovativo, valores. |
| Saídas | Proposta, contrato, frete, factura, saldo de cliente, recebimento, lançamentos, rentabilidade. |
| Validações | O frete usa o cliente único. O encerramento operacional respeita RN-04. A factura confirmada respeita RN-07. O lançamento respeita RN-08. O recebimento referencia a factura e o cliente. Efeito contabilístico referencia a origem (FR-ACC-08). |
| Consequências | Histórico de serviços do cliente actualiza-se com o frete. A receita fica visível na rentabilidade do cliente e do frete. O saldo de contas a receber muda com a factura e com o recebimento. |
| Não definido | Estrutura do preço (DEC-054), requisitos de entrega (DEC-006), uma ou várias facturas (DEC-044), bloqueio por crédito (DEC-020), nota de crédito (DEC-045), impostos (DEC-009). |

O CRM não factura por um circuito próprio. A facturação é o acto financeiro do mesmo serviço.

## P2 — Planeamento e viagem

Fluxo confirmado: TMS → Planeamento → Disponibilidade da frota → Motorista → Viatura → Viagem → Entrega.

```mermaid
flowchart TD
  A[Frete a planear] --> B[Capacidade e locais]
  B --> C{Frota propria ou subcontratada}
  C -->|Propria| D[Viatura disponivel]
  C -->|Subcontratada| E[Servico de fornecedor]
  D --> F[Motorista disponivel]
  F --> G[Atribuicao e viagem]
  E --> G
  G --> H[Carga]
  H --> I[Acompanhamento operacional]
  I --> J[Descarga e comprovativo]
  J --> K[Encerramento operacional]
```

| | |
| --- | --- |
| Entradas | Frete, origem, destino, locais, capacidade necessária, viaturas, motoristas, contratos de subcontratação quando existam. |
| Saídas | Programação, atribuição, viagem, rota registada, operações de carga e descarga, ocorrências, comprovativo, estado do frete. |
| Validações | RN-01 e RN-02 sobre a viatura. RN-03 sobre o motorista. A viatura e o motorista atribuídos ficam ligados à viagem. Subcontratação não cria um cliente nem uma viatura «fantasma» sem decisão (DEC-015). |
| Consequências | A frota ganha utilização, quilometragem ou horas quando estas são registadas. O RH vê a atribuição do motorista interno. A entrega alimenta P1. Se a carga estiver em armazém da empresa, o WMS participa (DEC-013). |
| Não definido | Estados fechados (DEC-002, DEC-003), unidade de capacidade (DEC-012), GPS (fora da primeira versão), optimização de rota (fora). |

Acompanhamento da primeira versão: estados, atrasos, ocorrências e incidentes registados por utilizadores. Não há posição automática.

## P3 — Manutenção até à contabilidade

Fluxo confirmado: CMMS → Ordem de manutenção → Indisponibilidade da viatura → Armazém → Peças → Compras → Custos → Contabilidade.

```mermaid
flowchart TD
  A[Pedido avaria plano ou inspeccao] --> B[Ordem de trabalho]
  B --> C[Viatura indisponivel]
  C --> D{Ha pecas?}
  D -->|Em stock| E[Reserva e saida WMS]
  D -->|Sem stock| F[Requisicao de compra]
  F --> G[Recepcao no WMS]
  G --> E
  B --> H{Servico externo?}
  H -->|Sim| I[Fornecedor e compra de servico]
  E --> J[Custos da ordem]
  I --> J
  B --> K[Mao de obra]
  K --> J
  J --> L[Custo do activo e lancamentos]
  B --> M[Conclusao e historico]
  M --> N[Disponibilidade reavaliada]
```

| | |
| --- | --- |
| Entradas | Activo ou viatura, pedido, avaria, plano ou inspecção, peças, fornecedor, mão-de-obra. |
| Saídas | Ordem de trabalho, indisponibilidade, movimentos de stock, compra, custo do activo, lançamentos, histórico. |
| Validações | A viatura em manutenção não é disponível (RN-02). A saída de peças respeita RN-05. A ordem só se considera completa com histórico de execução e custos (RN-06). Peças saem do stock da empresa (FR-CMMS-11). Oficina é fornecedor (FR-CMMS-12). |
| Consequências | O TMS não pode atribuir a viatura enquanto estiver indisponível (RN-01). O custo segue para a viatura e para a contabilidade. Compras e contas a pagar tratam o serviço externo e as peças compradas. |
| Não definido | Momento exacto da indisponibilidade (DEC-065), gatilho preventivo (DEC-064), custo da mão-de-obra interna (DEC-066), alçadas de compra (DEC-019). |

## P4 — Compras até ao stock e ao pagamento

Fluxo confirmado: Compras → Fornecedor → Ordem de compra → Recepção → WMS → Stock → Contas a pagar.

```mermaid
flowchart TD
  A[Requisicao] --> B[Aprovacao]
  B --> C[Cotacao a fornecedores]
  C --> D[Comparacao]
  D --> E[Ordem de compra]
  E --> F{Bem ou servico}
  F -->|Bem| G[Recepcao e conferencia]
  G --> H[Stock WMS]
  F -->|Servico| I[Confirmacao do servico]
  H --> J[Factura do fornecedor]
  I --> J
  J --> K[Obrigacao e pagamento]
  K --> L[Lancamento]
```

| | |
| --- | --- |
| Entradas | Necessidade interna, fornecedor, propostas, bens ou serviço, factura do fornecedor. |
| Saídas | Requisição, aprovação, comparação, ordem, stock ou serviço recebido, obrigação, pagamento, lançamento. |
| Validações | Não há recepção de bens de stock fora do WMS. A factura de fornecedor é a mesma em compras, contas a pagar e contabilidade. Pagamento altera saldo e tesouraria. Lançamento equilibrado e com origem. |
| Consequências | Stock disponível muda só depois da recepção conferida, não na ordem de compra. A avaliação do fornecedor pode usar o histórico deste processo; os critérios não estão definidos (DEC-031). |
| Não definido | Alçadas (DEC-019), valorização (DEC-022), impostos na factura (DEC-009). |

Uma cotação a fornecedor não é uma cotação comercial a cliente.

## P5 — Da pessoa ao salário, passando pela operação

Fluxo confirmado: RH → Trabalhador → Motorista → Disponibilidade → Atribuição operacional → Assiduidade → Processamento salarial.

```mermaid
flowchart TD
  A[Trabalhador] --> B[Motorista interno]
  C[Prestador externo] --> D[Area consolidada de motoristas]
  B --> D
  D --> E[Disponibilidade]
  F[Ferias ausencias documentacao horario] --> E
  E --> G[Atribuicao no TMS]
  G --> H[Assiduidade e actividade]
  H --> I[Processamento salarial]
  I --> J[Custo com pessoal]
  J --> K[Contabilidade]
```

| | |
| --- | --- |
| Entradas | Dados do trabalhador, contrato, documentação, qualificações, horário, férias, ausências, atribuições, elementos de salário configurados. |
| Saídas | Disponibilidade, atribuição aceite ou recusada, assiduidade, processamento, custo, lançamentos. |
| Validações | Motorista interno é o trabalhador, não um segundo cadastro. RN-03 aplica-se antes da atribuição. O processamento não inventa regras legais: usa elementos configurados e deixa o resto em DEC-032. |
| Consequências | A viagem fica com o motorista certo. O custo com pessoal existe para análise. Não está decidido se esse custo entra no frete (DEC-041, DEC-066). |
| Não definido | Documentos que bloqueiam (DEC-007), ausências que bloqueiam (DEC-094), horas extra geradas pela viagem (DEC-061), subsídios e descontos legais (DEC-032). |

## P6 — Combustível até à contabilidade

Fluxo confirmado: Combustível → Abastecimento → Viatura → Consumo → Custos operacionais → Contabilidade.

```mermaid
flowchart TD
  A[Compra e recepcao] --> B[Deposito]
  B --> C[Abastecimento]
  C --> D[Viatura]
  C --> E[Motorista quando aplicavel]
  D --> F[Quilometragem]
  F --> G[Consumo medio e custo por km]
  C --> H[Custo operacional]
  H --> I[Lancamento]
  B --> J[Reconciliacao e consumo anormal]
```

| | |
| --- | --- |
| Entradas | Fornecedor, compra, depósito, viatura, quantidade, valor, quilometragem, motorista se aplicável. |
| Saídas | Stock de combustível, abastecimento, consumo, indicadores, custo da viatura, lançamento. |
| Validações | O abastecimento referencia uma viatura da frota. Movimentos de combustível são rastreáveis. O custo não é registado só num relatório: segue para custo operacional e contabilidade. |
| Consequências | A ficha da viatura mostra consumo. A rentabilidade da viatura pode usar este custo. Detecção de anomalia produz um sinal; não define sozinha uma sanção, porque o limiar e a consequência disciplinar não estão especificados. |
| Não definido | Domínio de stock (DEC-014), método de reconciliação (DEC-069), limiar (DEC-068), consumo por motorista (DEC-025), telemática (futuro). |

## P7 — Evidência documental

Não substitui os fluxos anteriores. Qualquer comprovativo, contrato, documento de viatura, documento de motorista, documento de frete, documento de manutenção ou documento financeiro fica no mesmo mecanismo e aponta para a entidade.

| | |
| --- | --- |
| Entradas | Ficheiro ou registo, tipo, entidade de negócio, validade quando exista. |
| Saídas | Documento consultável a partir da entidade e da gestão documental. |
| Validações | Documento sem entidade de negócio não serve de evidência de uma operação. Documento de validade expirada pode disparar RN-03 ou restrição de viatura só quando essa restrição estiver configurada. |
| Consequências | A factura, o comprovativo e a ordem de manutenção podem ser mostrados como evidência. A assinatura electrónica não é da primeira versão. |

## O que une os processos

Uma viagem não se fecha como se a factura, a viatura, o motorista e o stock fossem assuntos de outros programas. Se um efeito a jusante não puder ser aplicado, o acto que o exigia não fica silenciosamente concluído (NFR-16). O desenho técnico dessa fronteira fica para a arquitectura, sem mudar este resultado.
