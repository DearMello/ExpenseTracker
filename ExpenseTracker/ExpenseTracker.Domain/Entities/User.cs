using ExpenseTracker.Domain.Common;

namespace ExpenseTracker.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public decimal MonthlyBudget { get; private set; }

    public ICollection<Expense> Expenses { get; private set; } = new List<Expense>();

    protected User() { }

    public User(string fullName, string email, string passwordHash, decimal monthlyBudget = 0)
    {
        FullName = fullName;
        Email = email;
        PasswordHash = passwordHash;
        MonthlyBudget = monthlyBudget;
    }

    public void UpdateBudget(decimal budget)
    {
        MonthlyBudget = budget;
        SetUpdated();
    }

    public void UpdateProfile(string fullName)
    {
        FullName = fullName;
        SetUpdated();
    }
}
