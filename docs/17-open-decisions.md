# 17 — Decisões em aberto

Registo do que o documento-fonte não fixa. Nada nesta lista é requisito confirmado. Não foram inventadas respostas para fechar estas linhas.

Quando uma decisão for aprovada, o documento afectado deve ser actualizado e a linha marcada como decidida, com data e consequência. Até lá, a especificação não deve implementar um dos lados como se fosse regra.

## Leitura já assumida, à espera de confirmação

| ID | Leitura usada na especificação | Alternativa não adoptada |
| --- | --- | --- |
| DEC-048 | «Acompanhamento de viagens» na primeira versão é registo de estados, atrasos e ocorrências. GPS e telemática ficam fora, como diz a secção 10. | Acompanhamento obrigatório já com posição automática. |
| DEC-055 | «Planeamento de viagens e rotas» na primeira versão é definir e registar a rota. Optimização e serviços de mapas ficam fora, como diz a secção 10. | Optimização de rotas obrigatória na primeira versão. |
| DEC-080 | Utilizadores da primeira versão são pessoas da empresa. Portais de clientes e fornecedores são futuros. | Clientes e fornecedores entram no sistema na primeira versão. |
| DEC-084 | O modelo confirma empresa e filiais. Não confirma várias empresas legais na mesma instalação. | Multi-empresa desde o início. |

Se alguma leitura for rejeitada, os requisitos FR-TMS-06, FR-TMS-11, FR-FUT-* e o modelo de empresa mudam.

## Produto e prioridade

| ID | Confirmado | Em aberto |
| --- | --- | --- |
| DEC-001 | A implementação deve ser progressiva e integrada. | A ordem de construção. A proposta em [15-implementation-roadmap.md](15-implementation-roadmap.md) não está aprovada. |
| DEC-051 | CRUD não basta para concluir um módulo. | Critérios de conclusão adicionais aos de aceitação já escritos. |

## Operação de transporte

| ID | Confirmado | Em aberto |
| --- | --- | --- |
| DEC-002 | O frete tem estados operacionais e um ciclo até ao encerramento. | Lista fechada de estados, incluindo cancelamento, recusa e reabertura. |
| DEC-006 | O frete não encerra sem os requisitos de entrega aplicáveis. | Quais são esses requisitos, além da existência do conceito de comprovativo. |
| DEC-005 | Há documentos de frete e comprovativos de entrega. | Que documentos são obrigatórios. Depende de política e de legislação local. Não foram nomeados guias, CMR ou equivalentes. |
| DEC-012 | Há gestão de capacidade. | Unidade: peso, volume, outra, ou combinação. |
| DEC-013 | O TMS gere cargas e o WMS gere stock da empresa. Carga e descarga aparecem nas duas áreas. | Quando a carga do frete é stock da empresa, mercadoria do cliente apenas em trânsito, ou ambas. |
| DEC-044 | Há facturação ligada ao frete. | Uma factura por frete, factura agrupada, ou as duas, e quem escolhe. |
| DEC-045 | Há notas de crédito. | Motivos e efeito sobre o frete e a receita já reconhecida. |
| DEC-054 | Há serviços e tarifários. | Estrutura do preço: por frete, por unidade, por contrato, outro. |
| DEC-088 | Há origem, destino e locais de operação, mais viagens e rotas. | Se um frete é sempre uma origem e um destino, ou se as pernas são obrigatórias no modelo. A especificação admite locais de operação e viagens porque o texto os pede; não fixa a cardinalidade. |
| DEC-041 | Há custos e receitas por frete e rentabilidade da viatura. | Que custos entram: combustível, manutenção, pessoal, subcontratação. Portagens e custos semelhantes não são mencionados e não foram acrescentados. |
| DEC-023 | Há custos directos e indirectos e rentabilidade por cliente, frete e viatura. | Método de rateio dos indirectos. |

## Frota, motoristas e manutenção

