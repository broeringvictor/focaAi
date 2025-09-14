using System;
        using System.ComponentModel.DataAnnotations;
        using System.Linq;
        using FocaAi.Domain.SharedContext.Enums;
        
        namespace FocaAi.Domain.SharedContext.ValueObjects.Documents;
        
        public sealed record Address : ValueObject
        {
            #region Constructors
        
            private Address() { }
        
            private Address(
                string street,
                string city,
                BrazilianStates state,
                string number,
                string zipCode,
                string? complement)
            {
                Street = NormalizeText(street, nameof(Street));
                City = NormalizeText(city, nameof(City));
                State = state;
                Number = NormalizeText(number, nameof(Number));
                ZipCode = NormalizeZipCode(zipCode);
                Complement = NormalizeText(complement, nameof(Complement), false);
            }
        
            #endregion
        
            #region Factories
        
            public static Address Create(
                string street,
                string city,
                BrazilianStates state,
                string number,
                string zipCode,
                string? complement = null)
                => new(street, city, state, number, zipCode, complement);
        
            #endregion
        
            #region Properties
        
            [Required]
            [MaxLength(72)]
            public string Street { get; }
        
            [Required]
            [MaxLength(60)]
            public string City { get; }
        
            [Required]
            public BrazilianStates State { get; }
        
            [Required]
            [MaxLength(10)]
            public string Number { get; }
        
            [MaxLength(30)]
            public string? Complement { get; }
        
            [Required]
            [RegularExpression(@"^\d{8}$", ErrorMessage = "ZipCode must have 8 digits.")]
            public string ZipCode { get; }
        
            #endregion
        
            #region Public Methods
        
            public Address Update(
                string? street = null,
                string? city = null,
                BrazilianStates? state = null,
                string? number = null,
                string? zipCode = null,
                string? complement = null)
                => new(
                    street ?? Street,
                    city ?? City,
                    state ?? State,
                    number ?? Number,
                    zipCode ?? ZipCode,
                    complement ?? Complement
                );
        
            public override string ToString()
                => $"{Street}, {Number} - {City}/{State}, {ZipCode}{(string.IsNullOrWhiteSpace(Complement) ? "" : $" - {Complement}")}";
        
            #endregion
        
            #region Normalization & Validation
        
            private static string NormalizeText(string? value, string field, bool required = true)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    if (required)
                        throw new ArgumentException($"{field} is required.");
                    return null!;
                }
                return value.Trim().ToUpperInvariant();
            }
        
            private static string NormalizeZipCode(string zipCode)
            {
                if (string.IsNullOrWhiteSpace(zipCode))
                    throw new ArgumentException("ZipCode is required.");
                var digits = new string(zipCode.Where(char.IsDigit).ToArray());
                if (digits.Length != 8)
                    throw new ArgumentException("ZipCode must have 8 digits.");
                return digits;
            }
        
            #endregion
        }