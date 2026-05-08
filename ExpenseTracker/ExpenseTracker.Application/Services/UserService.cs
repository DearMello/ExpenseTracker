using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Domain.Interfaces;

namespace ExpenseTracker.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;

    public UserService(IUnitOfWork uow) => _uow = uow;

    public async Task<UserProfileDto?> GetProfileAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(userId, ct);
        return user is null ? null : new UserProfileDto(user.Id, user.FullName, user.Email, user.MonthlyBudget);
    }

    public async Task<UserProfileDto> UpdateBudgetAsync(Guid userId, UpdateBudgetDto dto, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(userId, ct)
            ?? throw new KeyNotFoundException("User not found.");

        user.UpdateBudget(dto.MonthlyBudget);
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);

        return new UserProfileDto(user.Id, user.FullName, user.Email, user.MonthlyBudget);
    }
}
