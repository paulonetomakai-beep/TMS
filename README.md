# SARES-ERP

Aplicação web integrada para transporte rodoviário e logística. A interface e os processos desta primeira entrega seguem a documentação em `docs/`; a aplicação não inclui dados empresariais fictícios nem regras fiscais ou laborais angolanas pré-carregadas.

## Executar localmente

1. Instale o .NET 10 SDK.
2. Na raiz do projecto, execute:

   ```powershell
   dotnet run --project src\SaresErp.Web\SaresErp.csproj
   ```

3. Abra o endereço indicado pelo `dotnet run` (normalmente `http://localhost:5221`).
4. Na primeira utilização, abra **Configurar empresa**, crie a conta de administração e registe a empresa. Os campos de contas contabilísticas são opcionais, mas têm de estar configurados antes de confirmar facturas ou recebimentos.

A base de dados local SQLite é criada automaticamente em `src\SaresErp.Web\Data\app.db`. O ficheiro é local e está excluído do Git. O PostgreSQL é o destino de deployment; as migrations versionadas são destinadas a PostgreSQL.

## Âmbito funcional disponível

- Cadastro partilhado de clientes, fornecedores, trabalhadores, motoristas e viaturas.
- Fretes com alocação validada, progressão operacional, comprovativo e encerramento.
- Artigos, movimentos de stock com origem e bloqueio de saídas acima da existência.
- Ordens de manutenção ligadas à disponibilidade da viatura, consumo de peças e histórico.
- Registo de combustível associado a viaturas e leitura de quilometragem.
- Requisições de compra com aprovação e recepção de artigos no stock.
- Facturas para fretes encerrados, agrupamento por cliente, recebimentos parciais e lançamentos equilibrados com origem.
- Registo de metadados documentais ligados a entidades e histórico de auditoria.
- Anexos privados até 20 MB, ligados a registos empresariais e descarregáveis apenas por utilizadores autenticados da mesma empresa.

As áreas de RH, contabilidade, CRM e gestão documental são pontos de partida funcionais. Processamento salarial, períodos e demonstrações contabilísticas, assinaturas electrónicas, gestão de filiais, convites e matriz fina de permissões ainda exigem implementação e decisões empresariais documentadas. GPS, portais externos, banca automática, mapas e IA permanecem fora da primeira versão.

## Configuração local de segredos

O ficheiro `.env.local` é lido durante o arranque local e ignorado pelo Git. Não existem chaves de terceiros necessárias para os fluxos actuais; as variáveis de integrações futuras estão documentadas como exemplos comentados. Nunca coloque credenciais no código nem em `appsettings.json`.

## Verificação

```powershell
dotnet build src\SaresErp.Web\SaresErp.csproj
dotnet test tests\SaresErp.Tests\SaresErp.Tests.csproj
dotnet run --project tests\SaresErp.Tests\SaresErp.Tests.csproj
```
