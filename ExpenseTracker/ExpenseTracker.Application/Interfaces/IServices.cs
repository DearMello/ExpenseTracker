using ExpenseTracker.Application.DTOs;

namespace ExpenseTracker.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct = default);
    Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default);
}

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDto>> GetAllAsync(Guid userId, CancellationToken ct = default);
    Task<IEnumerable<ExpenseDto>> GetByMonthAsync(Guid userId, int year, int month, CancellationToken ct = default);
    Task<IEnumerable<ExpenseDto>> GetByCategoryAsync(Guid userId, string category, CancellationToken ct = default);
    Task<ExpenseDto?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<ExpenseDto> CreateAsync(CreateExpenseDto dto, Guid userId, CancellationToken ct = default);
    Task<ExpenseDto> UpdateAsync(Guid id, UpdateExpenseDto dto, Guid userId, CancellationToken ct = default);
    Task DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<MonthlySummaryDto> GetMonthlySummaryAsync(Guid userId, int year, int month, CancellationToken ct = default);
}

public interface IUserService
{
    Task<UserProfileDto?> GetProfileAsync(Guid userId, CancellationToken ct = default);
    Task<UserProfileDto> UpdateBudgetAsync(Guid userId, UpdateBudgetDto dto, CancellationToken ct = default);
}

public interface IJwtService
{
    string GenerateToken(Guid userId, string email, string fullName);
}
