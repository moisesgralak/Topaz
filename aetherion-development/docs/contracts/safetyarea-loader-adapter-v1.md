# Aetherion SafetyArea Loader Adapter V1

O adaptador lê os arquivos `SafetyArea/*.json` diretamente e preserva cada registro como `RawJson` em `SafetyAreaRecord`. Não modifica o Loader herdado, nem extrai automaticamente `Rows`.

- Entrada: caminho do diretório SafetyArea.
- Saída: `SafetyAreaAdapterResult` com `Repository`, `FilesDiscovered`, `EmptyFiles` e `Diagnostics`.
- Tipos: `ModelA`, `ModelB`, `ModelC`, `Mixed`, `Unknown`.
- Arquivos vazios são contados separadamente e não geram registros.
- Arquivos com erro são relatados; os demais continuam sendo processados. Verifique `IsValid` antes de publicar o repositório ao Manager.
- O Manager pode ser construído com `new SafetyAreaManager(result.Repository)` após validar o resultado.
- Ainda não há verificação funcional de StageID, teleporte ou PvP.