| ID | Confirmado | Em aberto |
| --- | --- | --- |
| DEC-003 | A viatura tem disponibilidade e estados operacionais. | Lista fechada de estados. |
| DEC-015 | Existe transporte com frota própria e subcontratada, e modalidades de propriedade, aluguer, leasing e subcontratação. | Se a viatura subcontratada é sempre um registo de frota ou pode ser só um serviço de fornecedor. |
| DEC-016 | Motoristas internos e prestadores externos convivem numa área consolidada, e o motorista interno é trabalhador. | Ficha única do prestador externo: extensão de trabalhador, fornecedor, ou ligação entre os dois. |
| DEC-007 | Documentação expirada do motorista sujeita-o às restrições operacionais configuradas. | Que documentos contam como obrigatórios e que restrição cada um dispara. Exige validação legal e política interna. |
| DEC-008 | Viaturas têm documentação, seguros e inspecções. | Lista obrigatória e efeitos de cada validade. Exige validação legal. |
| DEC-065 | Viatura em manutenção não é disponível. Manutenção gera indisponibilidade. | Em que momento a indisponibilidade começa e termina. |
| DEC-064 | Há planos de manutenção preventiva, quilometragem, horas e inspecções. | Gatilho do plano: tempo, quilómetros, horas, inspecção, ou combinação. |
| DEC-072 | Há ciclo de vida do activo. | Estados desse ciclo. |
| DEC-073 | Há propriedade, aluguer, leasing e subcontratação. | Efeito contabilístico de cada modalidade. Depende de prática contabilística local. Não foi escolhido um normativo. |
| DEC-089 | Camiões, cisternas, tractores, reboques, semi-reboques e outros veículos são tipos a cobrir. | Atributos específicos, por exemplo compartimentos de cisterna. Não foram criados. |
| DEC-090 | O CMMS inclui equipamentos e activos para além das viaturas. | Que equipamentos entram na primeira versão. |
| DEC-063 | Há componentes e sistemas do activo. | Profundidade da estrutura de componentes. |
| DEC-066 | A ordem de manutenção regista mão-de-obra, peças e serviços externos, e custos. | Se a mão-de-obra interna é só custo do activo, só custo salarial, ou os dois sem duplicar valor. |
| DEC-071 | Há seguros da viatura. | Se a apólice é sempre um contrato de fornecedor. |

## Armazém e combustível

| ID | Confirmado | Em aberto |
| --- | --- | --- |
| DEC-004 | A saída não pode ultrapassar o stock disponível, salvo excepção autorizada. | Quem autoriza, limites e motivo obrigatório. |
| DEC-014 | O combustível tem depósitos e movimentos de stock. O WMS tem stock de materiais, incluindo peças e consumíveis. | Um único mecanismo de stock ou dois domínios ligados. A especificação não os funde nem os duplica em silêncio. |
| DEC-022 | Há valorização de inventário. | Método de valorização. |
| DEC-024 | Há lotes e rastreabilidade quando aplicável. | Critério do que é «aplicável». |
| DEC-056 | Há reposição face a stock mínimo e máximo. | Só sugestão, ou também geração de requisição de compra. |
| DEC-057 | Há contagens físicas e cíclicas. | Política de quando contar. |
| DEC-058 | Há reservas de stock. | Que processos reservam, para além do que a manutenção e a preparação de pedidos já implicam. |
| DEC-102 | A conferência pode não aceitar a quantidade chegada. | Circuito de devolução ao fornecedor ou de não conformidade. Não foi especificado e não foi criado. |
| DEC-067 | Há compras, recepção, depósitos e abastecimentos de combustível. | Modos de abastecimento que a primeira versão tem de aceitar para além destes actos. Não foram assumidos cartões de combustível. |
| DEC-068 | Há detecção de consumos anormais. | Limiar e se é configurável por viatura ou por tipo. |
| DEC-069 | Há reconciliação de combustível. | Método de reconciliação. |
| DEC-025 | Consumo por motorista quando aplicável. | Quando é aplicável. |
| DEC-070 | O abastecimento associa quilometragem. | A quilometragem da primeira versão é registada. Telemática é futura. |
| DEC-091 | O texto fala em produtos, materiais e artigos, com código interno e SKU. | Se são uma entidade ou várias. Proposta de modelo, não aprovada: uma entidade Artigo com classificação, para não duplicar stock. |

