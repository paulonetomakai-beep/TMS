# 09 — Relações entre entidades

Complementa [08-data-model.md](08-data-model.md). Os diagramas mostram relações confirmadas ou mínimas. Não são esquemas físicos. Cardinalidades em aberto estão anotadas e não foram desenhadas como obrigação.

## Grupos

```mermaid
flowchart TB
  org[Organizacao e acesso]
  parte[Cliente fornecedor contacto]
  pessoa[Trabalhador e motorista]
  frota[Viatura e activo]
  comercial[CRM e contrato]
  tms[Frete viagem carga]
  wms[Armazem artigo stock]
  cmms[Manutencao]
  fuel[Combustivel]
  compra[Compras]
  fin[Facturas tesouraria contabilididade]
  doc[Documento]
  org --> parte
  org --> pessoa
  org --> frota
  parte --> comercial
  comercial --> tms
  pessoa --> tms
  frota --> tms
  frota --> cmms
  frota --> fuel
  wms --> cmms
  compra --> wms
  compra --> cmms
  tms --> fin
  compra --> fin
  fuel --> fin
  pessoa --> fin
  doc --> tms
  doc --> fin
  doc --> frota
  doc --> pessoa
```

## Organização

```mermaid
erDiagram
  EMPRESA ||--o{ FILIAL : possui
  EMPRESA ||--o{ DEPARTAMENTO : possui
  EMPRESA ||--o{ CENTRO_CUSTO : possui
  EMPRESA ||--o{ UTILIZADOR : admite
  PERFIL ||--o{ PERMISSAO : agrupa
  UTILIZADOR }o--o{ PERFIL : recebe
```

Várias empresas legais não estão neste diagrama (DEC-084).

## Pessoas e motoristas

```mermaid
erDiagram
  TRABALHADOR }o--|| DEPARTAMENTO : pertence
  TRABALHADOR ||--o{ CONTRATO_TRABALHO : tem
  TRABALHADOR ||--o{ AUSENCIA : regista
  TRABALHADOR ||--o{ ASSIDUIDADE : regista
  TRABALHADOR ||--o| MOTORISTA : pode_ser
  FORNECEDOR ||--o| MOTORISTA : pode_prestar
  MOTORISTA ||--o{ ATRIBUICAO : recebe
```

A ligação do motorista externo ao fornecedor depende de DEC-016. Até lá, o motorista externo existe na área consolidada sem um terceiro cadastro.

## Cliente, comercial e frete

```mermaid
erDiagram
  CLIENTE ||--o{ CONTACTO : tem
  CLIENTE ||--o{ OPORTUNIDADE : origina
  CLIENTE ||--o{ PROPOSTA : recebe
  CLIENTE ||--o{ CONTRATO : celebra
  SERVICO ||--o{ TARIFARIO : preco
  CLIENTE ||--o{ SOLICITACAO : pede
  SOLICITACAO ||--o| FRETE : pode_originar
  CONTRATO ||--o{ FRETE : enquadra
  FRETE ||--o{ CARGA : transporta
  FRETE ||--o{ VIAGEM : executa
  VIAGEM ||--|| ROTA : regista
  VIAGEM ||--o{ OPERACAO_CARGA : realiza
  FRETE ||--o{ OCORRENCIA : sofre
  FRETE ||--o{ FACTURA_CLIENTE : pode_facturar
```

`pode_originar` e `pode_facturar` não fixam «um para um». DEC-044 e DEC-088 continuam abertos. Origem, destino e locais são Locais ligados ao frete; o diagrama omite-os para se ler.

## Viatura, manutenção e combustível

