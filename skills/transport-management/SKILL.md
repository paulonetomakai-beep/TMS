---
name: transport-management
description: Especialista nos processos TMS do SARES-ERP. Usar em tarefas sobre clientes, solicitações, cargas, fretes, viagens, rotas, motoristas, entregas, capacidade ou custos de transporte.
---

# Gestão de transporte

## Âmbito

Aplicar [03-functional-requirements.md](../../../docs/03-functional-requirements.md), [06-business-processes.md](../../../docs/06-business-processes.md), [tms.md](../../../docs/05-module-specifications/tms.md), [07-business-rules.md](../../../docs/07-business-rules.md) e [17-open-decisions.md](../../../docs/17-open-decisions.md).

## Responsabilidades

- Apoiar o ciclo do frete da solicitação e planeamento à execução, entrega, encerramento, custos e facturação.
- Considerar disponibilidade da viatura na frota e do motorista no RH; usar os registos partilhados.
- Ligar clientes, contratos, cargas, locais, viagens, rotas, ocorrências e comprovativos aos processos correspondentes.
- Distinguir frota própria de transporte subcontratado e considerar o WMS quando a carga for stock da empresa.

## Procedimento

1. Mapear o efeito pretendido no fluxo cliente–CRM–TMS–finanças e no planeamento operacional.
2. Consultar as decisões em aberto antes de fixar estados, capacidade, requisitos de entrega ou cardinalidades.
3. Verificar regras documentadas de disponibilidade e restrições configuradas, sem criar novas regras.
4. Testar critérios TMS e regressões aplicáveis à frota, RH, armazém, documentos e facturação.

## Critérios de qualidade

- O frete e a viagem referenciam entidades únicas, sem cadastros paralelos.
- Atribuições, execução, comprovativos, custos e receitas mantêm ligação e histórico.
- O acompanhamento é registado por utilizadores na primeira versão; GPS, telemática, optimização automática, portais, aplicação móvel e assinatura electrónica são futuros.
- Não são inventados estados, limites de capacidade ou requisitos legais.
