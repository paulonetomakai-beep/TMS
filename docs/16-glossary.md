# 16 — Glossário

Termos usados na especificação com o sentido do documento-fonte. Onde o texto não define a palavra, o glossário diz isso e aponta a decisão em aberto.

| Termo | Sentido nesta especificação |
| --- | --- |
| SARES-ERP | ERP único para transporte rodoviário de mercadorias e logística. Não é uma suite de aplicações separadas. |
| Área / módulo | Parte funcional do mesmo sistema. «Módulo» não autoriza base de dados, cadastro ou processo próprios quando a entidade é partilhada. |
| Essencial | Funcionalidade da primeira versão, pedida nas secções 1 a 9 e 11. |
| Futuro | Possibilidade da secção 10. Não é critério da primeira versão. |
| Empresa | Organização que o sistema gere. Confirmada juntamente com filiais. Várias empresas legais na mesma instalação não estão confirmadas (DEC-084). |
| Filial | Unidade da empresa. Regras de transferência e consolidação por decidir (DEC-049, DEC-087). |
| Departamento | Unidade organizacional. Usada também na análise financeira. |
| Centro de custo | Dimensão de controlo financeiro. Estrutura por decidir (DEC-034). |
| Cliente | Quem contrata serviços de transporte ou logística. Cadastro único, usado pelo CRM, TMS e contas a receber. |
| Fornecedor | Quem fornece bens ou serviços, incluindo oficinas externas. Cadastro único, usado por compras, contas a pagar, manutenção e combustível. |
| Parte | Proposta de modelo, não aprovada, para uma organização que possa ser cliente e fornecedor (DEC-017). |
| Contacto | Pessoa de contacto de cliente ou fornecedor. |
| Trabalhador / funcionário | Pessoa ao serviço da empresa, gerida no RH. |
| Motorista | Pessoa que pode ser atribuída a uma viagem. Interno: trabalhador. Externo: prestador, na mesma área consolidada (DEC-016). |
| Disponibilidade | Condição que permite nova atribuição operacional. Viatura em manutenção ou indisponível não está disponível. Motorista sujeito às restrições configuradas e à disponibilidade vinda do RH. |
| Viatura | Camião, camião-cisterna, tractor, reboque, semi-reboque ou outro veículo da frota. É o mesmo activo visto pela operação, combustível e manutenção. |
| Reboque / semi-reboque | Viatura que pode ser alocada em conjunto com um tractor. Não é um cadastro à parte do de viaturas. |
| Activo | Objecto mantido pelo CMMS. Quando é viatura, não se duplica a ficha da frota. Outros equipamentos: DEC-090. |
| Subcontratação | Transporte executado fora da frota própria, e também modalidade de uso de viatura. A forma de registo está em DEC-015. |
| Frete | Operação de transporte gerida pelo TMS, da solicitação ao encerramento operacional e financeiro. |
| Solicitação / pedido de transporte | Entrada que pode originar um frete. |
| Carga / mercadoria | O que é transportado no frete. Não é automaticamente stock do WMS (DEC-013). |
| Local de operação | Sítio de carga, descarga ou outra operação do frete, para além da origem e do destino. |
| Viagem | Execução planeada ou em curso ligada ao frete, com rota registada. |
| Rota | Percurso planeado e registado. Não implica motor de optimização na primeira versão. |
| Comprovativo de entrega | Evidência de entrega exigida pelo processo. Forma legal exacta por decidir (DEC-005, DEC-006). |
| Ocorrência / incidente | Facto registado no frete ou na viatura. Não é automaticamente uma reclamação de cliente. |
| Reclamação | Registo comercial de insatisfação ou ocorrência com o cliente. |
| Tarifário | Preço dos serviços. Estrutura por decidir (DEC-054). |
| Contrato | Acordo com cliente, ou contexto de documentação. Efeitos de fim de contrato por decidir (DEC-074). |
| Armazém | Local de stock da empresa, com áreas, zonas e posições. |
| Artigo | Produto, material ou peça em stock. Uma ou várias entidades: DEC-091. |
| SKU / código interno | Identificadores do artigo pedidos pelo documento-fonte. Regra de unicidade em DEC-082. |
| Movimento de stock | Entrada, saída, transferência ou ajuste, sempre rastreável. |
| Reserva | Quantidade retida para um fim. Não é saída. |
| Lote | Rasto de um conjunto do artigo, quando aplicável (DEC-024). |
| Valorização | Atribuição de valor ao inventário. Método por decidir (DEC-022). |
| Ordem de trabalho | Execução de manutenção, com histórico e custos. |
| Plano preventivo | Manutenção programada. Gatilho por decidir (DEC-064). |
| Imobilização | Período em que o activo não está disponível por manutenção ou condição equivalente. |
| Depósito de combustível | Armazenamento de combustível. Se é stock WMS: DEC-014. |
| Abastecimento | Entrega de combustível a uma viatura, com custo e, quando existe, quilometragem. |
| Consumo anormal | Desvio a detectar. Limiar por decidir (DEC-068). |
| Factura confirmada | Factura que já não pode ser alterada directamente. Correcção só por procedimento contabilístico (DEC-021). |
| Nota de crédito | Documento de correcção de receita ou de saldo de cliente. Efeito no frete por decidir (DEC-045). |
| Controlo de crédito | Acompanhamento do saldo e do limite do cliente. Consequência sobre a operação por decidir (DEC-020). |
| Antiguidade de saldos | Idade das dívidas de clientes ou a fornecedores. Escalões por configurar (DEC-095). |
| Lançamento | Registo contabilístico equilibrado. |
| Diário | Conjunto de lançamentos. Lista inicial por decidir (DEC-097). |
| Período contabilístico | Intervalo que pode ser encerrado. Efeitos do fecho por decidir (DEC-035). |
| Tesouraria | Caixa, bancos, movimentos, reconciliação e fluxo de caixa. |
| Orçamento | Previsão contra a qual se mede a execução. Política de excesso por decidir (DEC-033). |
| Requisição de compra | Pedido interno de compra, sujeito a aprovação. |
| Pedido de cotação | No CRM, pedido do cliente. Em compras, consulta a fornecedores. São processos diferentes. |
| Ordem de compra | Compromisso com fornecedor. |
| Recepção | Entrada de bens conferida, que alimenta o WMS quando são bens de stock. |
| Documento | Ficheiro ou registo ligado a uma entidade de negócio, no mecanismo único de gestão documental. |
| Kwanza | Moeda de referência inicial. |
| Regra obrigatória | Restrição que o sistema aplica sempre, salvo se a própria regra prevê excepção autorizada. |
| Regra configurável | Comportamento cujo parâmetro a empresa define. |
| Regra dependente de legislação | Ponto que só pode ser fechado com validação legal ou profissional local. O conteúdo não está nesta especificação. |
| Rastreabilidade | Capacidade de ir do efeito ao facto de origem: movimento, documento, pessoa e operação. |
| CRUD | Criar, consultar, alterar e anular registos. Insuficiente, por si, para dar um módulo como concluído. |
