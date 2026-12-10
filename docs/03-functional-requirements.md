# 03 — Requisitos funcionais

Catálogo normativo. Cada requisito confirma um ponto de `sares_erp_all_documentation.md`. A narrativa de processo está nas especificações de módulo. O que o texto não detalha não foi promovido a requisito: fica em [17-open-decisions.md](17-open-decisions.md).

Legenda de versão: **Essencial** entra na primeira versão; **Futuro** está excluído dela pela secção 10.

## Organização

Necessários porque o documento-fonte pede empresa, filiais, departamentos e preparação multi-unidade.

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-ORG-01 | Registar a empresa e as suas filiais. | Essencial |
| FR-ORG-02 | Registar departamentos. | Essencial |
| FR-ORG-03 | Associar operações e análise financeira a departamentos e centros de custo. A estrutura do centro de custo está em aberto (DEC-034). | Essencial |

## Segurança

Detalhe em [10-users-and-permissions.md](10-users-and-permissions.md).

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-SEC-01 | Autenticar utilizadores da empresa. Portais externos são futuros (DEC-080). | Essencial |
| FR-SEC-02 | Autorizar por perfil, por módulo e por acção. | Essencial |
| FR-SEC-03 | Suportar aprovações. As compras têm aprovações. Outros actos estão em DEC-081. | Essencial |
| FR-SEC-04 | Separar responsabilidades. A matriz concreta está por aprovar (DEC-018). | Essencial |
| FR-SEC-05 | Registar auditoria e histórico de operações. | Essencial |
| FR-SEC-06 | Proteger dados e restringir informação sensível. As categorias legais estão em DEC-037. | Essencial |

## CRM

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-CRM-01 | Cadastrar e classificar clientes. A taxonomia está em DEC-053. | Essencial |
| FR-CRM-02 | Registar contactos e histórico de relacionamento. | Essencial |
| FR-CRM-03 | Registar prospecção comercial. | Essencial |
| FR-CRM-04 | Registar oportunidades de negócio. Estados do funil em DEC-076. | Essencial |
| FR-CRM-05 | Registar pedidos de cotação de clientes. Não são pedidos de cotação a fornecedores. | Essencial |
| FR-CRM-06 | Elaborar propostas comerciais. | Essencial |
| FR-CRM-07 | Manter serviços e tarifários. A estrutura de preço está em DEC-054. | Essencial |
| FR-CRM-08 | Registar contratos e acordos com o cliente. | Essencial |
| FR-CRM-09 | Acompanhar a actividade comercial. | Essencial |
| FR-CRM-10 | Registar reclamações e ocorrências comerciais. | Essencial |
| FR-CRM-11 | Consultar o histórico de serviços do cliente, vindo da operação. | Essencial |
| FR-CRM-12 | Registar satisfação do cliente. O método está em DEC-030. | Essencial |
| FR-CRM-13 | Analisar rentabilidade por cliente com dados de receitas e custos, não com um cálculo paralelo. Rateio em DEC-023. | Essencial |

## TMS

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-TMS-01 | Registar pedidos e solicitações de transporte. | Essencial |
| FR-TMS-02 | Registar e gerir fretes ligados ao cliente e aos serviços contratados. | Essencial |
| FR-TMS-03 | Registar cargas, mercadorias e a sua documentação. | Essencial |
| FR-TMS-04 | Registar origem, destino e locais de operação. Cardinalidade em DEC-088. | Essencial |
| FR-TMS-05 | Planear e programar transportes. | Essencial |
| FR-TMS-06 | Planear viagens e rotas por registo. Optimização automática é FR-FUT-10. | Essencial |
| FR-TMS-07 | Alocar viaturas, reboques e motoristas. | Essencial |
| FR-TMS-08 | Gerir capacidade. Unidade em DEC-012. | Essencial |
| FR-TMS-09 | Executar transporte com frota própria e subcontratada. | Essencial |
| FR-TMS-10 | Registar operações de carga e descarga. | Essencial |
| FR-TMS-11 | Registar execução e acompanhamento operacional da viagem. Posição GPS é FR-FUT-01. | Essencial |
| FR-TMS-12 | Manter estados operacionais do frete. Lista fechada em DEC-002. | Essencial |
| FR-TMS-13 | Registar atrasos, ocorrências e incidentes do frete. | Essencial |
| FR-TMS-14 | Registar comprovativos de entrega. Assinatura electrónica é FR-FUT-09. | Essencial |
| FR-TMS-15 | Encerrar a operação só quando os requisitos de entrega aplicáveis estão cumpridos. Lista em DEC-006. | Essencial |
| FR-TMS-16 | Apurar custos e receitas por frete. Composição do custo em DEC-041. | Essencial |
| FR-TMS-17 | Facturar o serviço e analisar a rentabilidade do frete no mesmo fluxo financeiro da empresa. | Essencial |

