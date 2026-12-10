# Mapa de cobertura do TMS legado

## Objectivo e limites

Este documento inventaria os ecrãs e fluxos locais do [TMS-Transjoran-PRO-v2.0 (9).html](../TMS-Transjoran-PRO-v2.0%20(9).html) e compara-os com o SARES-ERP. O HTML contém 39 secções de aplicação, sete grupos de navegação, persistência em `localStorage` e funções de interface/negócio no próprio ficheiro.

O mapa distingue o que está implementado de forma parcial do que ainda falta; não representa paridade total. Os valores demonstrativos e as credenciais pré-preenchidas do HTML não são migrados. Os dados SARES são persistidos por empresa e as contas usam ASP.NET Core Identity.

Integrações externas permanecem fora de âmbito nesta fase: GPS ecoogps, geocodificação Google Maps/Nominatim, OCR de facturas, assistente de IA e qualquer ligação electrónica à AGT. A interface de rotas aceita locais e distâncias introduzidos manualmente. Não há chamadas fictícias nem estados de sucesso simulados para essas integrações.

## Navegação e cobertura por ecrã

| Grupo / ecrã legado | Fluxo local identificado | Cobertura actual no SARES-ERP |
|---|---|---|
| Direcção — Painel de Controlo | KPIs executivos, período mensal/anual, custos fixos, cashflow e ponto de equilíbrio | **Implementado localmente** — painel executivo com operação, receitas, despesas e contas a receber; custos fixos/cashflow previstos exigem dados contabilísticos adicionais |
| Direcção — Conselho de Administração | Análise por área e plano de acção 30/60/90; endpoint de IA opcional | **Integração adiada** — sem análise automática; o painel local apresenta indicadores sem IA |
| Operações — Painel de Operações | Fretes, motoristas, viaturas em circulação e custos por período | **Implementado localmente** — KPIs de fretes, circulação e receita por período |
| Operações — Gestão de Operações & Fretes | Registo/planeamento/execução, filtros, importação GPS e alertas de zonas | **Parcial** — ciclo de frete, atribuição de recursos, comprovativo e encerramento; sem importação GPS ou geofencing |
| Operações — Rotas e Tabela de Fretes | Cliente, tipo de trajecto/carga, locais, itinerário, distâncias, preço, prémio, estado e observações | **Implementado nesta fatia** — catálogo por empresa, filtros, edição, activação, ligação da tarifa ao novo frete e exclusão protegida |
| Operações — Fretes Prestadores de Serviços | Registo diário por rota com histórico de preço e filtro por prestador/mês | **Parcial** — frete e tarifa persistidos; falta o livro diário separado por prestador |
| Operações — Fretes Motoristas Internos | Registo de fretes da frota interna com rota e tarifa histórica | **Parcial** — frete e motorista interno suportados; falta o livro diário dedicado |
| Operações — Resumo por Motorista | Fretes concluídos e prémios/valores por liquidar | **Parcial** — resumo mensal de fretes e módulo de liquidação TRP; continua a faltar o livro diário separado por prestador |
| Operações — Gestão da Frota & Equipamentos | Viaturas, classe, documentos, seguros, ALD e disponibilidade | **Parcial** — cadastro e disponibilidade; faltam classificação/documentação e detalhes de contratos |
| Operações — Despesas de Circulação | Combustível, portagens, avarias, multas, alimentação e despesas por viatura/motorista | **Parcial** — abastecimentos e despesas de prestadores por categoria; faltam outras despesas ligadas à operação/viatura e integração contabilística |
| Clientes — Painel de Clientes e Facturação | Facturação, cobranças, dívida e carteira por período | **Implementado localmente** — clientes, facturas confirmadas, saldo a receber e recebimentos do mês |
| Clientes — Cadastro de Clientes | Cadastro, extrato de conta/dívida e plano de pagamento | **Parcial** — cadastro CRM; faltam extratos e plano de dívida |
| Clientes — Serviços por Facturar / Facturação AGT | Seleccionar serviços, agrupar, numerar manualmente e imprimir factura | **Parcial** — facturação de fretes encerrados e recebimentos; falta numeração AGT e impressão do documento no fluxo legado |
| Clientes — Histórico de Facturas AGT | Pesquisa, agrupamento/mesclagem e estado de cobrança | **Parcial** — facturas e recebimentos persistidos; faltam agrupamento AGT, mesclagem e impressão |
| Frota — Painel de Frota e Manutenção | KPIs de oficina, custo por viatura, stock e validades | **Implementado localmente** — disponibilidade, manutenção, custos e stock abaixo do mínimo |
| Frota — Oficina & Reparações | Entrada/saída da oficina, intervenções, peças, mão-de-obra e custo | **Implementado localmente** — ordens com linhas de peças/serviços, fornecedor opcional e custo acumulado; entrada/saída fica auditável |
| Frota — Histórico de Oficina | Reparações concluídas, custo acumulado por viatura e detalhe da intervenção | **Parcial** — ordens e histórico de actividade, sem consulta histórica dedicada por viatura |
| Frota — Armazém de Oficina | Stock, lotes FIFO, Kardex, compras e saídas | **Parcial** — artigos, movimentos rastreáveis e limites de stock; faltam lotes/FIFO e Kardex |
| Frota — Pagamentos a Fornecedores | Obrigações, liquidações e referência de operação bancária | **Implementado localmente** — facturas de despesa, pagamentos parciais/totais, saldo e estado |
| RH — Painel de Recursos Humanos | Absentismo, folha, férias, subsídios e descontos por período | **Parcial** — presenças e os fluxos locais de folha, subsídios, férias e descontos estão implementados; não existem regras fiscais/laborais validadas |
| RH — Colaboradores | Cadastro, remuneração, subsídios, IBAN, INSS e BI | **Parcial** — cadastro básico de trabalhadores e motoristas; faltam dados laborais/financeiros e regras validadas |
| RH — Horas & Presenças | Dias trabalhados, faltas justificadas/injustificadas, horas extra e prémios | **Parcial** — registo mensal por colaborador, data obrigatória quando há faltas e vistas mensal/acumulada; faltam prémios de mérito |
| RH — Salários & Folha de Pagamento | Processamento mensal, recibos, mapas INSS/IRT e prestadores | **Parcial** — folha com salário base, proventos explícitos, descontos auditáveis e estado de pagamento; IRT/INSS e recibos fiscais ficam por validar |
| RH — Subsídios (Férias & Natal) | Cálculo e lançamento de subsídios por trabalhador/período | **Parcial** — lançamento explícito por trabalhador, tipo, período e valor; não há fórmula de cálculo presumida |
| RH — Férias | Calendário, dias de férias, aprovação e agendamento de subsídio | **Parcial** — datas, dias, notas e estados são auditáveis; duração, acumulação e subsídio automático continuam por validar |
| RH — Descontos | Adiantamentos/danos, saldo e dedução mensal | **Implementado localmente** — saldo, parcela mensal e aplicação única por folha; sem regras legais presumidas |
| RH — Motoristas Prestadores | Cadastro, documentos e dados bancários dos prestadores | **Parcial** — ficha externa com BI, contacto, categoria/validade da carta e dados bancários; falta gestão documental dedicada |
| RH — Motoristas Internos | Cadastro separado de motoristas internos | **Parcial** — tipo interno pode ser indicado, sem ecrã/ciclo próprio |
| RH — Pagamento Prestadores TRP | Fretes por período, despesas, descontos e recibo | **Parcial** — liquidação automática de fretes encerrados não liquidados, combustível e alimentação, descontos, recibo imprimível e marcação de pagamento; lançamento manual de colaborador ainda em falta |
| RH — Histórico de Pagamentos | Filtros, lançamentos manuais e edição controlada de liquidações | **Parcial** — histórico com pesquisa por texto, estado e período; não edita/apaga lançamentos pagos, não inclui lançamentos manuais de folha |
| RH — Listagem para o Banco | Lista de transferências por estado/ordem e impressão | **Parcial** — lista imprimível de transferências pendentes com beneficiário, banco, IBAN e valor; sem exportação bancária electrónica |
| Finanças — Painel de Finanças | Receitas/despesas, tesouraria, INSS/IRT e factura de despesa em aberto | **Implementado localmente** — receitas, contas a receber, despesas de fornecedores e pagamentos registados; IRT/INSS permanecem por validar |
| Finanças — Contabilidade (AGT) | Diário, balancete, origem automática e impressão | **Implementado localmente** — diário, balancete por conta e impressão; sem integração AGT ou regras fiscais presumidas |
| Finanças — Facturas de Despesa | Facturas de fornecedores classificadas e contabilizadas | **Implementado localmente** — factura, saldo, estado e pagamento local |
| Finanças — Fornecedores | Cadastro central reutilizado em compras, oficina e pagamentos | **Implementado localmente** — dados comerciais/bancários, prazo, despesas e liquidações |
| Finanças — Subcontratados Back-to-Back | Pagamento libertado após recebimento da factura cliente associada | **Implementado localmente** — contrato só pode ser criado após recebimento integral da factura do cliente |
| Sistema — Alertas de Validade | Cartas, seguros, inspecções e licenças vencidos/próximos em 30/60/90 dias | **Parcial** — painel local até 90 dias para cartas e documentos com validade; seguros/inspecções têm de ser anexados como documentos |
| Sistema — Gestão de Utilizadores | Contas e permissões por módulo | **Implementado localmente** — proprietário gere permissões de visualização/edição por módulo; convites continuam fora de âmbito |
| Sistema — GPS ecoogps | Credenciais, sincronização e últimas posições | **Adiado** — integração externa |

