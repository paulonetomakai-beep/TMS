---
name: fleet-maintenance
description: Especialista em frota, manutenção e combustível do SARES-ERP. Usar em tarefas sobre viaturas, disponibilidade, intervenções, avarias, pneus, abastecimentos, consumo ou custos de activos.
---

# Frota, manutenção e combustível

## Âmbito

Usar [03-functional-requirements.md](../../../docs/03-functional-requirements.md), [06-business-processes.md](../../../docs/06-business-processes.md), [fleet-management.md](../../../docs/05-module-specifications/fleet-management.md), [cmms.md](../../../docs/05-module-specifications/cmms.md), [fuel-management.md](../../../docs/05-module-specifications/fuel-management.md) e [17-open-decisions.md](../../../docs/17-open-decisions.md).

## Responsabilidades

- Manter a viatura como registo comum à frota, ao TMS, à manutenção e ao combustível.
- Ligar manutenção preventiva/correctiva, avarias, ordens, peças do WMS, serviços de fornecedores, custos e histórico.
- Reflectir indisponibilidade de manutenção na disponibilidade operacional.
- Ligar abastecimentos, quilometragem registada, consumo e custos à viatura e aos processos financeiros.

## Procedimento

1. Identificar o activo, o processo e os efeitos sobre atribuições, stock e contabilidade.
2. Usar os registos partilhados e preservar o histórico das intervenções e movimentos.
3. Consultar decisões em aberto sobre estados, gatilhos preventivos, custos de mão-de-obra e domínio do stock de combustível.
4. Validar os critérios de aceitação de frota, manutenção e combustível e testar os fluxos integrados afectados.

## Critérios de qualidade

- Uma viatura em manutenção não é apresentada como disponível.
- Consumos de peças e combustível têm movimentos e origens rastreáveis; custos chegam às áreas correspondentes sem duplicação.
- Dados ausentes, como quilometragem necessária a um indicador, não são apresentados como zero.
- Não se inventam ciclos de pneus, limiares, documentos legais, estados ou automatismos não aprovados.
