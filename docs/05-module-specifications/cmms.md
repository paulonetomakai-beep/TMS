# CMMS

Manutenção de viaturas, equipamentos e activos. Requisitos: FR-CMMS-01 a FR-CMMS-16. Processo P3.

## Objectivo

Planear e executar manutenção, imobilizar o que não pode operar, consumir peças reais, contratar oficinas como fornecedores e guardar custo e histórico por activo.

## Essencial e futuro

Essencial: activos, fichas técnicas, componentes, sistemas, preventiva, correctiva, inspecções, pedidos, ordens de trabalho, avarias, diagnósticos, reparações, mão-de-obra, peças, serviços externos, histórico, custos, indisponibilidade, tempo de imobilização e indicadores.

Futuro: nenhum requisito da secção 10 é de manutenção. Telemetria que abriria ordens sozinha não está pedida.

## Entidades

Activo, que é a Viatura quando o objecto é uma viatura. Ficha técnica, Componente, Plano preventivo, Pedido, Ordem de trabalho, Avaria, Diagnóstico, Reparação, linhas de mão-de-obra, consumo de peças, serviço externo.

Equipamentos que não são viaturas: DEC-090. Até se saber quais são, o modelo admite o activo não viatura, mas a especificação não inventa geradores, empilhadores ou outros.

## Ciclo da ordem de trabalho

O texto exige histórico de execução e custos, não uma máquina de estados fechada. O mínimo para não perder os actos nomeados:

```mermaid
flowchart LR
  A[Pedido avaria plano ou inspeccao] --> B[Ordem aberta]
  B --> C[Execucao]
  C --> D[Pecas mao de obra servico externo]
  D --> E[Historico e custos]
  E --> F[Ordem concluida]
  B --> G[Indisponibilidade]
  F --> H[Disponibilidade reavaliada]
```

O instante em que a indisponibilidade começa e acaba é DEC-065. O que está fechado é o resultado: enquanto a viatura está em manutenção, não está disponível (RN-02).

## Processos

### Abrir trabalho

| | |
| --- | --- |
| Entradas | Activo, motivo (pedido, avaria, plano ou inspecção), descrição. |
| Saídas | Pedido e ordem de trabalho. |
| Validações | O activo existe. Se for viatura, é a viatura da frota. |
| Consequências | Passa a existir histórico, mesmo que a ordem ainda não tenha custos. Custos podem ser zero, mas o registo de custos tem de existir (RN-06). |

### Consumir peças

| | |
| --- | --- |
| Entradas | Artigo, quantidade, armazém. |
| Saídas | Reserva e depois movimento de saída com origem na ordem. |
| Validações | RN-05, RN-09, RN-47. Se não houver stock, o caminho é compras, não um stock negativo silencioso. |
| Consequências | O custo da peça entra no custo da ordem e do activo. |

### Contratar oficina

| | |
| --- | --- |
| Entradas | Fornecedor, descrição do serviço, valor. |
| Saídas | Contratação de serviço ligada à ordem e, em seguida, factura de fornecedor. |
| Validações | RN-49. Oficina é fornecedor. |
| Consequências | Compras e contas a pagar seguem P4. O custo entra na ordem. |

### Concluir

| | |
| --- | --- |
| Entradas | Diagnóstico, reparação, tempos de imobilização, custos. |
| Saídas | Ordem com histórico completo e activo cuja disponibilidade pode ser reposta. |
| Validações | RN-06. Não se conclui ordem sem execução e sem registo de custos. |
| Consequências | O TMS volta a ver a viatura se nenhum outro motivo a mantiver indisponível. Indicadores de manutenção lêem este histórico. |

## Mão-de-obra

Regista-se na ordem (FR-CMMS-10). Se o executante é trabalhador interno, o custo salarial já pode existir no RH. DEC-066 impede somar duas vezes ou omitir o custo. Até decisão, a ordem guarda as horas e a identificação de quem trabalhou, e não transforma essas horas num segundo salário.

## Dependências

Frota para viaturas. WMS para peças. Compras e fornecedores para serviços e para peças em falta. RH para identificar mão-de-obra interna. Contabilidade para o efeito financeiro dos custos. Documentos para anexos de manutenção.

## Critérios de aceitação

AC-CMMS-01 a AC-CMMS-05.
