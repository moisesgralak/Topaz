# Aetherion SafetyArea Manager V1

- Mantém os namespaces `Aetherion.*` e os projetos existentes.
- Adiciona `GetAll()` à interface `ISafetyAreaRepository` para estatísticas consistentes.
- `SafetyAreaManager` recebe o repositório por injeção de dependência.
- Consultas: `GetByFileName`, `GetByFormat`; estatísticas: `GetStatistics`.
- `FilesWithRecords` conta apenas arquivos com registros. Arquivos `[]` não são representados no Repository V1.
- Não integra automaticamente o Loader herdado, nem valida StageID ou regras espaciais.
- Nenhum arquivo JSON original é alterado.
- O pacote substitui `ISafetyAreaRepository.cs`, `ISafetyAreaManager.cs` e `SafetyAreaRepository.cs`; faça commit em uma branch de desenvolvimento.
