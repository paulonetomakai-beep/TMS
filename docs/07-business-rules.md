# 07 — Regras de negócio

Fonte dos exemplos: secção 5 de `sares_erp_all_documentation.md`. A classificação foi atribuída pela redacção desses exemplos e pelo que o processo integrado exige. A classificação aguarda confirmação (DEC-101).

Três classes pedidas pelo documento-fonte:

- **Obrigatória** — o sistema aplica sempre.
- **Configurável** — a empresa define o parâmetro; o sistema aplica o que estiver configurado.
- **Legislação ou política interna** — o ponto existe, o conteúdo não. Não foi preenchido com lei angolana.

Regras derivadas estão marcadas. Não são frases do documento-fonte. Existem para impedir cadastros duplicados e efeitos sem origem. Se alguma for rejeitada, deve ser retirada, não reinterpretada em silêncio.

## Obrigatórias — exemplos do documento-fonte

| ID | Regra | Origem |
| --- | --- | --- |
| RN-01 | Uma viatura indisponível não pode receber uma nova atribuição operacional. | Exemplo §5 |
| RN-02 | Uma viatura em manutenção não pode ser considerada disponível. | Exemplo §5 |
| RN-04 | Um frete não pode ser encerrado sem cumprir os requisitos de entrega aplicáveis. | Exemplo §5 |
| RN-05 | Uma saída de armazém não pode ultrapassar o stock disponível, salvo excepção autorizada. | Exemplo §5 |
| RN-06 | Uma ordem de manutenção deve possuir histórico de execução e custos. | Exemplo §5 |
| RN-07 | Uma factura confirmada não deve ser alterada sem um procedimento contabilístico adequado. Enquanto DEC-021 não definir o procedimento, a alteração directa é recusada. | Exemplo §5 |
| RN-08 | Os lançamentos contabilísticos devem respeitar o equilíbrio. Lançamento desequilibrado é recusado. | Exemplo §5 |
| RN-09 | Os movimentos de stock devem manter rastreabilidade. | Exemplo §5 |
| RN-10 | As operações financeiras devem possuir histórico e evidências. | Exemplo §5 |

RN-04 depende da lista configurável RN-22. Sem essa lista, o único requisito de entrega já nomeado é o tratamento do comprovativo: a especificação não inventa outros bloqueios. Ver DEC-006.

RN-05 depende de quem pode autorizar a excepção (DEC-004). Sem autorização registada, a saída acima do disponível é recusada.

## Configuráveis — exemplos e parâmetros nomeados

| ID | Regra | Origem |
| --- | --- | --- |
| RN-03 | Um motorista com documentação obrigatória expirada fica sujeito às restrições operacionais configuradas. | Exemplo §5 |
| RN-21 | Os documentos que contam como obrigatórios para o motorista ou para a viatura são configuração. O conteúdo legal não vem no produto. | §2.5, §2.7, §11, DEC-007, DEC-008 |
| RN-22 | Os requisitos de entrega que impedem o encerramento do frete são os configurados para o serviço ou para a empresa. | RN-04, DEC-006 |
| RN-23 | Impostos e taxas aplicam-se segundo configuração, não segundo uma tabela embutida. | §11, DEC-009 |
| RN-24 | A moeda de referência inicial é o Kwanza. Outras moedas só entram se estiverem configuradas. | §11, DEC-010 |
| RN-25 | Stocks mínimo e máximo são parâmetros do artigo no armazém. | §2.2 |
| RN-26 | Os escalões de antiguidade de saldos são parâmetros. | §2.8, DEC-095 |
| RN-27 | O limiar de consumo anormal é parâmetro. A detecção em si é obrigatória. | §2.6, DEC-068 |
| RN-28 | Serviços e tarifários usados na proposta e no frete são os configurados. A fórmula de preço não está fixada. | §2.3, DEC-054 |

## Legislação ou política interna — sem conteúdo inventado

| ID | Ponto a validar localmente | Não foi especificado |
| --- | --- | --- |
| RN-31 | Documentos legais de motorista, viatura e transporte. | Nomes de documentos, prazos, autoridades. |
| RN-32 | Impostos e taxas sobre vendas, compras, combustível e salários. | Códigos, incidências, isenções. |
| RN-33 | Plano de contas, diários obrigatórios e demonstrações. | Qualquer plano nacional ou sectorial. |
| RN-34 | Processamento salarial, subsídios e descontos. | Fórmulas laborais. |
| RN-35 | Retenção de documentos e de dados pessoais. | Prazos e bases legais. |
| RN-36 | Tratamento contabilístico de aluguer, leasing e subcontratação. | Normativo contabilístico. |
| RN-37 | Tempos de condução, descanso e efeitos automáticos na assiduidade. | Qualquer limite horário. |

Enquanto estas linhas não forem validadas, o sistema oferece o sítio para configurar o resultado dessa validação. Não calcula um resultado legal por omissão.

## Derivadas da integração

Servem BR-01, BR-02 e os fluxos P1–P6. Classe proposta: obrigatórias. Confirmação incluída em DEC-101.

| ID | Regra |
| --- | --- |
| RN-41 | Cliente do CRM, do TMS e de contas a receber é o mesmo registo. |
| RN-42 | Fornecedor de compras, contas a pagar, combustível e oficina é o mesmo registo. |
| RN-43 | Motorista interno referencia o trabalhador. Não há segundo cadastro de pessoa. |
| RN-44 | Viatura da frota, da atribuição, do combustível e da manutenção é o mesmo registo. |
| RN-45 | Factura de cliente usada na receita do frete, em contas a receber e na contabilidade é o mesmo documento. |
| RN-46 | Factura de fornecedor usada em compras, contas a pagar e contabilidade é o mesmo documento. |
| RN-47 | Peça ou material consumido numa ordem de manutenção é movimento do stock da empresa. |
| RN-48 | Recepção de bens comprados para stock entra no WMS e só então altera a quantidade disponível. |
| RN-49 | Serviço externo de manutenção é contratação de um fornecedor, não um custo sem origem. |
| RN-50 | Abastecimento referencia viatura da frota e gera custo operacional. |
| RN-51 | Atribuição de motorista consulta a disponibilidade produzida pelo RH e pelas restrições configuradas. |
| RN-52 | Efeito contabilístico automático referencia a operação de origem. |
| RN-53 | Documento de evidência referencia a entidade da operação. Um arquivo solto não substitui essa ligação. |
| RN-54 | Pedido de cotação comercial e pedido de cotação a fornecedor não são o mesmo processo nem o mesmo registo. |
| RN-55 | Ordem de compra não aumenta stock. A recepção conferida é que o aumenta. |
| RN-56 | Indicador de rentabilidade lê os mesmos custos e receitas. Não há um segundo apuramento paralelo com outras regras não documentadas. |

## Regras que não foram criadas

Não há regra confirmada sobre bloqueio de crédito, cancelamento de frete, numeração, rateio de custos indirectos, consolidação entre filiais, geração automática de horas extra, ou sanção por consumo anormal. Estão em [17-open-decisions.md](17-open-decisions.md).