## Principais acções e funções de interface identificadas

Lista de handlers ligados aos controlos de cada ecrã (mais os pontos centrais de CRUD); helpers internos e funções genéricas do DOM não são enumerados um a um.

| Ecrã | Acções/handlers centrais no HTML |
|---|---|
| Pagamentos TRP | `selecionarMotoristaParaLiquidacao`, `carregarFretesPeriodo`, `adicionarDesconto`, `calcular`, `gravarLancamento`, `imprimirReciboAtual` |
| Histórico de liquidações | `abrirModalLancamentoManual`, `renderizarTabelaHistorico` |
| Listagem bancária | `renderizarTabelaBanco`, `imprimirListagemBancaria` |
| Motoristas prestadores | `abrirModalMotorista`, `renderizarTabelaMotoristas` |
| Motoristas internos | `abrirModalMotoristaInterno`, `renderizarTabelaMotoristasInternos` |
| Rotas e tarifas | `abrirModalRota`, `salvarRota`, `editarRota`, `eliminarRota`, `renderizarTabelaRotas`; configuração de mapa separada |
| Frota | `abrirModalFrota`, `abrirAssistenteViatura`, `renderizarTabelaFrota` |
| Pagamentos a fornecedores | `abrirModalPagFrota`, `renderizarPagamentosFrota`, `imprimirOrdemFornecedores` |
| Serviços por facturar | `abrirModalServicoCliente`, `emitirFacturaAgrupada`, `guardarConfigFacturacao`, `selecionarTodosPorFacturar`, `renderizarTabelaClientes` |
| Cadastro de clientes/dívidas | `abrirModalCliente`, `adicionarParcelaPlano`, `dividasPlanoSugerir`, `renderizarClientesCadastro` |
| Contabilidade | `abrirModalContManual`, `renderizarContabilidade`, `imprimirDiarioContabilidade` |
| Facturas de despesa | `abrirModalFactDespesa`, `renderizarFacturasDespesa` |
| Fretes prestadores/internos | `abrirModalOperacional`, `renderizarTabelaOperacional` |
| Painel de Controlo | `renderizarDashboard`, `salvarCustoFixo`, `alternarVisibilidadeMesPainel` |
| Painéis especializados | `renderizarPainelOperacoes`, `renderizarPainelClientes`, `renderizarPainelFrota`, `renderizarPainelRH`, `renderizarPainelFinancas` |
| Gestão de Operações | `abrirModalOperacional`, `renderizarOperacoes`, `renderConsumoOperacoes`, `importarDadosGps` |
| Alertas de validade | `renderizarAlertas` |
| Despesas de circulação | `abrirModalCombustivel`, `renderizarFacturasIA`, `lerFacturaIA`, `ampliarImagemPreview` |
| Utilizadores/permissões | `abrirModalUtilizador`, `salvarUtilizador`, `editarUtilizador` |
| RH — colaboradores | `abrirModalColaborador`, `renderizarTabelaRH`, `renderizarSubsidiosRH`, `limparDadosRH` |
| Horas/presenças | `registarHoras`, `registarHoras2`, `renderizarTabelaHoras`, `premiosSugerir`, `gravarPremiosMeritocracia` |
| Salários/folha | `processarFolha`, `processarPrestadores`, `renderizarTabelaSalarios`, `imprimirMapaINSS`, `imprimirMapaIRT` |
| Subsídios | `salvarSubsidio`, `subAtualizarValor` |
| Férias | `programarFerias`, `ferAtualizarDias`, `calcularFeriasCalendarioUI` |
| Descontos | `salvarDesconto`, `desAtualizarMensal` |
| Conselho de Administração | `renderizarConselho`, `gerarParecerConselho`; endpoint de IA é opcional |
| Oficina | `salvarOficina`, `limparFormOficina`, `ofAddIntervencao`, `ofAddPecaLinha`, `ofAddServicoLinha`, `renderizarTabelaOficina` |
| Armazém de oficina | `armazemNovoArtigo`, `armazemAjuste`, `renderizarArmazem`, `imprimirInventarioArmazem` |
| Resumo por motorista | `renderResumoMotoristas` |
| Histórico de facturas AGT | `renderizarHistoricoFacturas`, `mesclarFacturasSelecionadas` |
| Histórico de oficina | `renderizarOficinaHistorico` |
| Fornecedores | `abrirModalFornecedor`, `renderizarFornecedores` |
| Subcontratados | `abrirModalSubcontratado` |
| GPS ecoogps | `guardarGpsConfig`, `sincronizarGps` — integração adiada |

