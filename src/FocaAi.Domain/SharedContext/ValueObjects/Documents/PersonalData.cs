using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace FocaAi.Domain.SharedContext.ValueObjects.Documents
{
    public sealed record PersonalData : ValueObject
    {
        #region Constructors

        private PersonalData() { }

        private PersonalData(string firstName, string? lastName, string nationality)
        {
            FirstName = NormalizeName(firstName, nameof(FirstName), required: true);
            LastName = NormalizeName(lastName, nameof(LastName), required: false);
            Nationality = NormalizeName(nationality, nameof(Nationality), required: true);
            FullName = BuildFullName(FirstName, LastName);
        }

        #endregion

        #region Factories

        public static PersonalData Create(string firstName, string? lastName, string nationality)
            => new(firstName, lastName, nationality);

        #endregion

        #region Properties

        [Required]
        [MaxLength(80)]
        public string FirstName { get; }

        [MaxLength(120)]
        public string? LastName { get; }

        [Required]
        [MaxLength(8)]
        public string Nationality { get; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; }

        #endregion

        #region Public Methods

        public PersonalData Update(string? firstName = null, string? lastName = null, string? nationality = null)
            => new(
                firstName ?? FirstName,
                lastName ?? LastName,
                nationality ?? Nationality
            );

        public override string ToString() => FullName;

        #endregion

        #region Private Methods

        private static string NormalizeName(string? value, string field, bool required)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                    throw new ArgumentException($"{field} is required.");
                return null!;
            }

            // Trim + collapse internal whitespace
            var trimmed = value.Trim();
            return CollapseWhitespace(trimmed);
        }

        private static string BuildFullName(string first, string? last)
        {
            var full = last is null or { Length: 0 } ? first : $"{first} {last}";
            return CollapseWhitespace(full);
        }

        private static string CollapseWhitespace(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            // Replace any sequence of whitespace with a single space
            var result = new System.Text.StringBuilder(input.Length);
            bool prevSpace = false;
            foreach (var ch in input)
            {
                if (char.IsWhiteSpace(ch))
                {
                    if (!prevSpace)
                    {
                        result.Append(' ');
                        prevSpace = true;
                    }
                }
                else
                {
                    result.Append(ch);
                    prevSpace = false;
                }
            }
            return result.ToString();
        }

        #endregion
    }
}