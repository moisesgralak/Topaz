# SafetyArea Integration V1.1

Substitui o teste `SafetyAreaRealDataIntegrationTests.cs` da V1.

- `FILE_MODEL_COUNT`: agrupa registros por nome de arquivo e conta o formato de cada arquivo não vazio.
- `RECORD_MODEL_COUNT`: conta registros individuais por formato.
- `TOTAL_RECORDS`: soma dos registros e estatísticas do Manager.
- `EMPTY_FILES`: compara total de arquivos com vazios + não vazios.
- `MIXED_RECORDS` e `UNKNOWN_RECORDS`: exigem zero.
- Preserva `RawJson` e verifica consultas por arquivo e formato.

Referência histórica de arquivos (quando 435): A=138, B=196, C=6, vazios=95; total de registros=353. Não exige B=196 nem C=19 como contagens de registros.

Executar na raiz do repositório:
`dotnet test "aetherion-development/tests/Aetherion.World.Tests/Aetherion.World.Tests.csproj" --configuration Release --logger "console;verbosity=detailed"`

O teste não modifica JSONs. O carregador, o repositório e o manager existentes não precisam ser alterados.
