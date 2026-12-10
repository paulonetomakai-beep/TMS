# 01 — Visão do produto

Especificação produzida a partir de `sares_erp_all_documentation.md`. Esse ficheiro mantém-se como documento-fonte e não é uma especificação já concluída. O que não está decidido está em [17-open-decisions.md](17-open-decisions.md).

Nenhuma tecnologia está escolhida.

## O que é o SARES-ERP

O SARES-ERP é um único sistema empresarial integrado para empresas que gerem transporte rodoviário de mercadorias e logística: frotas de camiões, cargas, motoristas, armazéns, manutenção, clientes, fornecedores, trabalhadores e recursos financeiros.

Não é um conjunto de programas independentes reunidos numa interface. TMS, WMS, CRM, CMMS, frota, combustível, recursos humanos, compras, finanças, contabilidade e gestão documental são áreas do mesmo sistema. Partilham dados, processos, regras e rastreabilidade.

O controlo pedido à administração cobre o percurso desde a entrada de um pedido de transporte até à execução, facturação, recebimento, contabilização e análise de rentabilidade.

## Para quem

A solução deve servir pequenas e médias transportadoras e estar preparada para empresas maiores, com várias filiais, armazéns, departamentos, frotas e unidades operacionais.

O contexto inicial de utilização é Angola. A plataforma não fica limitada ao mercado angolano. A moeda de referência inicial é o Kwanza, com possibilidade de várias moedas. Datas, fusos horários, impostos, taxas e documentos legais são configuráveis. Os conteúdos legais concretos não fazem parte desta especificação e exigem validação local (DEC-009, DEC-010, DEC-011, DEC-032, DEC-037).

## Resultado de negócio

A empresa passa a operar sobre:

- os mesmos cadastros de cliente, fornecedor, trabalhador, motorista, viatura, artigo e documento;
- processos que atravessam áreas, em especial os seis fluxos da secção 3 do documento-fonte;
- efeitos financeiros controlados, auditáveis e consistentes com a operação;
- histórico que permite explicar o que aconteceu a um frete, uma viatura, um stock ou um valor.

Um módulo com formulários e operações de registo isoladas não realiza este resultado.

## Âmbito essencial

| Área | Papel no sistema único |
| --- | --- |
| CRM | Relação comercial, cotações, propostas, contratos, tarifários, reclamações e histórico de serviço |
| TMS | Ciclo do frete, da solicitação ao encerramento operacional e à receita |
| Frota | Viaturas, disponibilidade, documentos, utilização, custos e ciclo de vida |
| RH | Trabalhadores, incluindo motoristas internos, e a disponibilidade que a operação consome |
| WMS | Armazéns, stock, movimentos e materiais de manutenção |
| CMMS | Manutenção de viaturas, equipamentos e activos, com efeito na disponibilidade |
| Combustível | Compras, depósitos, abastecimentos e consumo ligado à viatura |
| Compras | Do pedido interno à recepção e à factura do fornecedor |
| Finanças | Facturação, recebimentos, pagamentos, tesouraria, custos e rentabilidade |
| Contabilidade | Plano de contas, lançamentos, períodos e demonstrações, alimentados pela operação |
| Gestão documental | Documentos e comprovativos ligados às entidades, não um arquivo paralelo |

## Fora da primeira versão

A secção 10 do documento-fonte classifica como possibilidades futuras, e não como funcionalidades obrigatórias da primeira versão:

- GPS, telemática e localização de viaturas;
- dispositivos de monitorização de combustível;
- aplicação móvel para motoristas;
- portais de clientes e de fornecedores;
- ligação a serviços bancários;
- ligação a sistemas fiscais e contabilísticos externos;
- assinaturas electrónicas;
- serviços de mapas e optimização de rotas;
- inteligência artificial para análise e previsão.

O acompanhamento de viagens e o planeamento de rotas são essenciais. O rastreio automático e a optimização automática são futuros. Esta leitura está por confirmar em DEC-048 e DEC-055.

## O que esta visão não decide

- Linguagem, framework, base de dados, fornecedor ou estilo de arquitectura.
- Prioridade de construção entre módulos. Há uma proposta por dependências em [15-implementation-roadmap.md](15-implementation-roadmap.md), pendente de aprovação (DEC-001).
- Regras legais angolanas.
- Listas fechadas que o documento-fonte pede mas não enumera: estados, documentos obrigatórios, métodos de custo, alçadas e fórmulas de rateio.

## Critério de sucesso da especificação

Uma equipa de desenvolvimento consegue ver o SARES-ERP como um produto, saber o que está confirmado, o que é exemplo, o que é futuro e o que falta decidir, sem tratar módulos como aplicações separadas.