## Compras, preços e comercial

| ID | Confirmado | Em aberto |
| --- | --- | --- |
| DEC-017 | Existem clientes e fornecedores. | Se a mesma organização pode ser os dois sem cadastros desligados. Proposta de modelo: uma parte com papéis. Não aprovada. |
| DEC-019 | As compras têm aprovações. | Níveis, valores e quem aprova. |
| DEC-053 | Os clientes têm classificação. | Taxonomia. |
| DEC-074 | Há contratos e acordos. | Renovação, denúncia e o que acontece aos fretes em curso. |
| DEC-076 | Há prospecção e oportunidades. | Estados do funil comercial. |
| DEC-030 | Há satisfação do cliente. | Forma de registo. Não foi assumido um inquérito. |
| DEC-031 | Há avaliação de desempenho de trabalhadores e avaliação de fornecedores. | Critérios e escalas. |
| DEC-075 | Há reclamações e ocorrências comerciais, e ocorrências de frete. | Se toda a ocorrência operacional abre reclamação. A especificação não o impõe. Permite ligar uma reclamação a um serviço já realizado porque o CRM tem histórico de serviços. |

## Pessoas

| ID | Confirmado | Em aberto |
| --- | --- | --- |
| DEC-032 | Há contratos, horários, assiduidade, férias, ausências, horas extraordinárias, subsídios, descontos e processamento salarial. | Regras laborais e fiscais do salário. Não foram especificadas. |
| DEC-060 | A atribuição operacional depende da disponibilidade do motorista vinda do RH. | Que ausências bloqueiam a atribuição. Tempos de condução e descanso não foram inventados. |
| DEC-061 | Há horas extraordinárias. | Se a operação de transporte as gera automaticamente. |
| DEC-094 | Férias e ausências existem e a disponibilidade é consumida pelo TMS. | Que tipos de ausência tornam o motorista indisponível. |
| DEC-093 | Há qualificações e formação. | Que qualificações habilitam a condução. Depende de DEC-007. |

## Dinheiro e contabilidade

| ID | Confirmado | Em aberto |
| --- | --- | --- |
| DEC-009 | Há configuração de impostos e taxas, plano de contas e demonstrações. O contexto inicial é Angola. | Qualquer regra fiscal ou contabilística concreta. Validar com legislação e profissionais locais. |
| DEC-010 | Kwanza é a moeda de referência inicial. Várias moedas são possíveis. | Moeda de contabilização, origem da taxa de câmbio e tratamento das diferenças. |
| DEC-011 | Datas e fusos são configuráveis. | Fuso de referência e se a filial pode ter fuso próprio. |
| DEC-020 | Há controlo de crédito e saldos de clientes. | Avisar, bloquear operação, ou só registar. |
| DEC-021 | Factura confirmada não se altera sem procedimento contabilístico adequado. | Passos desse procedimento. |
| DEC-034 | Há centros de custo e análise por departamento. | Estrutura de centros de custo. |
| DEC-033 | Há orçamentos e execução orçamental. | Periodicidade, versões e o que acontece quando se excede. |
| DEC-035 | Há períodos contabilísticos, apuramento de resultados e encerramento. | O que fica bloqueado depois do fecho e se o apuramento é assistido ou manual. |
| DEC-095 | Há antiguidade de saldos. | Escalões. Devem ser configuráveis; os escalões não foram fixados. |
| DEC-097 | Há diários. | Que diários existem na entrada em produção. O sistema tem de suportar vários; a lista não foi imposta. |
| DEC-098 | Há apuramento e encerramento. | Grau de automatismo. |
| DEC-046 | Há reconciliação bancária. Ligação a serviços bancários é futura. | A primeira versão reconcilia movimentos registados no sistema. Não inclui extracto automático. Confirmar se isso basta. |
| DEC-079 | Há demonstrações financeiras. | Modelos legais. Não foram desenhados. |
| DEC-087 | Há filiais. | Consolidação contabilística entre filiais e transferências internas de valor. |
| DEC-049 | Há filiais, armazéns e frotas. | Regras de transferência de stock, viatura e responsabilidade entre filiais. |

