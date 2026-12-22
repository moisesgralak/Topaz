# StageLinkService V1: contratos

Os contratos são independentes de Newtonsoft.Json e do Server Console.

- `StageLinkStatus`: `Matched`, `Unmatched`, `Missing`, `Invalid`, `NotApplicable`.
- `StageLinkRecord`: registro SafetyArea original, StageID opcional e estado de relacionamento.
- `StageLinkStatistics`: contagens por estado e mapas.
- `StageLinkDiagnostic`: código, gravidade, origem e descrição.
- `StageLinkResult`: resultado de construção do índice, com indicador de validade.
- `IStageLinkService`: consultas somente de leitura.

A inicialização será feita por construtor/factory na implementação, sem expor mutação na interface. Os contratos não inferem StageID a partir do nome do arquivo e não implementam regras de PvP ou teleporte.
