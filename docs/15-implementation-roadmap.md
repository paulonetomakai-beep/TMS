# 15 — Roteiro de implementação

Proposta pedida pela secção 13 do documento-fonte. Não está aprovada (DEC-001). Não autoriza começar a programar, escolher tecnologia, criar repositório de aplicação nem desenhar a base de dados física.

A ordem abaixo segue dependências dos processos, não uma preferência de módulo isolado. Se a aprovação escolher outra ordem, as dependências mantêm-se: o que está a jusante não se declara concluído sem o que o alimenta.

## Fundamentos que não podem ficar para o fim

Empresa e filiais, utilizadores e permissões, cliente, fornecedor, trabalhador e motorista, viatura, artigo e armazém, documento ligado à entidade, moeda de referência, plano de contas configurável e o rasto mínimo de stock, finanças e manutenção.

Sem isto, qualquer ecrã de frete ou de factura reconstrói cadastros paralelos.

## Proposta de marcos

| Marco | O que fica demonstrável | Depende de | Ainda não inclui |
| --- | --- | --- | --- |
| M0 | Empresa, filiais, departamentos, acesso, auditoria mínima, documentos ligados | — | Operação |
| M1 | Clientes, fornecedores, trabalhadores, motoristas, viaturas, locais, artigos e armazéns | M0 | Fretes executados |
| M2 | P1 e P2 até ao encerramento operacional do frete, com disponibilidade real | M1 | Factura, se se quiser parar antes do valor. Não é módulo TMS concluído |
| M3 | P3 e P4: manutenção, stock e compras, com viatura a ficar indisponível e peça a sair do stock | M1 | Pode avançar em paralelo com M2 depois de M1 |
| M4 | P6: combustível até custo da viatura | M1 | Telemática |
| M5 | Facturação, recebimento, pagamento, tesouraria e lançamentos com origem | M2, M3, M4 conforme os custos que DEC-041 incluir | Modelo legal de demonstrações |
| M6 | Processamento salarial configurado, orçamento, rentabilidade e dashboards sobre os mesmos dados | M5 para o valor; M2 para a operação | Previsão por IA |
| M7 | Integrações da secção 10, cada uma com decisão própria | Marcos essenciais já aceites | Não é parte da primeira versão |

M3 pode ser construído em paralelo com M2 porque a manutenção não espera por um frete, mas a primeira versão não está aceite sem os dois: a visão exige tanto a viagem como a viatura disponível de verdade.

## Prioridade relativa

O caminho que o documento-fonte põe no centro da visão é o pedido de transporte até à contabilização e à rentabilidade (BR-03). Por isso M2 e M5 estão no eixo. WMS, CMMS, combustível e RH não são adiáveis para «uma segunda aplicação»: sem eles, a disponibilidade, o custo e o salário ficam falsos. São paralelos ao eixo, não opcionais.

Não há, no documento-fonte, uma instrução para entregar primeiro um TMS isolado.

## Riscos

| Risco | Porque importa | Contenção já escrita |
| --- | --- | --- |
| Fechar DEC-013, DEC-014, DEC-015 ou DEC-016 tarde | Pode obrigar a unir cadastros que já tenham sido separados | Não criar esses cadastros separados na construção |
| Inventar lei fiscal ou laboral para desbloquear M5 ou M6 | Produz requisitos falsos | Configuração vazia e critérios AC-ACC-01 e AC-HR-04 |
| Declarar o TMS concluído no fim de M2 | Ignora factura e disponibilidade | BR-25 e AC-TMS juntos com AC-FIN e AC-X |
| Tratar GPS como parte do acompanhamento | Aumenta a primeira versão contra a secção 10 | DEC-048 |
| Escolher stack durante a especificação | A secção 12 proíbe a imposição | Nenhuma escolha neste roteiro |

## Critérios para sair de um marco

Os critérios de [14-testing-and-acceptance-criteria.md](14-testing-and-acceptance-criteria.md) que o marco toca passam. Os DEC que o marco precise para ir além do mínimo estão decididos ou o marco limita-se ao comportamento já verificável sem eles.

Exemplo: M5 pode provar factura, recebimento e lançamento sem bloqueio de crédito. Não pode provar bloqueio de crédito antes de DEC-020.

## Antes de qualquer marco de construção

Continuam por aprovação explícita, fora deste documento: stack, dependências, inicialização da aplicação, estrutura física de dados, migrations e implementação de funcionalidades.

O passo seguinte recomendado, ainda documental ou de decisão, é fechar as decisões que mudam o modelo partilhado: DEC-013, DEC-014, DEC-015, DEC-016, DEC-017 e DEC-001. O resto pode esperar pelo marco que o usa.
