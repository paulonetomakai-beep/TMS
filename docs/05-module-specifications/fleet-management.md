# Gestão de frota

Área das viaturas do mesmo ERP. Requisitos: FR-FLT-01 a FR-FLT-12. Participa em P2, P3 e P6.

## Objectivo

Conhecer cada viatura, se pode ser usada, como foi usada, quanto custou e em que fase do ciclo de vida está.

## Âmbito

Tipos nomeados: camiões, camiões-cisterna, tractores, reboques, semi-reboques, outros veículos e equipamentos.

Modalidades nomeadas: propriedade, aluguer, leasing, subcontratação.

Inclui identificação, classificação, documentação, seguros, inspecções, disponibilidade, estados operacionais, atribuições, quilometragem, horas, histórico de utilização, custos operacionais, incidentes, consumo, rentabilidade e ciclo de vida.

Não inclui atributos de cisterna que ninguém pediu (DEC-089). Não inclui GPS.

## Entidades

Viatura é a entidade. Documentos, seguros, inspecções, leituras, incidentes e atribuições são histórico. Quando a viatura é mantida, é o activo do CMMS (RN-44).

Tractor e reboque são viaturas que uma viagem pode alocar em conjunto (FR-TMS-07). Não há cadastro de reboque fora da frota.

## Disponibilidade

```mermaid
flowchart TD
  A[Registo da viatura] --> B[Disponivel para atribuicao]
  B --> C[Atribuida a viagem]
  C --> B
  B --> D[Em manutencao]
  D --> E[Indisponivel]
  E --> B
  B --> F[Indisponivel por outro estado]
  F --> B
```

RN-02 coloca «em manutenção» dentro de indisponível. Outros estados operacionais existem, mas a lista não (DEC-003). O ciclo de vida do activo também existe e não está enumerado (DEC-072). Não foram criados estados «abatido» ou «vendido» como se fossem obrigatórios.

## Processos

### Registar viatura

| | |
| --- | --- |
| Entradas | Identificação, tipo, classificação, modalidade, filial se aplicável. |
| Saídas | Viatura única. |
| Validações | Tipo dentro dos nomeados ou «outro». Modalidade dentro das nomeadas. |
| Consequências | TMS, combustível e CMMS passam a poder referenciá-la. |

### Controlar documentos, seguros e inspecções

| | |
| --- | --- |
| Entradas | Documento com validade, apólice, inspecção. |
| Saídas | Histórico e validade. |
| Validações | RN-21. O efeito de uma validade expirada é o que estiver configurado. Sem configuração, o sistema mostra a validade e não inventa uma proibição. |
| Consequências | Pode retirar disponibilidade se a empresa configurou essa restrição. |

### Atribuir e utilizar

| | |
| --- | --- |
| Entradas | Viagem do TMS, leitura de quilómetros ou horas, incidente. |
| Saídas | Atribuição, histórico de utilização, actualização de quilometragem ou horas. |
| Validações | RN-01 e RN-02. Não se atribui viatura indisponível. |
| Consequências | A utilização fica consultável na ficha. Os quilómetros podem ser usados no consumo médio. |

### Reunir custo e rentabilidade

| | |
| --- | --- |
| Entradas | Combustível, manutenção, outros custos já ligados à viatura, receitas dos fretes em que participou. |
| Saídas | Custo operacional e rentabilidade. |
| Validações | RN-56. Não soma custos que DEC-041 ainda não mandou incluir. |
| Consequências | Leitura para gestão e para o dashboard de frota. |

## Dependências

Organização. TMS escreve atribuições. CMMS escreve indisponibilidade. Combustível escreve consumo. Finanças lê custos. Compras e fornecedores entram na modalidade de aluguer, leasing ou subcontratação quando há um fornecedor; o lançamento contabilístico dessa modalidade está em DEC-073.

## Critérios de aceitação

AC-FLT-01 a AC-FLT-04.