```mermaid
erDiagram
  VIATURA ||--o{ ATRIBUICAO : entra
  VIATURA ||--o{ LEITURA_USO : acumula
  VIATURA ||--o{ INCIDENTE_FROTA : regista
  VIATURA ||--o| ACTIVO : e_quando_mantida
  ACTIVO ||--o{ ORDEM_TRABALHO : sofre
  ORDEM_TRABALHO ||--o{ CONSUMO_PECA : consome
  ORDEM_TRABALHO ||--o{ SERVICO_EXTERNO : contrata
  DEPOSITO ||--o{ ABASTECIMENTO : fornece
  VIATURA ||--o{ ABASTECIMENTO : recebe
  MOTORISTA ||--o{ ABASTECIMENTO : quando_aplicavel
```

`ACTIVO` separado só existe para equipamento que não é viatura. Para camiões, tractor e reboque, a viatura é o activo.

## Stock e compras

```mermaid
erDiagram
  ARMAZEM ||--o{ AREA : contem
  AREA ||--o{ ZONA : contem
  ZONA ||--o{ POSICAO : contem
  ARTIGO ||--o{ EXISTENCIA : armazena
  POSICAO ||--o{ EXISTENCIA : localiza
  ARTIGO ||--o{ MOVIMENTO_STOCK : movimenta
  ORDEM_COMPRA ||--o{ RECEPCAO : antecede
  RECEPCAO ||--o{ MOVIMENTO_STOCK : entra
  CONSUMO_PECA ||--|| MOVIMENTO_STOCK : e
  FORNECEDOR ||--o{ ORDEM_COMPRA : recebe
```

A ordem de compra não liga directamente à existência. Liga à recepção, e a recepção ao movimento (RN-55).

## Dinheiro

```mermaid
erDiagram
  CLIENTE ||--o{ FACTURA_CLIENTE : deve
  FACTURA_CLIENTE ||--o{ RECEBIMENTO : liquidada_por
  FORNECEDOR ||--o{ FACTURA_FORNECEDOR : emite
  ORDEM_COMPRA ||--o{ FACTURA_FORNECEDOR : origina
  FACTURA_FORNECEDOR ||--o{ PAGAMENTO : liquidada_por
  FACTURA_CLIENTE ||--o{ LANCAMENTO : gera
  FACTURA_FORNECEDOR ||--o{ LANCAMENTO : gera
  RECEBIMENTO ||--o{ LANCAMENTO : gera
  PAGAMENTO ||--o{ LANCAMENTO : gera
  ABASTECIMENTO ||--o{ LANCAMENTO : gera
  PROCESSAMENTO ||--o{ LANCAMENTO : gera
  DIARIO ||--o{ LANCAMENTO : agrupa
  PERIODO ||--o{ LANCAMENTO : contem
  LANCAMENTO ||--|{ LINHA_LANCAMENTO : equilibra
```

Todo o lançamento automático destas relações guarda a origem (RN-52). Lançamento manual continua a ter de equilibrar (RN-08).

## Documentos

```mermaid
erDiagram
  DOCUMENTO }o--|| CLIENTE : ou
  DOCUMENTO }o--|| FORNECEDOR : ou
  DOCUMENTO }o--|| VIATURA : ou
  DOCUMENTO }o--|| MOTORISTA : ou
  DOCUMENTO }o--|| FRETE : ou
  DOCUMENTO }o--|| ORDEM_TRABALHO : ou
  DOCUMENTO }o--|| FACTURA_CLIENTE : ou
```

O diagrama mostra alternativas de ligação, não a obrigação de ligar o mesmo documento a todas as entidades. Cada documento liga à entidade que evidencia.

## Integridade que as relações têm de preservar

- Apagar ou arquivar um cliente não apaga o histórico de fretes e facturas.
- Apagar uma viatura não apaga manutenções, abastecimentos nem atribuições.
- Anular uma recepção tem de explicar o movimento de stock inverso, não esconder o movimento original (RN-09).
- Confirmar uma factura deixa de permitir alterar as linhas no próprio documento (RN-07).

A política de arquivo contra eliminação física não está no documento-fonte. O mínimo acima é consequência da rastreabilidade pedida. O prazo legal de conservação é DEC-100.
