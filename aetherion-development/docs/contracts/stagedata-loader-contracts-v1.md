# Aetherion StageDataLoader V1: contratos

Escopo: contratos públicos para leitura somente de `STAGE.json`. Não inclui implementação do parser.

- `IStageDataLoader.Load(path)` retorna `StageDataLoadResult`.
- `StageDataRecord` preserva o JSON original, índice e origem, com `StageId` anulável.
- `StageDataDiagnostic` descreve erro, aviso ou informação, sem corrigir dados automaticamente.
- `StageDataLoadResult.IsValid` será `false` quando ocorrer falha impeditiva (arquivo ausente, JSON inválido ou estrutura raiz incompatível). IDs ausentes, inválidos e duplicados deverão ser reportados; a política de severidade será validada na implementação.
- O identificador deve ser extraído apenas de propriedade explícita `StageID` no registro; não inferir a partir do nome do arquivo.
- Não descartar registros por ID ausente ou duplicado. O consumidor StageLinkService deverá decidir como tratar duplicidades.
- `IReadOnlyList` impede mutação via interface, mas a implementação deve entregar snapshots defensivos.

## Validação local

`dotnet build "aetherion-development/src/Aetherion.Core/Aetherion.Core.csproj" --configuration Release`

Próxima etapa: implementar `StageDataLoader` em Aetherion.Data e adicionar testes com arquivos sintéticos e STAGE real.
