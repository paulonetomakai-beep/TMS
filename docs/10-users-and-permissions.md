# 10 — Utilizadores e permissões

Fonte: secção 6 do documento-fonte. A matriz é a proposta pedida por esse texto («propõe uma matriz»). Não está aprovada (DEC-018). Não cria cargos que a empresa não tenha.

## Confirmado

- Autenticação de utilizadores.
- Perfis e funções.
- Permissões por módulo e por acção.
- Aprovações.
- Separação de responsabilidades.
- Protecção de dados.
- Auditoria e histórico de operações.
- Controlo de acesso a informação sensível.

Utilizadores externos de portal não fazem parte da primeira versão (FR-FUT-05, FR-FUT-06, DEC-080).

## Acções sobre as quais a permissão tem de poder variar

Consultar, criar, alterar, confirmar, aprovar, anular ou estornar por procedimento, exportar ou ver relatórios. «Alterar» não inclui alterar factura confirmada nem lançamento já fechado no período: essas acções seguem RN-07, RN-08 e o encerramento de período.

Informação sensível, pelo menos: dados pessoais de trabalhadores e motoristas, salários, e documentos marcados como sensíveis. A lista legal está em DEC-037. O acesso a salários não é o mesmo que o acesso ao nome do motorista numa viagem.

## Separação mínima proposta

Enquanto DEC-018 não for aprovada, a especificação propõe que não seja a mesma pessoa, sem um segundo controlo, a acumular:

- confirmar a própria factura de cliente e registar o recebimento que a liquida;
- aprovar a própria requisição de compra e registar o pagamento ao fornecedor;
- ajustar stock e ser o único a autorizar a excepção de RN-05;
- alterar a disponibilidade da viatura e, sozinho, apagar o histórico da ordem de manutenção.

Isto realiza o pedido de separação de responsabilidades. Os pares exactos podem ser ajustados na aprovação da matriz.

## Matriz proposta

Legenda: C consultar, R registar, A aprovar ou confirmar, X sem acesso por defeito. Combinações reais são configuração. A tabela é o ponto de partida, não uma política fechada.

| Área | Administração | Comercial | Operações | Frota | Armazém | Manutenção | Combustível | RH | Compras | Finanças | Contabilidade |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| CRM | C | R | C | X | X | X | X | X | C | C | C |
| TMS | C | C | R | C | C | X | X | C | C | C | C |
| Frota | C | X | C | R | X | C | C | X | C | C | C |
| WMS | C | X | C | X | R | C | X | X | C | C | C |
| CMMS | C | X | C | C | C | R | X | X | C | C | C |
| Combustível | C | X | C | C | X | X | R | X | C | C | C |
| RH e salários | C | X | C motoristas | X | X | X | X | R | X | C custos | C |
| Compras | C | X | C | C | R requisição | R requisição | R requisição | X | R A | C | C |
| Facturação e recebimentos | C | C | X | X | X | X | X | X | X | R A | C |
| Pagamentos | C | X | X | X | X | X | X | X | C | R A | C |
| Contabilidade | C | X | X | X | X | X | X | X | X | C | R A |
| Documentos | C | R da área | R da área | R da área | R da área | R da área | R da área | R da área | R da área | R da área | R da área |
| Auditoria | C | X | X | X | X | X | X | X | X | X | C |

«C motoristas» significa consultar a disponibilidade e a identificação necessárias à atribuição, não o processo salarial.

A administração consulta a gestão. Não foi dado à administração o direito automático de alterar lançamentos ou apagar rasto. Se a empresa quiser esse poder, tem de o aprovar à parte, porque entra em conflito com auditoria e separação de funções.

## Aprovações já situadas

| Acto | Situação |
| --- | --- |
| Compras | Confirmado que há aprovação. Níveis em DEC-019. |
| Excepção de stock acima do disponível | A autorização é exigida por RN-05. Quem autoriza está em DEC-004. |
| Factura confirmada | Não se aprova uma alteração directa. Exige procedimento contabilístico (DEC-021). |
| Outros actos | DEC-081. |

## Auditoria

Toda a acção de confirmar factura, receber, pagar, lançar, ajustar stock, autorizar excepção, abrir ou concluir ordem de manutenção, e mudar disponibilidade de viatura ou motorista fica em histórico com utilizador e momento. Esse mínimo vem de RN-06, RN-09 e RN-10. O resto é DEC-050.

## Autenticação

O documento-fonte exige autenticação e não escolhe método. Palavra-passe, vários factores ou fornecedor de identidade são decisões técnicas futuras, sujeitas a aprovação, e não fazem parte desta especificação.