## WMS

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-WMS-01 | Cadastrar armazéns, áreas, zonas e posições. | Essencial |
| FR-WMS-02 | Cadastrar produtos, materiais e artigos, com código interno e SKU. Modelo em DEC-091. | Essencial |
| FR-WMS-03 | Recepcionar mercadorias com conferência e inspecção. | Essencial |
| FR-WMS-04 | Registar entradas e saídas. | Essencial |
| FR-WMS-05 | Arrumar e localizar stock. | Essencial |
| FR-WMS-06 | Transferir stock internamente. | Essencial |
| FR-WMS-07 | Preparar pedidos por picking. | Essencial |
| FR-WMS-08 | Expedir. | Essencial |
| FR-WMS-09 | Participar em cargas e descargas quando a mercadoria está sob gestão de armazém. Relação com a carga do TMS em DEC-013. | Essencial |
| FR-WMS-10 | Reservar stock. | Essencial |
| FR-WMS-11 | Ajustar inventário com rasto. | Essencial |
| FR-WMS-12 | Executar contagens físicas e cíclicas. Política em DEC-057. | Essencial |
| FR-WMS-13 | Gerir lotes e rastreabilidade quando aplicável. Critério em DEC-024. | Essencial |
| FR-WMS-14 | Controlar stock mínimo e máximo e apoiar a reposição. Automatismo em DEC-056. | Essencial |
| FR-WMS-15 | Valorizar inventário. Método em DEC-022. | Essencial |
| FR-WMS-16 | Guardar histórico de movimentos. | Essencial |
| FR-WMS-17 | Gerir peças sobressalentes, consumíveis e materiais de manutenção como stock da empresa. | Essencial |

## CMMS

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-CMMS-01 | Cadastrar activos. A viatura da frota é o activo quando o objecto mantido é uma viatura. Equipamento não viatura em DEC-090. | Essencial |
| FR-CMMS-02 | Manter ficha técnica. | Essencial |
| FR-CMMS-03 | Registar componentes e sistemas. Profundidade em DEC-063. | Essencial |
| FR-CMMS-04 | Definir planos de manutenção preventiva. Gatilhos em DEC-064. | Essencial |
| FR-CMMS-05 | Registar manutenção correctiva. | Essencial |
| FR-CMMS-06 | Registar inspecções técnicas. | Essencial |
| FR-CMMS-07 | Registar pedidos de manutenção. | Essencial |
| FR-CMMS-08 | Gerir ordens de trabalho com histórico de execução e custos. | Essencial |
| FR-CMMS-09 | Registar avarias, diagnósticos e reparações. | Essencial |
| FR-CMMS-10 | Registar mão-de-obra. Tratamento do custo interno em DEC-066. | Essencial |
| FR-CMMS-11 | Consumir peças e materiais a partir do stock, não de um armazém privado da manutenção. | Essencial |
| FR-CMMS-12 | Registar serviços externos e oficinas como fornecimento, integrado em compras. | Essencial |
| FR-CMMS-13 | Manter histórico de manutenção do activo. | Essencial |
| FR-CMMS-14 | Apurar custos por activo. | Essencial |
| FR-CMMS-15 | Registar indisponibilidade e tempo de imobilização, com efeito na disponibilidade da viatura. Momento exacto em DEC-065. | Essencial |
| FR-CMMS-16 | Produzir indicadores de manutenção a partir destes registos. | Essencial |

## Frota

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-FLT-01 | Identificar e classificar viaturas: camiões, camiões-cisterna, tractores, reboques, semi-reboques e outros veículos e equipamentos. | Essencial |
| FR-FLT-02 | Registar propriedade, aluguer, leasing e subcontratação. Efeito contabilístico em DEC-073. | Essencial |
| FR-FLT-03 | Gerir documentação, seguros e inspecções da viatura. Listas legais em DEC-008. | Essencial |
| FR-FLT-04 | Mostrar disponibilidade e estados operacionais. Lista em DEC-003. | Essencial |
| FR-FLT-05 | Registar atribuições feitas pela operação. | Essencial |
| FR-FLT-06 | Registar quilometragem e horas de funcionamento. | Essencial |
| FR-FLT-07 | Manter histórico de utilização. | Essencial |
| FR-FLT-08 | Reunir custos operacionais da viatura a partir de combustível, manutenção, operação e demais custos ligados. Composição em DEC-041. | Essencial |
| FR-FLT-09 | Registar incidentes da viatura. | Essencial |
| FR-FLT-10 | Reflectir consumo de combustível da área de combustível. | Essencial |
| FR-FLT-11 | Analisar rentabilidade da viatura. | Essencial |
| FR-FLT-12 | Acompanhar o ciclo de vida do activo. Estados em DEC-072. | Essencial |

