namespace ExpenseTracker.Application.DTOs;

// Auth
public record RegisterDto(string FullName, string Email, string Password, decimal MonthlyBudget = 0);
public record LoginDto(string Email, string Password);
public record AuthResponseDto(string Token, string FullName, string Email, decimal MonthlyBudget);

// Expense
public record CreateExpenseDto(
    string Title,
    decimal Amount,
    string Category,
    DateTime Date,
    string? Note,
    string Recurrence = "None"
);

public record UpdateExpenseDto(
    string Title,
    decimal Amount,
    string Category,
    DateTime Date,
    string? Note,
    string Recurrence = "None"
);

public record ExpenseDto(
    Guid Id,
    string Title,
    decimal Amount,
    string Category,
    DateTime Date,
    string? Note,
    string Recurrence,
    DateTime CreatedAt
);

// Summary
public record MonthlySummaryDto(
    int Year,
    int Month,
    decimal TotalSpent,
    decimal MonthlyBudget,
    decimal Remaining,
    bool IsOverBudget,
    IEnumerable<CategorySummaryDto> ByCategory
);

public record CategorySummaryDto(string Category, decimal Total, int Count);

// Budget
public record UpdateBudgetDto(decimal MonthlyBudget);
public record UserProfileDto(Guid Id, string FullName, string Email, decimal MonthlyBudget);