## Rotas e tarifas implementadas

O catálogo em `/workspace/rotas` cobre a parte local do ecrã legado:

- Registar e editar rotas ligadas a um cliente, com trajecto interno/interprovincial, carga, locais de carga/descarga/retorno, itinerário, distâncias de ida/volta, preço, prémio interno, estado e observações.
- Pesquisar por cliente/itinerário e filtrar tipo de carga e estado.
- Activar/inactivar uma rota. A exclusão definitiva requer o proprietário e é recusada se já existir um frete que a referencie.
- Ao criar um frete, seleccionar uma rota activa do mesmo cliente preenche origem, destino, carga, preço e prémio. O serviço valida novamente cliente, empresa e estado; não confia apenas no formulário.
- SQLite recebe uma actualização aditiva e idempotente para bases existentes; PostgreSQL recebe as migrações `AddFreightRoutes` e `LinkFreightToRoute`.

As coordenadas, pesquisa geográfica e distância calculada por mapa não são simuladas. Os campos textuais e distâncias continuam editáveis sem essas APIs.

## Alertas de validade implementados

O painel `/workspace/alertas` lista cartas de condução e documentos da empresa expirados ou com data de validade até 90 dias. Identifica vencidos e faixas de 30, 60 e 90 dias, oferece pesquisa e mostra um contador na navegação. Os dados permanecem limitados à empresa autenticada. Cartas sem validade e documentos sem data não geram alertas.

