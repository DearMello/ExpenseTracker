using ExpenseTracker.Domain.Interfaces;
using ExpenseTracker.Infrastructure.Data;
using ExpenseTracker.Infrastructure.Repositories;

namespace ExpenseTracker.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _ctx;

    public IUserRepository Users { get; }
    public IExpenseRepository Expenses { get; }

    public UnitOfWork(AppDbContext ctx)
    {
        _ctx = ctx;
        Users = new UserRepository(ctx);
        Expenses = new ExpenseRepository(ctx);
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await _ctx.SaveChangesAsync(ct);
}
