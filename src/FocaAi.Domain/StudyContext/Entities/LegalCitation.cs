using FocaAi.Domain.SharedContext.Entities;

namespace FocaAi.Domain.StudyContext.Entities;

// Esta entidade antiga foi substituída pelo Objeto de Valor:
// FocaAi.Domain.StudyContext.ValueObjects.Law
// Remover os usos dos campos de navegação/status/periodo e migrar para a nova fábrica:
// Law.Create(source, instrumentNumber, article, subdivisionType, subdivisionValue)

// (Placeholder temporário para evitar quebra de referências; excluir após a migração.)
// Substituído por ValueObject Law (com enum LawSource).
// Migrar para: Law.Create(LawSource.CF, "88", "37", "§", "6º")
[Obsolete("Use FocaAi.Domain.StudyContext.ValueObjects.Law + LawSource enum.")]
internal sealed class LegacyLegalCitationPlaceholder { }
