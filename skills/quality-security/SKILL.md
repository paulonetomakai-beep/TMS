---
name: quality-security
description: Especialista em qualidade, testes e segurança do SARES-ERP. Usar ao validar alterações, desenhar testes, rever acessos, auditoria, dados sensíveis ou comportamento de falha.
---

# Qualidade e segurança do SARES-ERP

## Âmbito

Aplicar [04-non-functional-requirements.md](../../../docs/04-non-functional-requirements.md), [10-users-and-permissions.md](../../../docs/10-users-and-permissions.md), [14-testing-and-acceptance-criteria.md](../../../docs/14-testing-and-acceptance-criteria.md), [07-business-rules.md](../../../docs/07-business-rules.md) e [17-open-decisions.md](../../../docs/17-open-decisions.md).

## Responsabilidades

- Verificar autenticação, autorização por módulo/acção, protecção de dados sensíveis, aprovações e separação de responsabilidades.
- Assegurar auditoria e rastreabilidade de operações financeiras, stock, manutenção e fluxos entre módulos.
- Definir testes de comportamento, integração, regressão, validação e falhas, sem depender de uma tecnologia específica.
- Distinguir regras confirmadas, exemplos cuja classificação aguarda confirmação e decisões em aberto.

## Procedimento

1. Relacionar cada alteração com requisitos e critérios de aceitação verificáveis.
2. Cobrir resultados válidos e recusas, incluindo a garantia de que uma falha não deixa efeitos parciais.
3. Verificar acesso mínimo necessário e registo de quem fez a operação e sobre que entidade.
4. Executar os testes relevantes e reportar resultados reais, falhas e verificações não executadas.

## Critérios de qualidade

- Lançamentos desequilibrados, alterações directas a facturas confirmadas e movimentos não autorizados são testados segundo os requisitos documentados.
- Acesso a dados sensíveis respeita as permissões configuradas; a matriz proposta não é tratada como aprovada.
- Os testes cobrem regressões nos fluxos integrados afectados, não apenas operações CRUD.
- Não se inventam metas de desempenho, retenção ou conformidade legal ainda por decidir.
