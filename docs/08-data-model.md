# 08 — Modelo de dados conceptual

Modelo independente de tecnologia (BR-16, BR-24). Não é esquema físico, não escolhe tipos de coluna e não autoriza migrations.

Atributos marcados **nomeados** vêm do documento-fonte. Atributos **mínimos** existem só para identificar, ligar ou cumprir uma regra já escrita. O que seria útil mas não está pedido não foi acrescentado.

Unicidade de códigos de negócio: DEC-082. Histórico campo a campo fora de stock, finanças e manutenção: DEC-050.

## Convenções

- Cada entidade tem identidade estável no sistema.
- Relações são lógicas. A cardinalidade indica o que o texto suporta. Onde a cardinalidade não está fechada, diz-se.
- Estados só entram quando o texto os exige. Listas fechadas em aberto ficam fora do modelo como enumerações inventadas.
- Não há entidade duplicada de cliente, fornecedor, trabalhador, viatura, artigo, factura ou documento.

## Organização e acesso

### Empresa

Identidade da transportadora. Mínimos: designação, moeda de referência inicial (Kwanza), estado de actividade.

### Filial

Pertence a uma empresa. Mínimos: designação, ligação à empresa. Fuso próprio: DEC-011. Várias empresas: DEC-084.

### Departamento

Pertence à empresa. Mínimos: designação. Liga trabalhadores e análise financeira.

### Centro de custo

Dimensão financeira. Estrutura interna por decidir (DEC-034). Mínimos: designação, ligação à empresa.

### Utilizador, perfil, permissão

Ver [10-users-and-permissions.md](10-users-and-permissions.md). Um utilizador da primeira versão actua em nome da empresa (DEC-080).

## Partes

### Cliente

Nomeado: cadastro, classificação, contactos, histórico. Mínimos: designação, classificação, estado comercial, filial de relação se a empresa a usar. Saldos não são atributos soltos: resultam de facturas e recebimentos.

### Fornecedor

Nomeado: cadastro e avaliação. Mínimos: designação, estado. A proposta de fundir cliente e fornecedor numa parte está em DEC-017 e não é entidade obrigatória deste modelo.

### Contacto

Ligado a cliente ou fornecedor. Mínimos: nome, meio de contacto, ligação à parte.

## Pessoas

### Trabalhador

Nomeado: dados pessoais e profissionais, departamento, função, contrato, documentação, qualificações, formação, horário, turno, assiduidade, férias, ausências, horas extraordinárias, avaliação, processamento, subsídios, descontos, custo. Mínimos de ligação: departamento, filial se aplicável.

O detalhe de cada evento (contrato, ausência, processamento) é entidade própria abaixo, para não esconder histórico dentro de um único registo.

### Motorista

Papel operacional sobre uma pessoa. Nomeado: interno ou prestador externo, documentação, disponibilidade, atribuição. Mínimos: tipo interno ou externo, ligação ao trabalhador quando interno, ligação ao fornecedor quando essa for a decisão DEC-016. Até DEC-016, o prestador externo não deve ganhar um terceiro cadastro de pessoa além da área consolidada de motoristas.

### Contrato de trabalho, qualificação, formação, horário, assiduidade, ausência, hora extraordinária, avaliação, processamento salarial

Uma entidade por conceito nomeado. O processamento referencia o trabalhador e o período e guarda subsídios e descontos como linhas configuradas, sem fórmula legal.

## Frota e activos

### Viatura

Nomeado: tipo (camião, camião-cisterna, tractor, reboque, semi-reboque, outro), identificação, classificação, modalidade (propriedade, aluguer, leasing, subcontratação), documentação, seguros, inspecções, disponibilidade, estado operacional, quilometragem, horas, custos, incidentes, consumo, rentabilidade, ciclo de vida. Mínimos: identificação, tipo, modalidade, filial responsável se existir.

Não existe segunda entidade «camião» paralela.

### Documento de viatura, seguro, inspecção de viatura, leitura de quilómetros ou horas, incidente de frota, atribuição

Entidades de histórico ligadas à viatura. A atribuição liga viatura, viagem e motorista quando a viagem é de frota própria.

### Activo de manutenção

Quando o activo é uma viatura, é a mesma viatura. Quando não é, é um equipamento (DEC-090) com ficha técnica, componentes e sistemas. Mínimos do equipamento: identificação e ligação à empresa.

### Componente

Ligado ao activo. Profundidade da árvore: DEC-063. Mínimos: designação, activo.

## Comercial e transporte

### Oportunidade, pedido de cotação comercial, proposta, contrato comercial, serviço, tarifário, reclamação, registo de satisfação

Uma entidade por conceito nomeado no CRM. A proposta referencia o cliente e os serviços. O contrato referencia o cliente. O tarifário referencia o serviço. A estrutura numérica do preço não está modelada além de «valor configurado» (DEC-054).

### Solicitação de transporte

Entrada do TMS. Mínimos: cliente, origem, destino, ligação opcional a contrato ou proposta.

### Frete

Núcleo operacional. Liga cliente, serviço contratado, cargas, documentos, locais, estado operacional, custos, receitas, encerramento. Pode originar factura. Não contém uma cópia dos dados do cliente.

### Carga do frete

Mercadoria transportada. Mínimos: descrição e ligação ao frete. Ligação a artigo de stock só quando DEC-013 disser que aquela carga é stock da empresa. Até lá, a ligação é opcional e não obrigatória.

### Local

Origem, destino ou local de operação. Reutilizado por fretes. Mínimos: designação.

