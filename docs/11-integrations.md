# 11 — Integrações

Há dois planos. O primeiro é obrigatório na primeira versão e acontece dentro do SARES-ERP. O segundo é a secção 10 do documento-fonte e fica de fora.

Não há integração externa obrigatória especificada para a primeira versão (DEC-029). Não foi escolhido protocolo, formato de ficheiro nem fornecedor.

## Integração interna

É partilha de entidades e de efeitos, não troca de mensagens entre aplicações. O detalhe dos passos está em [06-business-processes.md](06-business-processes.md).

| De | Para | O que passa | O que não pode acontecer |
| --- | --- | --- | --- |
| CRM | TMS | Cliente, contrato, serviço, tarifário, solicitação aceite | Segundo cadastro de cliente |
| TMS | Frota | Pedido de viatura disponível; devolução de utilização, km ou horas registadas | Atribuição de viatura indisponível ou em manutenção |
| RH | TMS | Motorista e disponibilidade | Atribuição que ignore documentação expirada segundo a configuração, ou ausência que a empresa tenha marcado como bloqueante |
| TMS | WMS | Carga ou descarga só quando a mercadoria é stock da empresa | Assumir que toda a carga é stock (DEC-013) |
| TMS | Finanças | Serviço executado e encerrado, custos e receitas do frete | Factura paralela à do financeiro |
| CMMS | Frota | Indisponibilidade e tempo de imobilização | Viatura em manutenção ainda disponível |
| CMMS | WMS | Consumo e reserva de peças | Stock privado da oficina interna |
| CMMS | Compras | Necessidade de peças em falta e serviços externos | Custo de oficina sem fornecedor |
| Compras | WMS | Recepção conferida de bens | Stock aumentado na ordem de compra |
| Compras | Finanças | Factura de fornecedor | Segunda factura em contas a pagar |
| Combustível | Frota | Consumo e custo por viatura | Consumo lançado numa viatura que não existe na frota |
| Combustível | Finanças e contabilidade | Despesa e custo | Custo só num relatório |
| RH | Finanças e contabilidade | Custo do processamento salarial | Regras legais embutidas |
| Finanças | Contabilidade | Facturas, recebimentos, pagamentos e demais efeitos, com origem | Lançamento automático sem documento de origem |
| Todas as áreas | Documentos | Evidências ligadas à entidade | Anexo órfão a fazer de comprovativo |
| Todas as áreas operacionais | Indicadores | Os mesmos valores já registados | KPI com extracto próprio e regras diferentes (RN-56) |

```mermaid
flowchart LR
  origem[Operacao confirmada]
  efeito[Efeito na area seguinte]
  rasto[Origem utilizador momento]
  origem --> efeito
  efeito --> rasto
```

Se o efeito não puder ser gravado, a operação que o exigia não fica concluída (NFR-16).

## Fronteiras internas que ainda não são integração fechada

| Fronteira | Estado |
| --- | --- |
| Carga do frete e artigo de stock | DEC-013 |
| Depósito de combustível e armazém | DEC-014 |
| Motorista externo e fornecedor | DEC-016 |
| Cliente que também é fornecedor | DEC-017 |
| Custo salarial dentro do custo do frete | DEC-041 |
| Mão-de-obra interna no custo do activo | DEC-066 |
| Transferências entre filiais | DEC-049 |

Enquanto estiverem abertas, a especificação liga apenas o que já é inequívoco e não simula a ligação em falta.

## Integrações futuras

Não são requisitos da primeira versão. Não têm campos obrigatórios no modelo actual. Quando forem aprovadas, cada uma precisará de decisão própria sobre dados, permissões e efeito nas regras.

| ID | Possibilidade | Relação com o que já é essencial |
| --- | --- | --- |
| FR-FUT-01 | GPS e telemática | Não substitui o acompanhamento por estados. Pode, no futuro, alimentar posição, km ou horas. |
| FR-FUT-02 | Localização de viaturas | Idem. |
| FR-FUT-03 | Monitorização de combustível | Não substitui o abastecimento registado. Pode, no futuro, alimentar medições. |
| FR-FUT-04 | Aplicação móvel de motoristas | A primeira versão regista a operação na interface do sistema. Responsividade não é esta aplicação (DEC-039). |
| FR-FUT-05 | Portal de clientes | Clientes não são utilizadores da primeira versão. |
| FR-FUT-06 | Portal de fornecedores | Fornecedores não são utilizadores da primeira versão. |
| FR-FUT-07 | Serviços bancários | A reconciliação da primeira versão usa movimentos registados no sistema. |
| FR-FUT-08 | Sistemas fiscais e contabilísticos externos | A contabilidade interna é essencial. A exportação ou ligação externa não. |
| FR-FUT-09 | Assinaturas electrónicas | O comprovativo existe sem este mecanismo. |
| FR-FUT-10 | Mapas e optimização de rotas | A rota registada existe sem optimizador. |
| FR-FUT-11 | Inteligência artificial para análise e previsão | Indicadores da primeira versão são cálculo sobre dados registados, não previsão. |

Nenhuma destas linhas foi detalhada com contratos de API, porque isso escolheria tecnologia e transformaria uma possibilidade em requisito.
