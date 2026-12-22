# StageDataLoader V1

Implementação de `IStageDataLoader` em `Aetherion.Data`, sem alterações em `STAGE.json`.

- Entrada: caminho para um arquivo JSON cujo elemento raiz é uma lista.
- Cada elemento é preservado em `StageDataRecord.RawJson` e mantém seu índice original.
- Somente a propriedade explícita `StageID` numérica inteira (`Int32`) é reconhecida.
- Ausência, formato inválido e duplicidade de StageID geram avisos, sem excluir registros.
- Erros de caminho, leitura, JSON inválido ou raiz não-array tornam `IsValid=false`.
- Nenhum relacionamento com SafetyArea é inferido nesta etapa.

## Comandos

`dotnet test "aetherion-development/tests/Aetherion.Data.Tests/Aetherion.Data.Tests.csproj" --configuration Release`

## Próxima validação

Executar com o STAGE.json real e comparar quantidade de registros, IDs distintos e diagnósticos com a auditoria histórica (662 registros). Não codificar esse total na implementação.
