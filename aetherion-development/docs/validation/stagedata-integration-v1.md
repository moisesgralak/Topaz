# StageData Integration Test V1

Teste de integração com o `STAGE.json` real, usando `StageDataLoader`.

## Localização

Procura `mir4-server-jsons/STAGE.json` a partir dos diretórios ancestrais do executável de testes. Se necessário, procura recursivamente dentro de `mir4-server-jsons`. Se houver múltiplas correspondências, exige `AETHERION_STAGE_PATH` para evitar seleção ambígua.

No PowerShell, para indicar o arquivo explicitamente:

`$env:AETHERION_STAGE_PATH = "C:\caminho\para\STAGE.json"`

## Execução

`dotnet test "aetherion-development/tests/Aetherion.Data.Tests/Aetherion.Data.Tests.csproj" --configuration Release --logger "console;verbosity=detailed"`

## Validações

- Leitura sem erros impeditivos; raiz array.
- Contagem idêntica à quantidade de elementos no arquivo original.
- Ordem, índices e conteúdo JSON preservados.
- Arquivo original intacto (SHA-256 antes/depois).
- Estatísticas de StageID válidos e distintos consistentes.
- Relatório de diagnósticos por código.
- Referência histórica de 662 registros: se mudar, investigar a origem da diferença antes de atualizar o teste.

O teste não exige que todos os registros tenham StageID nem que não haja duplicidades; esses casos são diagnósticos e não perda de dados. Nenhum relacionamento SafetyArea é inferido.
