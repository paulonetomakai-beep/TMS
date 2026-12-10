# WMS

Gestão de armazéns e inventário da empresa, incluindo peças, consumíveis e materiais de manutenção. Requisitos: FR-WMS-01 a FR-WMS-17. Processos P3 e P4.

## Objectivo

Saber o que a empresa tem, onde está, quanto vale segundo o método que vier a ser escolhido, e por que motivo a quantidade mudou.

## Essencial e futuro

Essencial: estrutura do armazém, artigos, recepção, conferência, inspecção, entradas, saídas, arrumação, transferências, picking, expedição, cargas e descargas sob gestão de armazém, reservas, ajustes, contagens físicas e cíclicas, lotes quando aplicável, mínimo e máximo, reposição, valorização e histórico.

Futuro: nada da secção 10 é um requisito de armazém. Dispositivos e portais não entram.

## Entidades

Armazém, Área, Zona, Posição, Artigo, Existência, Movimento, Reserva, Recepção, Contagem, Ajuste. Liga a Ordem de compra, Ordem de trabalho e, condicionalmente, a Carga do frete.

## Ciclo de uma quantidade

```mermaid
flowchart TD
  A[Ordem de compra] --> B[Recepcao]
  B --> C[Conferencia e inspeccao]
  C --> D[Entrada rastreavel]
  D --> E[Arrumacao na posicao]
  E --> F[Disponivel]
  F --> G[Reserva]
  G --> H[Picking e saida]
  F --> I[Transferencia interna]
  F --> J[Contagem]
  J --> K[Ajuste se houver diferenca]
  H --> L[Expedicao ou consumo]
```

A ordem de compra não cria existência (RN-55).

## Processos

### Receber

| | |
| --- | --- |
| Entradas | Ordem de compra de bens, quantidades chegadas, resultado da conferência e da inspecção. |
| Saídas | Recepção e movimento de entrada, ou recepção recusada sem entrada. |
| Validações | Artigo do catálogo único. Posição de destino conhecida. RN-09. |
| Consequências | Stock disponível sobe apenas com a entrada aceite. Compras e contas a pagar podem seguir para a factura do fornecedor. A rejeição na conferência não aumenta stock. O circuito de devolução ao fornecedor não está no documento-fonte e não foi criado (DEC-102). |

I'll avoid introducing a new process. Say: a rejeição na conferência não aumenta stock. O circuito de devolução ao fornecedor não está no documento-fonte e não foi criado.

### Sair, reservar e transferir

| | |
| --- | --- |
| Entradas | Pedido de preparação, consumo de manutenção, transferência ou outra saída. |
| Saídas | Reserva e, mais tarde, movimento. |
| Validações | RN-05 e DEC-004. Reserva não pode exceder o disponível. Transferência interna conserva a quantidade total da empresa, mudando a posição. |
| Consequências | Manutenção recebe a peça. Expedição conclui a preparação. TMS só é afectado quando a carga é stock da empresa. |

### Contar e ajustar

| | |
| --- | --- |
| Entradas | Contagem física ou cíclica. |
| Saídas | Diferença e ajuste rastreável, se a contagem for aceite. |
| Validações | RN-09. Quem pode ajustar está limitado pela separação de funções proposta. |
| Consequências | A existência passa a coincidir com a contagem aceite. O valor do ajuste depende do método de valorização (DEC-022). |

### Repor

| | |
| --- | --- |
| Entradas | Mínimo, máximo e disponível. |
| Saídas | Sinal de reposição. Geração automática de requisição: DEC-056. |
| Validações | Não cria ordem de compra sem o processo de compras, incluindo aprovação. |
| Consequências | Compras pode abrir requisição. Até DEC-056, a reposição pode limitar-se a mostrar a necessidade. |

## Lotes

Se o artigo estiver marcado como sujeito a lote, o movimento exige lote (FR-WMS-13). O critério para marcar o artigo é DEC-024. Sem essa marca, o lote não é obrigatório.

## Dependências

Compras para entrada de bens comprados. Manutenção para consumo de peças. TMS apenas no caso DEC-013. Contabilidade para o valor do stock e dos consumos, quando o método de valorização existir. Sem esse método, a quantidade já tem de estar certa; o valor fica explícito como pendente.

## Critérios de aceitação

AC-WMS-01 a AC-WMS-06.
