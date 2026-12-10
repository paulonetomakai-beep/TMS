# ADR-0001: Stack tecnológica inicial

- **Estado:** aceite para a primeira fase, autorizada pelo utilizador
- **Data:** 2026-12-09

## Contexto

O SARES-ERP exige um único sistema integrado, dados relacionais coerentes, transacções rastreáveis, autenticação empresarial, crescimento multi-filial e uma interface portuguesa. A documentação não impõe tecnologia. A matriz de perfis continua por aprovar (DEC-018); a instalação de várias empresas legais continua por decidir (DEC-084).

## Decisão

- **Aplicação:** monólito modular em ASP.NET Core 10 LTS e Blazor Web App com interactividade no servidor. As áreas de negócio mantêm limites internos, partilham serviços e dados, e são entregues como uma aplicação.
- **Persistência:** PostgreSQL 18.7 como base de dados de deployment; EF Core 10.0.16 com Npgsql EF Core 10.0.4. SQLite 10.0.16 serve apenas o desenvolvimento e os testes locais, para não exigir instalação administrativa de PostgreSQL. As migrations versionadas são para PostgreSQL; SQLite local cria o esquema a partir do modelo e não é o alvo de produção.
- **Identidade e autorização:** ASP.NET Core Identity 10.0.16, cookies de sessão e palavras-passe guardadas pelo Identity. Perfis usam permissões configuráveis por módulo e acção. Não se fixa uma matriz de cargos nem se atribui acesso por filial sem decisão empresarial.
- **API:** endpoints REST/JSON do ASP.NET Core para futuras integrações; OpenAPI para descrever os contratos quando forem introduzidos. Integrações externas continuam fora da primeira versão.
- **Testes:** MSTest 4.0.2 para testes automatizados e Playwright para validar fluxos completos de browser sobre a aplicação Kestrel.
- **Execução e deployment:** Kestrel durante desenvolvimento e imagem de contentor Docker, com PostgreSQL como serviço separado, para deployment portável. Não fica escolhido fornecedor cloud.

## Fundamentação e alternativas

.NET 10 é uma versão LTS activa, já existe runtime .NET 10 nesta máquina e disponibiliza Identity, Blazor e transacções EF Core no mesmo ecossistema. Blazor Server permite interfaces empresariais com componentes C# e autenticação por cookie sem acrescentar um cliente JavaScript e um servidor de API separados ao primeiro marco.

PostgreSQL é relacional, suporta integridade referencial e concorrência transaccional e tem uma política de suporte de cinco anos por versão principal. A versão 18.7 está suportada e é mais amadurecida do que a versão 19.0, publicada recentemente. O provider Npgsql 10.0.4 e o EF Core 10 são compatíveis com .NET 10.

React com NestJS foi considerado pela flexibilidade do ecossistema, mas requer uma aplicação cliente e um backend separados, além de coordenação adicional de sessões e autorização. Laravel com Filament foi considerado pela produtividade em back-offices, mas introduziria PHP e convenções de interface adicionais sem resolver as integrações transaccionais que distinguem este ERP. Nenhuma alternativa foi rejeitada por popularidade.

Foram consultadas páginas de ASP.NET Core, Blazor, EF Core, Npgsql, PostgreSQL e Playwright no Context7, e verificadas versões e suporte nas fontes oficiais e NuGet. O Context7 MCP de documentação não estava disponível; a documentação Context7 foi consultada através do endpoint público. A instalação local de PostgreSQL não foi possível neste ambiente: o instalador exige privilégios de administrador e o download via WinGet recebeu HTTP 403. Por isso, SQLite fica limitado ao desenvolvimento/testes locais; a configuração e as migrações de produção mantêm PostgreSQL como alvo.

## Consequências

- A implementação inicial é um monólito modular; não se introduzem microserviços nem integrações futuras.
- A configuração local não contém segredos de produção. PostgreSQL em deployment recebe credenciais por configuração externa.
- Testes locais com SQLite não substituem a validação de produção com PostgreSQL. Essa validação deve correr em CI ou num ambiente com PostgreSQL antes de qualquer release de produção.
- A criação da empresa inicial e o acesso de configuração serão explícitos; não se criam contas, empresas ou métricas fictícias.
- A primeira entrega implementa configuração inicial, autenticação por cookie, empresas, filiais, utilizadores, perfis/permissões, painel e auditoria. As regras de acesso por empresa/filial e a consolidação entre empresas não são assumidas enquanto a DEC-084 estiver em aberto.
- O perfil `System Owner` é uma conta técnica inicial com permissões para configurar o sistema; não é uma matriz de cargos empresariais. Atribuição e alteração de permissões são limitadas às permissões efectivamente detidas pelo administrador activo.
- A versão local de MSTest usa o pacote 4.0.2 já disponível em cache; a restauração de versões mais recentes foi bloqueada pela indisponibilidade de acesso a `api.nuget.org`. A validação de browser usa Playwright separadamente e não acrescenta uma dependência de browser à aplicação.
- A migration inicial PostgreSQL foi gerada e o SQL foi validado com o provider Npgsql. Não foi aplicada nem testada numa instância PostgreSQL; essa validação continua obrigatória antes do deployment.
