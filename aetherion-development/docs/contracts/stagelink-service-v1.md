# StageLinkService V1

Implementação somente de leitura de `IStageLinkService`, usando `StageDataLoadResult` e registros `SafetyAreaRecord` já carregados.

- Constrói índice em memória de StageIDs distintos.
- Não aceita carga STAGE inválida, IDs ausentes ou duplicados na tabela de mapas.
- Usa exclusivamente `StageID` explícito no JSON de cada registro SafetyArea.
- `Matched` e `Unmatched` quando StageID inteiro existe; `Invalid` quando a propriedade está malformada; `Missing` para ModelA sem StageID; `NotApplicable` para outros modelos sem StageID.
- Preserva todos os registros, inclusive sem vínculo; `GetUnmatchedRecords()` inclui qualquer status diferente de Matched.
- `GetByStageId()` retorna apenas vínculos confirmados; `GetDiagnostics()` retorna Missing, Invalid e Unmatched.
- Não infere StageID por nome de arquivo nem altera JSON.

## Execução

`dotnet test "aetherion-development/tests/Aetherion.World.Tests/Aetherion.World.Tests.csproj" --configuration Release`

## Próxima etapa

Criar teste de integração com STAGE.json e SafetyArea reais, inspecionar quantos registros possuem StageID explícito e quantos vínculos são confirmados. Não presumir que todos os 353 registros SafetyArea tenham StageID.
