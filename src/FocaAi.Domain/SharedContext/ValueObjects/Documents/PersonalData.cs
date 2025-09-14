using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace FocaAi.Domain.SharedContext.ValueObjects.Documents
{
    public sealed record PersonalData : ValueObject
    {
        #region Constructors

        private PersonalData() { }

        private PersonalData(DateTime? birthDate, string nationality)
        {
            BirthDate = birthDate;
            Nationality = NormalizeNationality(nationality);
        }

        #endregion

        #region Factories

        public static PersonalData Create(DateTime? birthDate, string nationality)
            => new(birthDate, nationality);

        #endregion

        #region Properties

        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; }

        [Required(ErrorMessage = "Nationality is required.")]
        [MaxLength(40, ErrorMessage = "Nationality must be at most 40 characters.")]
        public string Nationality { get; } = string.Empty;

        #endregion

        #region Public Methods

        public PersonalData Update(DateTime? birthDate = null, string? nationality = null)
            => new(birthDate ?? BirthDate, nationality ?? Nationality);

        public override string ToString()
            => $"{BirthDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "N/A"} - {Nationality}";

        #endregion

        #region Normalization

        private static string NormalizeNationality(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nationality is required.", nameof(value));
            return value.Trim().ToUpperInvariant();
        }

        #endregion
    }
}