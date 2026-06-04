namespace GLMS.Models;

public enum ServiceRequestStatus
{
    Draft = 0,
    Submitted = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4
}

// same enum values as mvc project - workflow service in part 2 uses these
// References (accessed 4 Jun 2026):
// - enum design in .NET: https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/enum
