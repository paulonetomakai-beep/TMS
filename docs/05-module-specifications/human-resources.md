# Recursos humanos

Área de pessoas do mesmo ERP. Requisitos: FR-HR-01 a FR-HR-13. Processo P5.

## Objectivo

Gerir trabalhadores e, na mesma área, os motoristas internos e externos que a operação atribui, até ao custo com pessoal. O salário não é uma aplicação à parte, nem o motorista é uma pessoa diferente do trabalhador interno.

## Essencial e futuro

Essencial: cadastro, dados pessoais e profissionais, departamentos, funções, contratos, documentação, qualificações, formação, horários, turnos, assiduidade, férias, ausências, horas extraordinárias, avaliação, processamento salarial, subsídios, descontos e custos com pessoal.

Futuro: aplicação móvel do motorista. Não há relógio de ponto externo especificado.

Não essencial enquanto não for validado: qualquer fórmula da lei laboral (DEC-032, RN-34, RN-37).

## Entidades

Trabalhador, Contrato, Qualificação, Formação, Horário, Turno, Assiduidade, Ausência, Hora extraordinária, Avaliação, Processamento salarial com linhas de subsídio e desconto, Motorista, Documento.

Departamento é o da organização.

## Motoristas

```mermaid
flowchart TD
  A[Trabalhador interno] --> C[Motorista na area consolidada]
  B[Prestador externo] --> C
  C --> D[Disponibilidade]
  D --> E[Atribuicao TMS]
  A --> F[Processamento salarial]
```

O prestador externo não recebe processamento salarial de trabalhador só por ser motorista. Pode ter custo através de fornecedor, se DEC-016 o ligar a um fornecedor. Até essa decisão, o prestador é registado na área de motoristas, com documentação e disponibilidade, sem simular um contrato de trabalho.

## Processos

### Admitir e documentar

| | |
| --- | --- |
| Entradas | Dados pessoais e profissionais, departamento, função, contrato, documentos, qualificações, formação. |
| Saídas | Trabalhador e, se for o caso, motorista interno. |
| Validações | RN-43. Dados salariais e documentos pessoais respeitam FR-SEC-06. |
| Consequências | A pessoa pode ser escalada e, mais tarde, processada. |

### Disponibilidade do motorista

| | |
| --- | --- |
| Entradas | Horário, turno, férias, ausências, validades documentais, restrições configuradas. |
| Saídas | Condição de disponível ou restringido para o TMS. |
| Validações | RN-03 e RN-51. Sem a lista de ausências bloqueantes (DEC-094) e sem a lista de documentos (DEC-007), só bloqueia o que a empresa tiver configurado. Não se aplicam tempos de condução. |
| Consequências | O TMS aceita ou recusa a atribuição com base nessa condição. |

### Assiduidade e horas extra

| | |
| --- | --- |
| Entradas | Registos de presença, ausência e horas extraordinárias. |
| Saídas | Histórico do período. |
| Validações | A viagem não cria horas extra sozinha (DEC-061). |
| Consequências | O processamento pode usar estes registos se a configuração salarial o disser. |

### Processar

| | |
| --- | --- |
| Entradas | Trabalhador, período, linhas de subsídio e desconto configuradas, assiduidade que a configuração mande usar. |
| Saídas | Processamento e custo com pessoal. |
| Validações | RN-34: linha sem regra configurada não é calculada por omissão legal. O processamento equilibrado, quando gera lançamento, respeita RN-08 e RN-52. |
| Consequências | Contabilidade recebe o efeito se as contas estiverem configuradas. A rentabilidade do frete não absorve este custo até DEC-041. |

### Avaliar

| | |
| --- | --- |
| Entradas | Trabalhador, período, registo de avaliação. |
| Saídas | Histórico de avaliação. |
| Validações | Não há escala obrigatória (DEC-031). |
| Consequências | Nenhuma consequência automática sobre salário ou atribuição. |

## Dependências

Organização e departamentos. TMS lê motoristas. Finanças e contabilidade recebem custos quando configurados. Gestão documental guarda os documentos do trabalhador e do motorista. Frota não cadasta motoristas.

## Critérios de aceitação

AC-HR-01 a AC-HR-04.
