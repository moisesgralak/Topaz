# SafetyArea Integration V1

Executar na raiz do repositório:

`dotnet test "aetherion-development/tests/Aetherion.World.Tests/Aetherion.World.Tests.csproj" --configuration Release --logger "console;verbosity=detailed"`

O teste procura `mir4-server-jsons/SafetyArea` subindo os diretórios a partir da pasta do executável. Alternativamente, defina `AETHERION_SAFETYAREA_PATH`.

Critérios: nenhum diagnóstico do adaptador; nenhuma perda de registros; consultas Manager por arquivo e formato; JSON original preservado em `RawJson`.

Referência histórica quando houver 435 arquivos: 353 registros, 95 vazios, 138 registros A, 196 B e 19 C (6 arquivos C, incluindo arquivos com múltiplos registros).

Não altera os JSONs. A integração funcional com o World Server ainda não é validada.
