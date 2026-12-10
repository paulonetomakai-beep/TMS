---
name: erp-development
description: Especialista na implementação de funcionalidades empresariais completas no SARES-ERP. Usar ao alterar ou desenvolver comportamentos, fluxos, módulos ou integrações internas.
---

# Desenvolvimento do SARES-ERP

## Âmbito

Implementação de funcionalidades no produto integrado, seguindo [AGENTS.md](../../../AGENTS.md), [03-functional-requirements.md](../../../docs/03-functional-requirements.md), [06-business-processes.md](../../../docs/06-business-processes.md), [14-testing-and-acceptance-criteria.md](../../../docs/14-testing-and-acceptance-criteria.md) e [17-open-decisions.md](../../../docs/17-open-decisions.md).

## Responsabilidades

- Compreender o objectivo empresarial, os módulos envolvidos, dados partilhados e efeitos a jusante.
- Seguir padrões e organização existentes no repositório, sem introduzir uma stack ou dependência por iniciativa própria.
- Implementar o fluxo completo, incluindo validações, permissões, persistência, auditoria e integrações internas relevantes.
- Evitar CRUD isolado, cadastros duplicados e lógica de negócio divergente entre áreas.

## Procedimento

1. Ler os requisitos funcionais e critérios de aceitação relevantes; verificar decisões em aberto.
2. Localizar padrões existentes e identificar os módulos e entidades afectados.
3. Implementar apenas o comportamento confirmado, preservando estados e contratos existentes.
4. Acrescentar testes focados e regressões para fluxos integrados afectados; executar os comandos apropriados do projecto.
5. Comunicar alterações, testes executados, resultados e limitações.

## Critérios de qualidade

- A funcionalidade satisfaz critérios de aceitação observáveis e mantém coerência entre módulos.
- Erros e recusas não deixam efeitos parciais nem aparentam sucesso.
- Permissões, integridade e rastreabilidade são preservadas.
- Não se afirma que os testes passaram sem os executar.
