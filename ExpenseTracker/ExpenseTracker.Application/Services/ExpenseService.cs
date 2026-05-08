using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;
using ExpenseTracker.Domain.Interfaces;

namespace ExpenseTracker.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IUnitOfWork _uow;

    public ExpenseService(IUnitOfWork uow) => _uow = uow;

    public async Task<IEnumerable<ExpenseDto>> GetAllAsync(Guid userId, CancellationToken ct = default)
    {
        var expenses = await _uow.Expenses.GetByUserAsync(userId, ct);
        return expenses.Select(MapToDto);
    }

    public async Task<IEnumerable<ExpenseDto>> GetByMonthAsync(Guid userId, int year, int month, CancellationToken ct = default)
    {
        var expenses = await _uow.Expenses.GetByUserAndMonthAsync(userId, year, month, ct);
        return expenses.Select(MapToDto);
    }

    public async Task<IEnumerable<ExpenseDto>> GetByCategoryAsync(Guid userId, string category, CancellationToken ct = default)
    {
        if (!Enum.TryParse<ExpenseCategory>(category, true, out var cat))
            throw new InvalidOperationException($"Invalid category: {category}");

        var expenses = await _uow.Expenses.GetByUserAndCategoryAsync(userId, cat, ct);
        return expenses.Select(MapToDto);
    }

    public async Task<ExpenseDto?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var expense = await _uow.Expenses.GetByIdAsync(id, ct);
        if (expense is null || expense.UserId != userId) return null;
        return MapToDto(expense);
    }

    public async Task<ExpenseDto> CreateAsync(CreateExpenseDto dto, Guid userId, CancellationToken ct = default)
    {
        if (!Enum.TryParse<ExpenseCategory>(dto.Category, true, out var category))
            throw new InvalidOperationException($"Invalid category: {dto.Category}");

        if (!Enum.TryParse<RecurrenceType>(dto.Recurrence, true, out var recurrence))
            throw new InvalidOperationException($"Invalid recurrence: {dto.Recurrence}");

        var expense = new Expense(dto.Title, dto.Amount, category, dto.Date, userId, dto.Note, recurrence);
        await _uow.Expenses.AddAsync(expense, ct);
        await _uow.SaveChangesAsync(ct);

        var created = await _uow.Expenses.GetByIdAsync(expense.Id, ct);
        return MapToDto(created!);
    }

    public async Task<ExpenseDto> UpdateAsync(Guid id, UpdateExpenseDto dto, Guid userId, CancellationToken ct = default)
    {
        var expense = await _uow.Expenses.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Expense {id} not found.");

        if (expense.UserId != userId)
            throw new UnauthorizedAccessException("You can only update your own expenses.");

        if (!Enum.TryParse<ExpenseCategory>(dto.Category, true, out var category))
            throw new InvalidOperationException($"Invalid category: {dto.Category}");

        if (!Enum.TryParse<RecurrenceType>(dto.Recurrence, true, out var recurrence))
            throw new InvalidOperationException($"Invalid recurrence: {dto.Recurrence}");

        expense.Update(dto.Title, dto.Amount, category, dto.Date, dto.Note, recurrence);
        _uow.Expenses.Update(expense);
        await _uow.SaveChangesAsync(ct);

        var updated = await _uow.Expenses.GetByIdAsync(id, ct);
        return MapToDto(updated!);
    }

    public async Task DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var expense = await _uow.Expenses.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Expense {id} not found.");

        if (expense.UserId != userId)
            throw new UnauthorizedAccessException("You can only delete your own expenses.");

        _uow.Expenses.Delete(expense);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<MonthlySummaryDto> GetMonthlySummaryAsync(Guid userId, int year, int month, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(userId, ct)
            ?? throw new KeyNotFoundException("User not found.");

        var expenses = (await _uow.Expenses.GetByUserAndMonthAsync(userId, year, month, ct)).ToList();
        var total = expenses.Sum(e => e.Amount);
        var remaining = user.MonthlyBudget - total;

        var byCategory = expenses
            .GroupBy(e => e.Category)
            .Select(g => new CategorySummaryDto(g.Key.ToString(), g.Sum(e => e.Amount), g.Count()))
            .OrderByDescending(x => x.Total)
            .ToList();

        return new MonthlySummaryDto(
            year, month, total,
            user.MonthlyBudget, remaining,
            total > user.MonthlyBudget,
            byCategory
        );
    }

    private static ExpenseDto MapToDto(Expense e) => new(
        e.Id, e.Title, e.Amount,
        e.Category.ToString(), e.Date,
        e.Note, e.Recurrence.ToString(),
        e.CreatedAt
    );
}
