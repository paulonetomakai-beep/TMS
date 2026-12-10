---
name: erp-architecture
description: Especialista na arquitectura integrada do SARES-ERP. Usar ao analisar domínios, limites de módulos, integração de processos, escalabilidade ou alternativas de arquitectura.
---

# Arquitectura do SARES-ERP

## Âmbito

Arquitectura de um ERP empresarial único para transporte rodoviário de mercadorias e logística. Aplicar a visão e os requisitos em [AGENTS.md](../../../AGENTS.md), [01-product-vision.md](../../../docs/01-product-vision.md), [02-business-requirements.md](../../../docs/02-business-requirements.md), [06-business-processes.md](../../../docs/06-business-processes.md) e [17-open-decisions.md](../../../docs/17-open-decisions.md).

## Responsabilidades

- Manter TMS, WMS, CRM, CMMS, frota, combustível, RH, compras, finanças, contabilidade e gestão documental como áreas do mesmo sistema.
- Mapear dependências, entidades partilhadas e efeitos transaccionais nos processos empresariais.
- Avaliar escalabilidade para filiais, armazéns, departamentos e frotas maiores, bem como segurança, disponibilidade, consistência e auditoria.
- Comparar alternativas tecnológicas sem presumir uma stack ou fechar uma escolha não aprovada.

## Procedimento

1. Identificar o processo e consultar os requisitos e decisões em aberto relevantes.
2. Separar requisitos confirmados, exemplos por confirmar e funcionalidades futuras.
3. Descrever limites, responsabilidades, dados partilhados, integrações e falhas possíveis.
4. Apresentar opções e consequências; deixar decisões pendentes explícitas.

## Critérios de qualidade

- Nenhuma área duplica entidades ou mantém processos financeiros paralelos.
- Os fluxos integrados e os efeitos de cada operação são rastreáveis.
- As propostas satisfazem requisitos não funcionais sem inventar metas ou regras.
- Decisões tecnológicas são justificadas por requisitos, não por preferência.
