# Gestão documental

Mecanismo único de documentos do ERP. Requisitos: FR-DOC-01 a FR-DOC-03. Processo P7.

## Objectivo

Guardar e recuperar a evidência das entidades de negócio, em vez de cada área ter o seu arquivo.

## O que o documento-fonte manda cobrir

Documentos empresariais, de clientes, de fornecedores, contratos, documentação de viaturas, documentação de motoristas, documentos de fretes, documentos de manutenção, documentos financeiros, comprovativos e anexos.

Isto é âmbito de ligação, não uma lista de tipos legais. Os tipos legais concretos estão em DEC-005, DEC-007, DEC-008 e RN-31.

## Essencial e futuro

Essencial: registo, ligação à entidade, consulta a partir da entidade e a partir da gestão documental, validade quando o documento a tem.

Futuro: assinatura electrónica (FR-FUT-09). Um comprovativo da primeira versão pode ser um documento anexado sem assinatura electrónica.

## Entidade

Documento, como em [08-data-model.md](../08-data-model.md). Não há Documento de frete como classe paralela com outro armazenamento. Há um documento cujo papel é «comprovativo de entrega» ou «documento de frete» e cuja ligação é o frete.

## Processo

| | |
| --- | --- |
| Entradas | Conteúdo, papel, entidade, validade opcional, sensibilidade. |
| Saídas | Documento consultável no contexto. |
| Validações | RN-53. Documento marcado como evidência de uma operação financeira, de uma entrega ou de uma ordem de manutenção tem de apontar para essa operação. Acesso a documentos sensíveis segue FR-SEC-06. |
| Consequências | RN-03 e as restrições de viatura podem ler a validade. O encerramento do frete pode exigir o comprovativo se RN-22 o incluir. A factura confirmada tem evidência associável (RN-10). |

## O que não faz

- Não extrai dados fiscais do ficheiro.
- Não valida autenticidade perante uma autoridade.
- Não substitui o estado do frete, da factura ou da ordem. O documento prova; o processo decide.
- Não define prazo de conservação (DEC-100).

## Dependências

Todas as áreas que produzem evidência. Nenhuma delas é dependência opcional para o mecanismo existir, mas um módulo que gere contratos, documentos de viatura, documentos de motorista, comprovativos ou facturas não está concluído se os guardar noutro sítio.

## Critérios de aceitação

AC-DOC-01 e AC-DOC-02.
