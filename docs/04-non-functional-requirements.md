# 04 — Requisitos não funcionais

Fonte: secção 9 de `sares_erp_all_documentation.md`, mais os requisitos de segurança, auditoria, privacidade, concorrência e consistência repetidos nas secções 4, 5 e 6.

Não há metas numéricas no documento-fonte. Inventar tempos de resposta, percentagens de disponibilidade, RPO ou RTO violaria a regra de não preencher lacunas. Essas metas são DEC-026.

As qualidades aplicam-se ao sistema inteiro, não a um módulo isolado.

| ID | Qualidade | Requisito confirmado | Em aberto |
| --- | --- | --- | --- |
| NFR-01 | Segurança | Autenticação, permissões, aprovações e protecção de dados fazem parte do produto. | Mecanismo técnico; categorias legais (DEC-037). |
| NFR-02 | Desempenho | O sistema deve ter desempenho adequado a PME e ao crescimento previsto. | Limiares e volumes de referência. |
| NFR-03 | Escalabilidade | Deve poder crescer para mais filiais, armazéns, departamentos, frotas e unidades. | Meta de volume. |
| NFR-04 | Disponibilidade | A disponibilidade é requisito do sistema. | Percentagem e janelas. |
| NFR-05 | Fiabilidade | As operações confirmadas não se perdem nem se aplicam pela metade. Liga-se a NFR-16. | Definição operacional de falha aceite. |
| NFR-06 | Integridade dos dados | Integridade referencial, unicidade, estados válidos e uma só versão de cada entidade partilhada. | Chaves de negócio (DEC-082). |
| NFR-07 | Auditoria | Operações ficam em histórico. Operações financeiras têm histórico e evidências. Stock é rastreável. Ordens de manutenção têm histórico de execução e custos. | Cobertura mínima para as restantes entidades (DEC-050) e prazo de retenção (DEC-100). |
| NFR-08 | Recuperação de desastres | É requisito. | Cenários e objectivos (DEC-027). |
| NFR-09 | Backups | São requisito. | Frequência, âmbito e prova de restauro (DEC-027). |
| NFR-10 | Usabilidade | Interface clara, moderna e profissional, em português de Portugal, como na secção 7. | Detalhe em [13-user-interface-requirements.md](13-user-interface-requirements.md). Não há design system. |
| NFR-11 | Acessibilidade | É requisito. | Norma e nível (DEC-028). |
| NFR-12 | Manutenibilidade | O sistema é um produto evolutivo. Módulos não se concluem como ilhas. Decisões técnicas importantes ficam documentadas quando existirem. | Nada numérico. |
| NFR-13 | Interoperabilidade | É requisito de arquitectura futura e de integração interna actual. As ligações externas da secção 10 não são da primeira versão. | Contratos externos da primeira versão (DEC-029). |
| NFR-14 | Privacidade | Protecção de dados e acesso restrito a informação sensível. Dados de trabalhadores e motoristas são sensíveis no sentido de negócio. | Enquadramento legal (DEC-037). |
| NFR-15 | Controlo de concorrência | Duas operações simultâneas não podem corromper stock, saldo, disponibilidade ou lançamento. | Regra visível ao utilizador (DEC-036). A escolha de bloqueio optimista ou pessimista é técnica e fica para a fase de arquitectura. |
| NFR-16 | Consistência transaccional | Um acto que atravessa módulos — por exemplo consumo de peça na ordem de manutenção, ou factura confirmada que gera efeito contabilístico — fica completo e coerente, ou não fica aplicado. | Fronteira exacta de cada acto, a fechar quando a arquitectura for aprovada, sem mudar o resultado de negócio. |

## Consequências para a arquitectura, sem escolher tecnologia

A tecnologia que vier a ser proposta tem de conseguir, no mínimo:

- uma base lógica partilhada para as entidades de [08-data-model.md](08-data-model.md);
- transacções que cubram os efeitos dos processos de [06-business-processes.md](06-business-processes.md);
- autorização por módulo e por acção;
- rasto de quem fez o quê sobre operações financeiras, stock e manutenção;
- configuração de moeda, impostos, períodos e permissões sem alterar código para cada cliente;
- crescimento multi-filial sem partir o cadastro.

Isto não selecciona linguagem, framework, base de dados nem fornecedor (BR-24).

## Verificação

Um requisito não funcional só pode ser dado como testado quando existir meta aprovada ou um teste de comportamento binário. Hoje são verificáveis sem meta numérica:

- recusa de lançamento desequilibrado;
- recusa de alteração directa de factura confirmada;
- recusa de saída acima do stock sem autorização;
- presença de origem no efeito contabilístico automático;
- presença de histórico na ordem de manutenção;
- uma única ficha de viatura vista pela frota, pelo TMS, pelo combustível e pela manutenção.

Metas de tempo, disponibilidade e recuperação não são verificáveis até DEC-026 e DEC-027.
