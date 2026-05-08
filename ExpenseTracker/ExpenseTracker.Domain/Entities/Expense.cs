using ExpenseTracker.Domain.Common;
using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Domain.Entities;

public class Expense : BaseEntity
{
    public string Title { get; private set; } = default!;
    public decimal Amount { get; private set; }
    public ExpenseCategory Category { get; private set; }
    public DateTime Date { get; private set; }
    public string? Note { get; private set; }
    public RecurrenceType Recurrence { get; private set; }

    public Guid UserId { get; private set; }
    public User User { get; private set; } = default!;

    protected Expense() { }

    public Expense(string title, decimal amount, ExpenseCategory category,
        DateTime date, Guid userId, string? note = null,
        RecurrenceType recurrence = RecurrenceType.None)
    {
        Title = title;
        Amount = amount;
        Category = category;
        Date = date;
        UserId = userId;
        Note = note;
        Recurrence = recurrence;
    }

    public void Update(string title, decimal amount, ExpenseCategory category,
        DateTime date, string? note, RecurrenceType recurrence)
    {
        Title = title;
        Amount = amount;
        Category = category;
        Date = date;
        Note = note;
        Recurrence = recurrence;
        SetUpdated();
    }
}
