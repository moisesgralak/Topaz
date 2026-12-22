# Aetherion Development

Estrutura independente de desenvolvimento para componentes MIR4 Aetherion.

## Projetos
- `src/Aetherion.Core`: contratos e modelos, sem dependência de infraestrutura.
- `src/Aetherion.Data`: loaders, repositórios e validadores.
- `src/Aetherion.World`: serviços e managers.
- `tests`: projetos xUnit correspondentes.

## Validação
Execute `dotnet test` em cada projeto de teste, ou utilize o workflow incluído.

O `SafetyAreaLoader.cs` original permanece no Server Console. Não foi movido nem integrado a esta estrutura.
Os testes iniciais são apenas smoke tests; não validam as regras funcionais de SafetyArea.