### Viagem

Execução ligada ao frete. Mínimos: frete, rota registada, intervalo se for registado. Pode ter várias viagens se o negócio usar pernas; a obrigatoriedade está em DEC-088.

### Rota

Percurso registado da viagem. Sem geometria de optimização na primeira versão.

### Operação de carga ou descarga

Liga viagem e local. Pode ligar a movimento ou expedição de armazém quando DEC-013 o exigir.

### Ocorrência de frete

Atraso, ocorrência ou incidente. Mínimos: frete ou viagem, descrição, momento.

### Comprovativo de entrega

Documento (entidade Documento) ligado ao frete ou à viagem, com o papel de comprovativo.

## Armazém

### Armazém, área, zona, posição

Hierarquia nomeada. Posição pertence a zona, zona a área, área a armazém, armazém à empresa ou filial.

### Artigo

Catálogo único para produtos, materiais, peças e consumíveis, se a proposta DEC-091 for aceite. Até decisão, a especificação trata um só catálogo para não criar três stocks. Atributos nomeados: código interno, SKU, mínimo, máximo. Lote quando aplicável.

### Existência

Artigo numa posição ou armazém, com quantidade disponível, reservada e valor segundo o método ainda em aberto (DEC-022).

### Movimento de stock

Nomeado como histórico. Mínimos para RN-09: artigo, quantidade, sentido, data, origem do movimento (recepção, saída, transferência, ajuste, consumo de manutenção, contagem), referência da origem, utilizador. Lote quando aplicável.

### Reserva

Artigo, quantidade, motivo (preparação ou manutenção, no mínimo destes dois usos), referência da origem. Não é movimento de saída.

### Recepção, conferência, transferência, picking, expedição, contagem, ajuste

Actos nomeados. A recepção de compra referencia a ordem de compra. O ajuste referencia motivo. A contagem referencia armazém e resultado. O consumo da manutenção é uma saída cuja origem é a ordem de trabalho.

## Manutenção

### Plano preventivo

Ligado ao activo. Gatilho por configurar (DEC-064).

### Pedido de manutenção

Pode originar ordem de trabalho.

### Ordem de trabalho

Liga activo, tipo (preventiva, correctiva ou inspecção, porque esses três existem), estado de execução, linhas de mão-de-obra, linhas de peças, serviços externos, custos, tempos de imobilização. Histórico obrigatório (RN-06).

### Avaria, diagnóstico, reparação

Registos ligados à ordem ou ao pedido. O texto pede os três conceitos; não obriga três entidades físicas se a arquitectura os guardar como factos da mesma ordem. O modelo lógico distingue os factos para não os perder.

## Combustível

### Depósito

Armazenamento de combustível. Até DEC-014, não é uma posição WMS nem lhe é proibido vir a sê-lo. Mínimos: identificação, empresa ou filial.

### Movimento de combustível

Entrada por compra ou recepção, saída por abastecimento, ajuste de reconciliação. Rastreável.

### Abastecimento

Depósito ou compra, viatura, quantidade, valor, quilometragem quando registada, motorista quando aplicável.

Não há entidade de dispositivo telemático na primeira versão.

## Compras

### Requisição, aprovação, pedido de cotação a fornecedor, proposta de fornecedor, ordem de compra

Cadeia nomeada. A aprovação guarda quem decidiu e o resultado. A ordem referencia fornecedor e linhas de bens ou serviços.

### Linha de compra

Bem ligado a artigo quando for stock, ou serviço ligado a uma ordem de manutenção quando for oficina ou outro serviço externo.

## Finanças e contabilidade

### Factura de cliente

Uma entidade. Liga cliente, linhas de serviço ou frete, estado que distingue o que ainda pode ser corrigido do que está confirmado, impostos configurados, moeda. Notas de crédito referenciam a factura quando corrigem uma factura.

### Recebimento

Liga cliente, factura ou saldo, conta de tesouraria, valor.

### Factura de fornecedor

Uma entidade. Liga fornecedor, ordem ou serviço quando existirem, estado, valor. Pagamento referencia essa factura.

### Pagamento

Liga fornecedor, factura, conta de tesouraria.

### Conta de caixa, conta bancária, movimento financeiro, reconciliação

Tesouraria. A reconciliação da primeira versão liga movimentos internos; não exige extracto automático.

### Orçamento

Liga período, centro de custo ou departamento, valores previstos. Execução compara com movimentos reais. Política de excesso fora do modelo (DEC-033).

### Plano de contas, diário, período, lançamento, linha de lançamento

O lançamento tem pelo menos duas linhas equilibradas, diário, período e referência de origem quando for automático. Demonstrações e balancetes são saídas, não cadastros paralelos de valores.

## Documentos e rasto

### Documento

Tipo, entidade referenciada, papel (contrato, comprovativo, documento de viatura, documento de motorista, anexo financeiro, outro), validade opcional. Único mecanismo (RN-53).

### Registo de auditoria

Quem, quando, que operação, que entidade, para as operações que RN-10, RN-09 e RN-06 exigem, e para o restante âmbito quando DEC-050 o fechar.

## O que o modelo recusa

- Tabela de clientes dentro do TMS.
- Tabela de viaturas dentro do combustível ou da manutenção.
- Stock de peças só da manutenção.
- Factura «operacional» diferente da factura contabilística.
- Lançamento sem possibilidade de apontar à origem.
- Entidades de GPS, portal, otimizador, banco externo ou assinatura electrónica na primeira versão.
