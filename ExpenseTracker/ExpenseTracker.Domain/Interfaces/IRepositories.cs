using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    void Update(User user);
}

public interface IExpenseRepository
{
    Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Expense>> GetByUserAsync(Guid userId, CancellationToken ct = default);
    Task<IEnumerable<Expense>> GetByUserAndMonthAsync(Guid userId, int year, int month, CancellationToken ct = default);
    Task<IEnumerable<Expense>> GetByUserAndCategoryAsync(Guid userId, ExpenseCategory category, CancellationToken ct = default);
    Task<decimal> GetTotalByUserAndMonthAsync(Guid userId, int year, int month, CancellationToken ct = default);
    Task AddAsync(Expense expense, CancellationToken ct = default);
    void Update(Expense expense);
    void Delete(Expense expense);
}

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IExpenseRepository Expenses { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
