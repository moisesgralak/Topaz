# SafetyArea Repository V1

- Usa `ISafetyAreaRepository` existente em `Aetherion.Core`.
- Recebe `IEnumerable<SafetyAreaRecord>` e cria um snapshot de leitura.
- Índices por `FileName` e `Format`, com comparação ordinal sem diferenciação de maiúsculas.
- Registros são ordenados por `Index` dentro de cada índice.
- Identificadores duplicados não são removidos.
- `RawJson` é string imutável; nenhum `JObject` mutável é exposto.
- Chaves ausentes retornam listas vazias.
- Não implementa índice StageID ou UniqueID: dependem de contratos adicionais.
- Não conecta automaticamente ao SafetyAreaLoader legado. Um adaptador será desenvolvido separadamente.
- Não escreve arquivos e não executa regras funcionais de jogo.
