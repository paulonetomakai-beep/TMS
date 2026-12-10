---
name: database-engineering
description: Especialista no modelo de dados integrado do SARES-ERP. Usar ao analisar entidades, relações, integridade, transacções, concorrência, desempenho ou migrações.
---

# Engenharia de dados do SARES-ERP

## Âmbito

Modelação e evolução dos dados empresariais com base em [08-data-model.md](../../../docs/08-data-model.md), [09-entity-relationships.md](../../../docs/09-entity-relationships.md), [04-non-functional-requirements.md](../../../docs/04-non-functional-requirements.md) e [17-open-decisions.md](../../../docs/17-open-decisions.md). O modelo documentado é conceptual; não constitui autorização para criar um esquema físico.

## Responsabilidades

- Preservar registos partilhados para cliente, fornecedor, trabalhador/motorista, viatura, artigo, factura e documento.
- Manter relações, integridade referencial, unicidade aprovada, histórico e origem dos movimentos.
- Assegurar consistência transaccional e controlo de concorrência em stock, saldos, disponibilidade e lançamentos.
- Avaliar desempenho a partir dos processos e volumes conhecidos, sem inventar metas nem escolher tecnologia por omissão.

## Procedimento

1. Identificar os processos, entidades e invariantes afectados antes de propor alterações.
2. Confirmar no registo de decisões o que está aprovado; não materializar alternativas em aberto como regras.
3. Explicitar cardinalidades, ciclo de vida, histórico, operações concorrentes e consequências de falha.
4. Para migrações autorizadas, definir validação dos dados, compatibilidade e recuperação; não as executar sem autorização.

## Critérios de qualidade

- Operações relacionadas não deixam dados parciais ou referências órfãs.
- Movimentos de stock, efeitos financeiros e alterações de manutenção conservam a origem e o histórico exigidos.
- Uma migração proposta preserva dados e permite verificar o resultado.
- Recomendações físicas mantêm-se independentes de tecnologia até avaliação e aprovação.
