# 13 — Requisitos de interface

Fonte: secção 7 do documento-fonte e NFR-10. Não existe design system, paleta numérica, grelha nem biblioteca visual. «Styling Guidelines» no documento-fonte está por produzir. Esta secção não inventa esse guia. Fixam-se apenas os requisitos já escritos.

## Confirmado

| ID | Requisito |
| --- | --- |
| UI-01 | Idioma português de Portugal. Outros idiomas não foram pedidos (DEC-052). |
| UI-02 | Interface clara, moderna e profissional. |
| UI-03 | Cores claras e neutras. Sem códigos de cor adicionais. |
| UI-04 | Navegação organizada pelas áreas funcionais do ERP, não por aplicações separadas. |
| UI-05 | Dashboard geral de gestão. |
| UI-06 | Dashboards por departamento. A lista de blocos é a proposta DEC-078. |
| UI-07 | Formulários consistentes entre áreas. |
| UI-08 | Tabelas com pesquisa, filtros e ordenação. |
| UI-09 | Histórico de registos visível no contexto da entidade. |
| UI-10 | Acções contextuais sobre o registo em que o utilizador está. |
| UI-11 | Indicadores visuais de estados. Os estados ainda sem lista fechada mostram o estado registado, sem inventar cores semânticas obrigatórias. |
| UI-12 | Notificações. Os eventos estão em DEC-038. A interface tem de ter sítio para notificações; não se lista um conjunto fictício. |
| UI-13 | Gestão documental acessível a partir da entidade e da área documental. |
| UI-14 | Responsividade. Os ecrãs obrigatórios em cada formato estão em DEC-039. |
| UI-15 | Evitar duplicação de menus, separações desnecessárias e funcionalidades dispersas. |

## Consequência de UI-04 e UI-15

O cliente abre-se num só sítio e é usado pelo comercial, pelo frete e pela factura. A viatura abre-se num só sítio e mostra utilização, manutenção, combustível e documentos. O motorista abre-se na área de pessoas e é escolhido na viagem. Repetir estes cadastros no menu de cada módulo viola o requisito.

Acções contextuais exemplo, sem desenhar o ecrã: a partir do frete, registar ocorrência, anexar comprovativo e seguir para facturação se o encerramento o permitir; a partir da viatura, ver disponibilidade e ordens; a partir da ordem de manutenção, reservar peça e abrir requisição.

## Permissões na interface

Um utilizador não vê acções que o seu perfil não pode executar. Dados sensíveis de RH não aparecem na escolha do motorista para a viagem, para além da identificação e da disponibilidade necessárias (matriz proposta).

## O que a interface não é

- Não é o portal do cliente nem a aplicação do motorista.
- Não é um tema gráfico aprovado.
- Não define componentes, tipografia nem espaçamento.

Quando a stack de interface for proposta, terá de satisfazer esta lista e ser aprovada antes de implementação. Esta fase não escolhe essa stack.
