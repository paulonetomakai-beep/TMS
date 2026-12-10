# 12 — Dashboards e indicadores

Fonte: secção 8 do documento-fonte e FR-ANL-01, FR-ANL-02. Os indicadores usam os dados operacionais e financeiros já definidos. Não têm extracto paralelo (RN-56).

A composição de cada dashboard é proposta (DEC-078). A periodicidade de gestão não foi fixada (DEC-040): onde a tabela diz «período de análise», o período é o que o utilizador escolher ao consultar, não um fecho mensal obrigatório.

Fórmulas que dependem de rateio ou de uma lista de custos ainda aberta dizem-no. Não foram preenchidas com um método inventado.

## Dashboard geral

Proposta para a administração: fretes em execução, fretes encerrados no período sem factura, viaturas indisponíveis, saldo de clientes, saldo a fornecedores, e excepções de stock e de combustível anormal. Cada bloco abre a área que o origina.

## Indicadores

| ID | Área | Definição | Fórmula | Origem | Periodicidade | Leitura |
| --- | --- | --- | --- | --- | --- | --- |
| KPI-01 | Gestão | Fretes operacionais não encerrados | Contagem de fretes cujo encerramento operacional não ocorreu | TMS | Período de análise | Carga de operação ainda aberta |
| KPI-02 | Gestão | Fretes encerrados sem factura | Contagem de fretes encerrados sem factura de cliente associada | TMS, finanças | Período de análise | Receita ainda não facturada. O agrupamento de facturas (DEC-044) pode fazer um frete partilhar factura |
| KPI-03 | Transporte | Entregas com ocorrência | Contagem de fretes do período com pelo menos uma ocorrência, atraso ou incidente | TMS | Período de análise | Qualidade de execução. Não mede culpa |
| KPI-04 | Transporte | Uso de frota própria e subcontratada | Contagem de viagens por modo | TMS | Período de análise | Mistura de execução. Não é custo |
| KPI-05 | Frota | Viaturas indisponíveis | Contagem de viaturas que RN-01 impede de atribuir | Frota, CMMS | Momento da consulta | Capacidade que a operação não pode usar |
| KPI-06 | Frota | Quilometragem do período | Soma das leituras de uso no período | Frota | Período de análise | Utilização. Depende de as leituras existirem |
| KPI-07 | Frota | Rentabilidade da viatura | Receitas dos fretes em que a viatura participou menos custos já ligados a essa viatura | TMS, combustível, CMMS, finanças | Período de análise | Incompleto enquanto DEC-041 não fechar a lista de custos |
| KPI-08 | Manutenção | Ordens concluídas | Contagem de ordens concluídas no período | CMMS | Período de análise | Volume de trabalho fechado |
| KPI-09 | Manutenção | Tempo de imobilização | Soma dos tempos de imobilização registados nas ordens | CMMS | Período de análise | Indisponibilidade registada, não uma estimativa |
| KPI-10 | Manutenção | Custo de manutenção por activo | Soma dos custos registados nas ordens do activo | CMMS, WMS, compras | Período de análise | Não inclui mão-de-obra interna em valor enquanto DEC-066 não o mandar |
| KPI-11 | Combustível | Consumo médio | Quantidade abastecida dividida pela quilometragem associada, quando ambas existem | Combustível, frota | Período de análise | Sem quilometragem, não há resultado |
| KPI-12 | Combustível | Custo por quilómetro | Valor do combustível dividido pela quilometragem, quando ambas existem | Combustível, frota | Período de análise | Idem |
| KPI-13 | Combustível | Abastecimentos anormais | Contagem dos que ultrapassam o limiar configurado | Combustível | Período de análise | Só existe com RN-27 configurado |
| KPI-14 | Armazém | Existências abaixo do mínimo | Contagem de artigos cuja disponível está abaixo do mínimo | WMS | Momento da consulta | Necessidade de reposição, não uma compra já feita |
| KPI-15 | Armazém | Ajustes do período | Contagem e quantidade dos ajustes | WMS | Período de análise | Diferenças aceites. O valor espera por DEC-022 |
| KPI-16 | RH | Motoristas indisponíveis para atribuição | Contagem de motoristas cuja disponibilidade a operação não pode usar | RH | Momento da consulta | Efeito das restrições configuradas |
| KPI-17 | RH | Custo com pessoal | Soma dos processamentos do período | RH | Período de processamento | Não é custo por frete |
| KPI-18 | Compras | Ordens por receber | Contagem de ordens de bens sem recepção completa | Compras, WMS | Momento da consulta | Compromisso ainda sem stock |
| KPI-19 | Compras | Avaliações registadas | Contagem de avaliações de fornecedor | Compras | Período de análise | Não tem escala padrão (DEC-031) |
| KPI-20 | Finanças | Antiguidade de clientes | Saldos em aberto por escalão configurado | Finanças | Momento da consulta | Escalões em DEC-095 |
| KPI-21 | Finanças | Antiguidade de fornecedores | Saldos em aberto por escalão configurado | Finanças | Momento da consulta | Idem |
| KPI-22 | Finanças | Execução orçamental | Real menos orçado, por centro ou departamento | Finanças | Período do orçamento | Sem consequência automática (DEC-033) |
| KPI-23 | Finanças | Rentabilidade do cliente | Receitas do cliente menos custos já ligados a esse cliente | CRM, TMS, finanças | Período de análise | Indirectos fora até DEC-023 |
| KPI-24 | Finanças | Rentabilidade do frete | Receita ligada ao frete menos custos ligados ao frete | TMS, finanças | Por frete | Lista de custos em DEC-041 |
| KPI-25 | Contabilidade | Lançamentos do período | Contagem de lançamentos equilibrados no período | Contabilidade | Período contabilístico | Volume, não resultado |
| KPI-26 | Contabilidade | Resultado do período | Apuramento produzido no encerramento ou consulta dos saldos de resultados | Contabilidade | Período contabilístico | Rubricas legais em DEC-079 |
| KPI-27 | Clientes | Reclamações | Contagem de reclamações | CRM | Período de análise | Não inclui ocorrências de frete não ligadas a reclamação |

## Relatórios nomeados pelo âmbito

Além dos indicadores, a primeira versão tem de conseguir listar, com pesquisa e filtro como pede a interface:

- fretes e o seu estado;
- utilização e documentos da frota;
- ordens de manutenção e custos;
- abastecimentos, depósitos e anomalias;
- existências, movimentos e contagens;
- trabalhadores, motoristas, assiduidade e processamentos, com permissão;
- requisições, ordens e facturas de fornecedor;
- facturas, saldos, tesouraria e execução orçamental;
- razão, balancete e demonstrações configuradas;
- histórico de serviços e reclamações do cliente.

Um relatório que recalcule rentabilidade com outra regra que não a dos KPI-07, KPI-23 e KPI-24 viola RN-56.

## Fora destes indicadores

Não há previsão por inteligência artificial (FR-FUT-11), nem KPI de posição GPS, nem índice de satisfação numérico enquanto DEC-030 não definir o registo.