## Resumo mensal por motorista implementado

O painel `/workspace/resumo-motoristas` agrega fretes encerrados pela data de fecho e pelo motorista, apresentando contagem de fretes, receita e prémio registado para o mês escolhido. O prémio é copiado da tarifa para o frete no momento de criação, para que alterações futuras à rota não modifiquem o histórico. O relatório não marca pagamentos nem substitui o módulo de liquidação TRP.

## Liquidações de prestadores TRP implementadas

O módulo `/workspace/liquidacoes` reproduce o fluxo local de liquidação para prestadores externos: carrega fretes encerrados ainda não liquidados no período, soma combustível associado e alimentação registada como despesa, permite ajustar o combustível e discriminar outros descontos, arquiva valores e dados bancários como fotografia histórica, liga os fretes/despesas ao lançamento para impedir dupla liquidação, controla os estados pendente/pago e emite recibo/lista bancária imprimível. Portagens, avarias, gasosas e multas ficam registadas como custos da empresa e não são abatidas ao prestador.

As taxas de 10% e 6,5% são mantidas somente para reproduzir o cálculo histórico encontrado no HTML; não são apresentadas como aconselhamento ou validação legal/fiscal. As regras de folha, IRT, INSS e outros cálculos laborais continuam por validar antes de implementação. PostgreSQL recebe a migração `AddDriverSettlements`; SQLite recebe criação/actualização aditiva e repetível do esquema.

