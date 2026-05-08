using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;
using ExpenseTracker.Domain.Interfaces;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _ctx;
    public UserRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _ctx.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await _ctx.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task AddAsync(User user, CancellationToken ct = default)
        => await _ctx.Users.AddAsync(user, ct);

    public void Update(User user) => _ctx.Users.Update(user);
}

public class ExpenseRepository : IExpenseRepository
{
    private readonly AppDbContext _ctx;
    public ExpenseRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _ctx.Expenses.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IEnumerable<Expense>> GetByUserAsync(Guid userId, CancellationToken ct = default)
        => await _ctx.Expenses
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.Date)
            .ToListAsync(ct);

    public async Task<IEnumerable<Expense>> GetByUserAndMonthAsync(Guid userId, int year, int month, CancellationToken ct = default)
        => await _ctx.Expenses
            .Where(e => e.UserId == userId && e.Date.Year == year && e.Date.Month == month)
            .OrderByDescending(e => e.Date)
            .ToListAsync(ct);

    public async Task<IEnumerable<Expense>> GetByUserAndCategoryAsync(Guid userId, ExpenseCategory category, CancellationToken ct = default)
        => await _ctx.Expenses
            .Where(e => e.UserId == userId && e.Category == category)
            .OrderByDescending(e => e.Date)
            .ToListAsync(ct);

    public async Task<decimal> GetTotalByUserAndMonthAsync(Guid userId, int year, int month, CancellationToken ct = default)
        => await _ctx.Expenses
            .Where(e => e.UserId == userId && e.Date.Year == year && e.Date.Month == month)
            .SumAsync(e => e.Amount, ct);

    public async Task AddAsync(Expense expense, CancellationToken ct = default)
        => await _ctx.Expenses.AddAsync(expense, ct);

    public void Update(Expense expense) => _ctx.Expenses.Update(expense);
    public void Delete(Expense expense) => _ctx.Expenses.Remove(expense);
}