## Combustível

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-FUEL-01 | Registar compras e recepção de combustível a fornecedores. | Essencial |
| FR-FUEL-02 | Gerir depósitos e armazenamento. Relação com o WMS em DEC-014. | Essencial |
| FR-FUEL-03 | Registar movimentos de stock de combustível. | Essencial |
| FR-FUEL-04 | Registar abastecimentos ligados à viatura. | Essencial |
| FR-FUEL-05 | Apurar consumo por viatura. | Essencial |
| FR-FUEL-06 | Apurar consumo por motorista quando aplicável (DEC-025). | Essencial |
| FR-FUEL-07 | Associar quilometragem ao abastecimento ou ao consumo. Origem automática é futura. | Essencial |
| FR-FUEL-08 | Calcular consumo médio e custo por quilómetro quando há quilometragem e custo. | Essencial |
| FR-FUEL-09 | Reconciliar combustível. Método em DEC-069. | Essencial |
| FR-FUEL-10 | Detectar consumos anormais. Limiar em DEC-068. | Essencial |
| FR-FUEL-11 | Registar despesas de combustível e emitir relatórios. | Essencial |
| FR-FUEL-12 | Enviar o custo do combustível à viatura e à contabilidade. | Essencial |

## Recursos humanos

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-HR-01 | Cadastrar funcionários com dados pessoais e profissionais. | Essencial |
| FR-HR-02 | Associar departamentos e funções. | Essencial |
| FR-HR-03 | Registar contratos. | Essencial |
| FR-HR-04 | Gerir documentação do trabalhador. | Essencial |
| FR-HR-05 | Registar qualificações e formação. | Essencial |
| FR-HR-06 | Registar horários e turnos. | Essencial |
| FR-HR-07 | Registar assiduidade. | Essencial |
| FR-HR-08 | Registar férias e ausências. | Essencial |
| FR-HR-09 | Registar horas extraordinárias. Geração automática em DEC-061. | Essencial |
| FR-HR-10 | Registar avaliação de desempenho. Critérios em DEC-031. | Essencial |
| FR-HR-11 | Processar salários, subsídios e descontos. Regras legais em DEC-032. O sistema não embute uma tabela legal. | Essencial |
| FR-HR-12 | Apurar custos com pessoal. | Essencial |
| FR-HR-13 | Gerir motoristas internos e prestadores externos numa área consolidada, com disponibilidade para o TMS. | Essencial |

## Finanças

A contabilidade está na secção seguinte. Aqui ficam receber, pagar, tesouraria e controlo.

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-FIN-01 | Emitir facturas de cliente a partir de serviços e fretes, sem um cadastro de clientes próprio. | Essencial |
| FR-FIN-02 | Emitir notas de crédito. Efeito no frete em DEC-045. | Essencial |
| FR-FIN-03 | Registar recebimentos e saldos de clientes. | Essencial |
| FR-FIN-04 | Exercer controlo de crédito. A consequência operacional está em DEC-020. | Essencial |
| FR-FIN-05 | Apresentar antiguidade de saldos de clientes. Escalões em DEC-095. | Essencial |
| FR-FIN-06 | Registar facturas de fornecedores, obrigações, pagamentos e saldos. A factura nasce do processo de compras quando a compra existe. | Essencial |
| FR-FIN-07 | Apresentar antiguidade de saldos de fornecedores. | Essencial |
| FR-FIN-08 | Registar caixa, bancos e movimentos financeiros. | Essencial |
| FR-FIN-09 | Reconciliar bancos com os movimentos registados. Extracto automático é FR-FUT-07. | Essencial |
| FR-FIN-10 | Apresentar fluxos de caixa. | Essencial |
| FR-FIN-11 | Classificar receitas, despesas e custos directos e indirectos. | Essencial |
| FR-FIN-12 | Gerir orçamentos e execução orçamental. Política de excesso em DEC-033. | Essencial |
| FR-FIN-13 | Analisar rentabilidade por cliente, frete e viatura, e análise financeira por departamento. | Essencial |
| FR-FIN-14 | Impedir a alteração directa de uma factura confirmada. O procedimento alternativo está em DEC-021. | Essencial |