## Horas e presenças implementadas

O registo mensal associa dias trabalhados, faltas justificadas/injustificadas, horas extra e uma data de falta opcional a cada colaborador. A data passa a obrigatória quando o total de faltas é superior a zero. Os registos são actualizados por colaborador e mês, em vez de duplicados; as vistas mostram os valores do mês e o acumulado por colaborador. O absentismo apresentado é calculado a partir dos dias de trabalho e faltas registados, não de regras legais presumidas. Prémios de mérito, folha salarial e cálculos fiscais/laborais continuam por implementar/validar. PostgreSQL recebe a migração `AddAttendanceRecords`; SQLite recebe uma actualização aditiva e repetível.

## Regras de implementação para as próximas fatias

1. Manter todas as consultas e mutações limitadas à empresa autenticada.
2. Preservar histórico financeiro/operacional; não substituir valores históricos por tarifas actuais.
3. Implementar localmente os formulários, filtros, cálculos e relatórios que não dependam de terceiros.
4. Adiar GPS, mapas, OCR, IA e conectores fiscais até existirem credenciais e contratos de integração; guardar segredos apenas em configuração local ignorada pelo controlo de versões.
5. Validar regras fiscais e laborais de Angola antes de codificar cálculos de IRT, INSS, férias ou subsídios.

## Fluxos RH locais implementados nesta fatia

- Folha salarial: o utilizador informa salário base e outros proventos; os descontos activos são aplicados pela parcela mensal até ao saldo disponível, com ligação auditável entre folha e desconto. O líquido é calculado apenas como proventos menos os valores explicitamente introduzidos.
- Subsídios de férias e Natal: cada lançamento guarda trabalhador, tipo, período e valor aprovado; o estado pode ser marcado como pago ou reaberto.
- Férias: o intervalo inclusive deve coincidir com o número de dias informado; o fluxo suporta planeamento, aprovação e conclusão sem inferir direitos legais.
- Descontos: adiantamentos/danos guardam valor original, saldo, parcela mensal e período inicial; a folha impede processamento quando os descontos activos excedem os proventos.
- Todas as consultas e alterações permanecem isoladas pela empresa autenticada. SQLite recebe criação idempotente das tabelas; PostgreSQL recebe `AddHumanResourcesFlows`.
- IRT, INSS, retenções, fórmulas legais e recebimentos fiscais não são implementados.

## Verificação desta fatia

- `dotnet build src\SaresErp.Web\SaresErp.csproj --no-restore`
- `dotnet run --project tests\SaresErp.Tests\SaresErp.Tests.csproj --no-restore`
- Os testes cobrem isolamento por empresa, rotas/tarifas, alertas, resumo por motorista, cálculo TRP, descontos, prevenção de dupla liquidação, estado de pagamento, upsert/validação de presenças, folha/subsídios/férias/descontos RH, pagamentos a fornecedores, back-to-back condicionado ao recebimento, permissões por módulo, relatório contabilístico e upgrade SQLite repetível.

## Fluxos locais adicionais implementados nesta fatia

- Painéis especializados de Operações, Clientes, Frota, Finanças e Direcção usam indicadores calculados apenas a partir de dados locais da empresa.
- Facturas de despesa e pagamentos a fornecedores mantêm saldo, estado e referência operacional. O back-to-back associa factura de cliente e factura de fornecedor e só é libertado após recebimento integral do cliente.
- Diário e balancete são gerados por período a partir dos lançamentos existentes e podem ser impressos localmente.
- Utilizadores associados à empresa recebem permissões explícitas de visualização/edição por módulo; a conta proprietária mantém acesso total.
- Viaturas guardam dados operacionais locais e ordens de oficina podem incluir peças/serviços com custo acumulado e fornecedor.
- PostgreSQL recebe `AddLegacyLocalFlows`; SQLite recebe criação/alteração aditiva e idempotente para bases existentes.