## Segurança, números e auditoria

| ID | Confirmado | Em aberto |
| --- | --- | --- |
| DEC-018 | Há perfis, permissões por módulo e acção, aprovações e separação de responsabilidades. | A matriz proposta em [10-users-and-permissions.md](10-users-and-permissions.md) não está aprovada. |
| DEC-081 | Há aprovações, e as compras têm aprovações. Excepções de stock exigem autorização. | Em que outros actos há aprovação. |
| DEC-037 | Há protecção de dados e controlo de acesso a informação sensível. | Categorias legais de dados. Não foi citada uma lei concreta. |
| DEC-050 | Há histórico de alterações, auditoria e histórico de operações. Stock, finanças e ordens de manutenção têm rastreio explícito. | Lista fechada de entidades e campos auditados para o resto. |
| DEC-082 | Há unicidade e integridade referencial. | Que códigos são únicos na empresa ou na filial. |
| DEC-083 | Há documentos de negócio com identidade. | Regras de numeração. |
| DEC-100 | Há documentos legais e histórico. | Prazos de retenção. Dependem de validação legal. |

## Interface, indicadores e qualidades

| ID | Confirmado | Em aberto |
| --- | --- | --- |
| DEC-026 | A secção 9 nomeia as qualidades não funcionais. | Metas: tempos, disponibilidade, RPO, RTO, volume, retenção de auditoria. |
| DEC-027 | Há backups e recuperação de desastres. | Frequência, âmbito e ensaio. |
| DEC-028 | Há acessibilidade. | Norma ou nível. Nenhum foi assumido. |
| DEC-029 | Há interoperabilidade. | Contratos de integração da primeira versão, para além de deixar as integrações futuras fora. |
| DEC-036 | Há controlo de concorrência e consistência transaccional. | Regra de negócio quando duas pessoas alteram o mesmo frete, stock ou saldo. O mecanismo técnico não se escolhe nesta fase. |
| DEC-038 | Há notificações. | Que eventos notificam quem. |
| DEC-039 | Há responsividade. | Que tarefas têm de funcionar em que ecrã. A aplicação móvel do motorista continua futura. |
| DEC-040 | Há KPI por área, com definição, fórmula, origem, periodicidade e interpretação. | Periodicidade de gestão não foi fixada pelo negócio. Fórmulas que dependem de rateio ficam condicionadas a DEC-023. |
| DEC-078 | Há dashboard geral e dashboards por departamento. | Composição exacta de cada ecrã. A lista em [12-dashboards-and-kpis.md](12-dashboards-and-kpis.md) é proposta alinhada ao âmbito, não um ecrã aprovado. |
| DEC-052 | O idioma da interface é português de Portugal. | Outros idiomas. Não foram pedidos. |

## Classificação das regras exemplo

| ID | Em aberto |
| --- | --- |
| DEC-101 | As regras exemplo da secção 5 foram classificadas como obrigatórias ou configuráveis em [07-business-rules.md](07-business-rules.md), pela forma como estão redigidas. Essa classificação aguarda confirmação. Não foram acrescentadas regras de negócio novas como se constassem do documento-fonte. |

## Explicitamente não especificado

Não são requisitos enquanto não forem pedidos e aprovados: portagens e custos de viagem não referidos; cartões de combustível; inquéritos de satisfação; tempos legais de condução; códigos de imposto; planos de contas sectoriais; EDI; faturação electrónica; compartimentos de cisterna; otimização de rotas; GPS; portais; aplicação móvel; ligação bancária automática.
