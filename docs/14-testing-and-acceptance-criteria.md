# 14 — Testes e critérios de aceitação

Estratégia pedida pela secção 13 do documento-fonte. Um critério é verificável quando um teste pode passar ou falhar sem interpretar uma lacuna. Onde o resultado depende de decisão em aberto, o critério diz qual é a configuração usada no teste.

Não há stack de testes. «Teste» aqui é a prova do comportamento, independentemente da ferramenta.

## O que significa módulo concluído

Não basta criar, consultar, alterar e anular registos. Para cada área, os critérios de integração abaixo têm de passar. CRUD pode ser necessário e não é suficiente (BR-25).

## Transversais

| ID | Critério |
| --- | --- |
| AC-X-01 | O cliente criado no CRM é o que o TMS e a factura usam, sem novo cadastro. |
| AC-X-02 | A viatura recusada por RN-01 ou RN-02 não entra numa atribuição nova. |
| AC-X-03 | O motorista interno é o trabalhador. A viagem mostra essa pessoa. |
| AC-X-04 | A factura confirmada no financeiro é a que a contabilidade referencia. Não há segunda numeração paralela. |
| AC-X-05 | Um lançamento automático sem documento de origem é recusado. |
| AC-X-06 | Um lançamento em que débitos e créditos não coincidem é recusado. |
| AC-X-07 | Uma saída acima do disponível, sem autorização registada, é recusada e o stock não muda. |
| AC-X-08 | A peça consumida na ordem de manutenção reduz o stock do WMS e fica no custo da ordem. |
| AC-X-09 | A ordem de compra, por si, não aumenta stock. A recepção conferida aumenta. |
| AC-X-10 | O comprovativo fica consultável no frete e na gestão documental. |
| AC-X-11 | Nenhuma funcionalidade FR-FUT é necessária para concluir os cenários essenciais. |

## CRM

| ID | Critério |
| --- | --- |
| AC-CRM-01 | Um cliente com contacto, proposta e contrato é usado numa solicitação de transporte sem reescrever a identificação. |
| AC-CRM-02 | O histórico de serviços do cliente lista o frete executado para ele. |
| AC-CRM-03 | Uma reclamação pode referenciar um frete desse cliente e não altera o estado do frete. |
| AC-CRM-04 | A rentabilidade do cliente usa as facturas e os custos ligados, e não um valor introduzido à mão no CRM. |

## TMS

| ID | Critério |
| --- | --- |
| AC-TMS-01 | Uma solicitação com cliente, origem, destino e carga cria um frete rastreável. |
| AC-TMS-02 | A alocação de viatura indisponível falha e a viagem não fica atribuída. |
| AC-TMS-03 | A alocação de viatura em manutenção falha. |
| AC-TMS-04 | A alocação de motorista com restrição configurada por documento expirado falha. Com a restrição desligada no teste, a atribuição não falha por esse motivo. |
| AC-TMS-05 | Uma ocorrência de atraso fica no frete sem apagar o resto da execução. |
| AC-TMS-06 | Com o comprovativo configurado como requisito de entrega, o encerramento sem comprovativo falha. Com o comprovativo presente, o encerramento operacional sucede. |
| AC-TMS-07 | O frete encerrado expõe custos e receitas ligados a esse frete para facturação. |
| AC-TMS-08 | Uma viagem de frota própria e uma viagem subcontratada a fornecedor são distinguíveis. A subcontratada não marca uma viatura própria como executante. |

## WMS

| ID | Critério |
| --- | --- |
| AC-WMS-01 | Armazém, área, zona e posição existem em hierarquia e o artigo é arrumado numa posição. |
| AC-WMS-02 | A recepção conferida de uma ordem aumenta a existência. A mesma ordem, antes da recepção, não o faz. |
| AC-WMS-03 | A conferência rejeitada não aumenta stock. |
| AC-WMS-04 | Reserva seguida de saída deixa rasto com origem, artigo, quantidade, data e utilizador. |
| AC-WMS-05 | Transferência interna conserva a quantidade total. |
| AC-WMS-06 | Contagem aceite que difere da existência gera ajuste rastreável. Artigo sem lote não exige lote. Artigo marcado como sujeito a lote exige lote no movimento. |

## Frota

| ID | Critério |
| --- | --- |
| AC-FLT-01 | Os tipos nomeados podem ser registados, incluindo tractor e reboque como viaturas. |
| AC-FLT-02 | Modalidades propriedade, aluguer, leasing e subcontratação podem ser registadas. |
| AC-FLT-03 | Atribuição aceite aparece no histórico de utilização da mesma viatura. |
| AC-FLT-04 | Quilometragem registada na viatura é a que o combustível pode usar no consumo médio. |

