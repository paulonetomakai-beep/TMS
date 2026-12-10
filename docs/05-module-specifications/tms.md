# TMS

Gestão das operações de transporte dentro do ERP. Requisitos: FR-TMS-01 a FR-TMS-17. Processo P1 e P2.

## Objectivo

Conduzir o frete desde a solicitação até ao encerramento operacional, com viatura, motorista, carga, evidência de entrega, custos e receitas, e entregar esse resultado à facturação da empresa.

## Essencial e futuro

Essencial: tudo o que está na secção 2.1 do documento-fonte, incluindo frota própria e subcontratada, capacidade, atrasos, ocorrências, incidentes, comprovativos e rentabilidade do frete.

Futuro e por isso ausente: GPS, telemática, localização automática, optimização de rotas, assinatura electrónica, portal e aplicação móvel do motorista.

Acompanhamento essencial é operacional e registado. Planeamento essencial regista a rota. Leituras DEC-048 e DEC-055.

## Entidades

Usa Cliente, Contrato, Serviço, Solicitação, Frete, Carga, Local, Viagem, Rota, Operação de carga ou descarga, Ocorrência, Comprovativo, Viatura, Motorista, Fornecedor quando há subcontratação.

Não cria viatura, motorista nem cliente.

## Ciclo do frete

Estados nomeados pelo encadeamento do documento-fonte. Não é uma lista fechada de códigos (DEC-002). Cancelamento não está especificado.

```mermaid
flowchart TD
  A[Solicitacao] --> B[Frete registado]
  B --> C[Planeado e programado]
  C --> D[Recursos alocados]
  D --> E[Em execucao]
  E --> F[Entrega registada]
  F --> G[Encerramento operacional]
  G --> H[Custos e receitas]
  H --> I[Facturacao no financeiro]
  E --> J[Atraso ocorrencia ou incidente]
  J --> E
```

Um frete em execução pode acumular ocorrências sem mudar para um estado chamado «incidente». O incidente é um facto, não um estado obrigatório.

## Processos

### Abrir solicitação e frete

| | |
| --- | --- |
| Entradas | Cliente, origem, destino, locais de operação, carga, serviço contratado ou pedido directo. |
| Saídas | Solicitação e frete. |
| Validações | Cliente existe (RN-41). Origem, destino e locais são Locais. A carga descreve a mercadoria; só liga a artigo de stock se DEC-013 o mandar. |
| Consequências | O frete passa a ser a âncora de viagem, custo, receita e documento. |

### Planear e alocar

| | |
| --- | --- |
| Entradas | Frete, capacidade necessária, viaturas, reboques, motoristas, ou fornecedor subcontratado. |
| Saídas | Programação, viagem, rota registada, atribuições. |
| Validações | RN-01, RN-02, RN-03, RN-51. Capacidade é comparada na unidade que DEC-012 vier a fixar; até lá o sistema guarda a capacidade pedida e a capacidade registada da viatura sem converter unidades que ninguém definiu. Subcontratação referencia fornecedor e não marca uma viatura indisponível da frota própria como se fosse ela a executar, salvo se DEC-015 disser que essa viatura subcontratada está na frota. |
| Consequências | Viatura e motorista ficam atribuídos. A frota passa a ter utilização. O RH tem a atribuição do motorista interno. |

### Executar, entregar e encerrar

| | |
| --- | --- |
| Entradas | Estados registados, atrasos, ocorrências, incidentes, operações de carga e descarga, comprovativo, quilometragem ou horas se forem recolhidas na viagem. |
| Saídas | Frete operacionalmente encerrado, ou recusa de encerramento. |
| Validações | RN-04 e RN-22. Sem a lista de requisitos, não se exige mais do que o que estiver configurado; o comprovativo é o requisito já nomeado e deve poder ser exigido por configuração. |
| Consequências | O frete pode ser facturado (P1). Custos e receitas ficam ligados ao frete (FR-TMS-16). Histórico de serviços do cliente inclui este frete. |

### Carga e descarga com armazém

| | |
| --- | --- |
| Entradas | Operação no local; existência em armazém se a mercadoria for da empresa. |
| Saídas | Operação registada e, quando aplicável, reserva, picking ou movimento. |
| Validações | Se a carga não é stock, o WMS não é obrigado a movimentar quantidade (DEC-013). Se é stock, RN-05 aplica-se. |
| Consequências | Não há duas cargas, uma no TMS e outra no WMS, para a mesma mercadoria da empresa. |

## Dependências

CRM ou, no mínimo, o cliente. Frota e RH para recursos próprios. Compras e fornecedor para subcontratação. WMS de forma condicional. Finanças e contabilidade para o encerramento financeiro. Documentos para comprovativos e documentos de frete.

O TMS não fica concluído quando só cria e edita fretes. Falta a ligação à disponibilidade, à entrega e à factura.

## Critérios de aceitação

AC-TMS-01 a AC-TMS-08.
