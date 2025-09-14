
using System.Text.RegularExpressions;

namespace FocaAi.Domain.SharedContext.ValueObjects.Documents;

public sealed record Cpf : ValueObject
{
    #region Constructors
        
    private Cpf() { }
        
    private Cpf(string value)
    {
        Value = Normalize(value);
        if (!IsValid(Value))
            throw new ArgumentException("CPF inválido.", nameof(value));
    }
        
    #endregion
        
    #region Factories
        
    public static Cpf Create(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("CPF é obrigatório.", nameof(input));
        return new Cpf(input);
    }
        
    public static implicit operator string(Cpf cpf) => cpf.Value;
    public static implicit operator Cpf(string raw) => Create(raw);
        
    #endregion
        
    #region Properties
        
    public string Value { get; }
        
    #endregion
        
    #region Public Methods
        
    public Cpf Update(string newValue) => Create(newValue);
        
    public override string ToString() => Value;
        
    #endregion
        
    #region Validation
        
    private static string Normalize(string input)
        => new string(input.Where(char.IsDigit).ToArray());
        
    private static bool IsValid(string cpf)
    {
        if (cpf.Length != 11 || !Regex.IsMatch(cpf, @"^\d{11}$"))
            return false;
        
        if (Regex.IsMatch(cpf, @"^(\d)\1{10}$"))
            return false;
        
        int[] numbers = cpf.Select(c => c - '0').ToArray();
        
        // First digit
        int sum = 0;
        for (int i = 0, weight = 10; i < 9; i++, weight--)
            sum += numbers[i] * weight;
        int digit1 = 11 - (sum % 11);
        if (digit1 >= 10) digit1 = 0;
        if (numbers[9] != digit1) return false;
        
        // Second digit
        sum = 0;
        for (int i = 0, weight = 11; i < 10; i++, weight--)
            sum += numbers[i] * weight;
        int digit2 = 11 - (sum % 11);
        if (digit2 >= 10) digit2 = 0;
        if (numbers[10] != digit2) return false;
        
        return true;
    }
        
    #endregion
}