namespace GLMS.Models;

// stored as int in sql - same values as part 2
public enum ContractStatus
{
    Draft = 0,
    Active = 1,
    Expired = 2,
    OnHold = 3
}

// References (accessed 4 Jun 2026):
// - enums in C#: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/enum
// - storing enums in EF (maps to int in sql): https://learn.microsoft.com/en-us/ef/core/modeling/data-types
