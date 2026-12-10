# 02 — Requisitos empresariais

Fonte: `sares_erp_all_documentation.md`, secções 1, 2, 3, 11 e 15. Requisitos abaixo estão confirmados por esse texto. Detalhe funcional em [03-functional-requirements.md](03-functional-requirements.md). Lacunas em [17-open-decisions.md](17-open-decisions.md).

## Problema

A transportadora precisa de controlar, num só sistema, o pedido de transporte, a execução, a facturação, o recebimento, a contabilização e a rentabilidade, juntamente com frota, motoristas, armazém, manutenção, combustível, compras, pessoas e documentos.

## Partes interessadas nomeadas no documento-fonte

Administração; áreas operacionais, administrativas, comerciais e financeiras; clientes; fornecedores; trabalhadores; motoristas internos e prestadores externos; oficinas e serviços externos de manutenção.

Não há personas, organograma nem nomes de cargos aprovados (DEC-018).

## Requisitos

| ID | Requisito | Fonte |
| --- | --- | --- |
| BR-01 | O SARES-ERP é um único ERP. As áreas não são aplicações isoladas. | §1 |
| BR-02 | Os módulos partilham dados, processos, regras e transacções quando o processo é comum. | §1, §3 |
| BR-03 | A administração controla a actividade desde o pedido de transporte até à execução, facturação, recebimento, contabilização e rentabilidade. | §1 |
| BR-04 | O sistema serve PME de transporte e logística e prepara multi-filial, multi-armazém, multi-departamento e frotas maiores. | §1 |
| BR-05 | O TMS cobre o ciclo de vida do frete até ao encerramento operacional e financeiro. | §2.1 |
| BR-06 | O WMS gere armazéns e inventário, incluindo peças, consumíveis e materiais de manutenção. | §2.2 |
| BR-07 | O CRM gere a relação comercial até contratos, reclamações, histórico e rentabilidade por cliente. | §2.3 |
| BR-08 | O CMMS gere manutenção de viaturas, equipamentos e activos, com custos e indisponibilidade. | §2.4 |
| BR-09 | A frota gere viaturas próprias e as modalidades de aluguer, leasing e subcontratação, com disponibilidade e ciclo de vida. | §2.5 |
| BR-10 | O combustível liga compras, stock em depósito, abastecimento, consumo e custo à viatura e à contabilidade. | §2.6, fluxo 6 |
| BR-11 | O RH gere trabalhadores. Motoristas internos e externos são geridos numa área consolidada, ligada à operação. | §2.7, fluxo 5 |
| BR-12 | Finanças e contabilidade cobrem receber, pagar, tesouraria, custos, orçamentos e contabilidade. A contabilidade recebe os efeitos da operação por processos controlados, auditáveis e consistentes. | §2.8 |
| BR-13 | Compras cobre o ciclo até à recepção, à factura do fornecedor e à avaliação, integrado com armazém, manutenção e contabilidade. | §2.9 |
| BR-14 | Há gestão documental centralizada para as entidades do negócio, não arquivos separados por módulo. | §2.10 |
| BR-15 | Os seis fluxos de integração da secção 3 são processos do sistema, não interfaces opcionais entre produtos. | §3 |
| BR-16 | O modelo de dados é conceptual e lógico, independente de tecnologia, com integridade, unicidade, histórico e ciclos de vida. | §4 |
| BR-17 | Existe um catálogo de regras obrigatórias, configuráveis e dependentes de legislação ou política interna. | §5 |
| BR-18 | Há autenticação, permissões por módulo e por acção, aprovações, separação de responsabilidades, protecção de dados, auditoria e histórico. | §6 |
| BR-19 | A interface de utilização está em português de Portugal e segue os requisitos de experiência da secção 7. | §7 |
| BR-20 | Há indicadores e relatórios para as áreas de gestão nomeadas. | §8 |
| BR-21 | Os requisitos não funcionais da secção 9 aplicam-se ao sistema inteiro. Metas numéricas não estão definidas. | §9, DEC-026 |
| BR-22 | Integrações da secção 10 são futuras e não entram na primeira versão. | §10 |
| BR-23 | Contexto inicial Angola; Kwanza como moeda de referência inicial; várias moedas possíveis; não limitar a Angola; não inventar lei. | §11 |
| BR-24 | Nenhuma stack está imposta. A escolha tecnológica fica para avaliação posterior e aprovação. | §12 |
| BR-25 | A implementação é progressiva, respeita a integração e não declara um módulo concluído apenas com CRUD. | §13 |

Nenhum requisito da tabela foi removido do documento-fonte. Bullets de módulo estão decompostos em [03-functional-requirements.md](03-functional-requirements.md).

## Restrições de negócio

- Não duplicar cadastros quando a mesma realidade atravessa módulos (cliente, fornecedor, trabalhador, motorista, viatura, artigo, factura, documento).
- Não tratar mercadoria transportada e stock da empresa como a mesma coisa sem decisão (DEC-013).
- Não tratar acompanhamento operacional como GPS, nem planeamento de rotas como optimização automática (DEC-048, DEC-055).
- Não preencher impostos, salários, documentos legais ou plano de contas com regras angolanas inventadas (DEC-009, DEC-032).

## Critérios de negócio verificáveis

Estão em [14-testing-and-acceptance-criteria.md](14-testing-and-acceptance-criteria.md). O critério transversal é: uma operação do fluxo integrado produz o efeito na área seguinte, ou é recusada com motivo, e fica rastreável.