## CMMS

| ID | Critério |
| --- | --- |
| AC-CMMS-01 | A ordem sobre um camião usa a viatura da frota, não um activo duplicado. |
| AC-CMMS-02 | Ao marcar a viatura em manutenção, a frota deixa de a oferecer como disponível. |
| AC-CMMS-03 | A ordem não conclui sem registo de execução e de custos. Custo zero explícito satisfaz o registo de custos. |
| AC-CMMS-04 | Serviço externo fica ligado a um fornecedor e pode originar factura de fornecedor. |
| AC-CMMS-05 | O histórico da viatura mostra as ordens anteriores depois de concluídas. |

## Combustível

| ID | Critério |
| --- | --- |
| AC-FUEL-01 | Compra e recepção aumentam o depósito e referenciam o fornecedor único. |
| AC-FUEL-02 | Abastecimento sem viatura da frota é recusado. |
| AC-FUEL-03 | Com quantidade e quilometragem, o consumo médio e o custo por quilómetro calculam-se. Sem quilometragem, o resultado não é apresentado como zero. |
| AC-FUEL-04 | O custo do abastecimento fica disponível para a viatura e para um lançamento com origem. |

## RH

| ID | Critério |
| --- | --- |
| AC-HR-01 | Trabalhador marcado como motorista interno aparece na escolha da viagem. |
| AC-HR-02 | Prestador externo aparece na área de motoristas sem processamento salarial de trabalhador. |
| AC-HR-03 | Ausência configurada como bloqueante impede a atribuição. Ausência não configurada como bloqueante não impede por si. |
| AC-HR-04 | Processamento com linhas configuradas produz custo com pessoal. Não produz um desconto legal que não esteja numa linha configurada. |

## Compras

| ID | Critério |
| --- | --- |
| AC-PRC-01 | Requisição não aprovada não gera ordem. |
| AC-PRC-02 | Comparação de propostas de fornecedor não altera o pedido de cotação comercial de um cliente. |
| AC-PRC-03 | Recepção de bens é visível no WMS como entrada. |
| AC-PRC-04 | Factura ligada à ordem é a factura em contas a pagar. |

## Finanças

| ID | Critério |
| --- | --- |
| AC-FIN-01 | Factura em preparação pode ser corrigida. Factura confirmada não pode ser alterada directamente. |
| AC-FIN-02 | Recebimento reduz o saldo do cliente e cria movimento na conta de tesouraria indicada. |
| AC-FIN-03 | O controlo de crédito mostra o saldo em aberto. Com DEC-020 por decidir, o teste essencial não exige bloqueio do frete. |
| AC-FIN-04 | Pagamento a fornecedor reduz o saldo e a tesouraria, sobre a mesma factura de compras. |
| AC-FIN-05 | Antiguidade agrupa saldos pelos escalões configurados no teste. |
| AC-FIN-06 | Rentabilidade do frete iguala a receita ligada menos os custos ligados. Não inclui um custo que o teste não tenha ligado ao frete. |

## Contabilidade

| ID | Critério |
| --- | --- |
| AC-ACC-01 | Plano de contas de teste, introduzido na configuração, é o usado. Não aparece um plano pré-carregado. |
| AC-ACC-02 | Factura confirmada gera lançamento equilibrado que referencia essa factura. |
| AC-ACC-03 | Razão e balancete incluem esse lançamento. |
| AC-ACC-04 | Período encerrado recusa lançamento novo. |

## Documentos

| ID | Critério |
| --- | --- |
| AC-DOC-01 | O mesmo comprovativo é aberto pelo frete e pela gestão documental. |
| AC-DOC-02 | Documento de trabalhador marcado como sensível não é visível para o perfil que, na matriz do teste, só pode escolher o motorista. |

## Qualidades sem meta

NFR de tempo, disponibilidade, backup e acessibilidade não têm critério de aceitação numérico até DEC-026, DEC-027 e DEC-028. Têm critério de existência quando a arquitectura for aprovada: a proposta técnica tem de dizer como cada NFR será provado.

## Regressão mínima de integração

Antes de dar como concluída uma alteração a qualquer área, repetir os AC-X que toquem nas entidades alteradas. Exemplo: mudar stock obriga a repetir AC-X-07, AC-X-08 e AC-X-09. Mudar faturação obriga a repetir AC-X-04, AC-X-05, AC-FIN-01 e AC-ACC-02.

Quem aceita em nome da empresa não está definido (não foi criado um papel de aceitação formal para além da administração como interessada).