## Contabilidade

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-ACC-01 | Manter um plano de contas configurável. O conteúdo legal não vem pré-carregado (DEC-009). | Essencial |
| FR-ACC-02 | Manter diários. | Essencial |
| FR-ACC-03 | Registar lançamentos equilibrados. Lançamento desequilibrado é recusado. | Essencial |
| FR-ACC-04 | Produzir livro razão e balancetes. | Essencial |
| FR-ACC-05 | Gerir períodos contabilísticos. | Essencial |
| FR-ACC-06 | Produzir demonstrações financeiras. O modelo legal está em DEC-079. | Essencial |
| FR-ACC-07 | Apoiar apuramento de resultados e encerramento de períodos. Grau de automatismo em DEC-098. | Essencial |
| FR-ACC-08 | Receber efeitos financeiros da operação com referência à origem e com rasto auditável. | Essencial |
| FR-ACC-09 | Configurar impostos e taxas sem fixar códigos no produto. | Essencial |
| FR-ACC-10 | Contabilizar na moeda de referência inicial, o Kwanza, e prever várias moedas. Regras de câmbio em DEC-010. | Essencial |

## Compras

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-PRC-01 | Cadastrar fornecedores. Sobreposição com cliente em DEC-017. | Essencial |
| FR-PRC-02 | Registar requisições de compra. | Essencial |
| FR-PRC-03 | Aprovar requisições ou ordens segundo alçadas. Alçadas em DEC-019. | Essencial |
| FR-PRC-04 | Pedir cotações a fornecedores e compará-las. | Essencial |
| FR-PRC-05 | Emitir ordens de compra. | Essencial |
| FR-PRC-06 | Recepcionar mercadorias no WMS. | Essencial |
| FR-PRC-07 | Contratar serviços, incluindo serviços de manutenção externos. | Essencial |
| FR-PRC-08 | Ligar a factura do fornecedor à compra e a contas a pagar. | Essencial |
| FR-PRC-09 | Avaliar fornecedores. Critérios em DEC-031. | Essencial |

## Gestão documental

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-DOC-01 | Guardar documentos da empresa, de clientes, de fornecedores, contratos, viaturas, motoristas, fretes, manutenção e finanças num único mecanismo. | Essencial |
| FR-DOC-02 | Anexar comprovativos às operações que os exigem. | Essencial |
| FR-DOC-03 | Conservar a ligação entre o documento e a entidade de negócio. | Essencial |

## Indicadores e interface

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-ANL-01 | Disponibilizar dashboard geral de gestão e dashboards por departamento. Composição em DEC-078. | Essencial |
| FR-ANL-02 | Disponibilizar KPI e relatórios das áreas nomeadas na secção 8, com definição, fórmula, origem, periodicidade e interpretação. Onde a fórmula depende de uma decisão em aberto, o indicador fica condicionado. | Essencial |
| FR-UI-01 | Cumprir os requisitos de interface de [13-user-interface-requirements.md](13-user-interface-requirements.md). | Essencial |

## Futuro — fora da primeira versão

| ID | Requisito | Versão |
| --- | --- | --- |
| FR-FUT-01 | Integrar GPS e telemática. | Futuro |
| FR-FUT-02 | Integrar sistemas de localização de viaturas. | Futuro |
| FR-FUT-03 | Integrar dispositivos de monitorização de combustível. | Futuro |
| FR-FUT-04 | Disponibilizar aplicação móvel para motoristas. | Futuro |
| FR-FUT-05 | Disponibilizar portal de clientes. | Futuro |
| FR-FUT-06 | Disponibilizar portal de fornecedores. | Futuro |
| FR-FUT-07 | Integrar serviços bancários. | Futuro |
| FR-FUT-08 | Integrar sistemas fiscais e contabilísticos externos. | Futuro |
| FR-FUT-09 | Integrar assinaturas electrónicas. | Futuro |
| FR-FUT-10 | Integrar serviços de mapas e optimização de rotas. | Futuro |
| FR-FUT-11 | Usar inteligência artificial para análise e previsão. | Futuro |

Nenhum FR-FUT é critério de aceitação da primeira versão.
