using System.Security.Claims;
using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService) => _expenseService = expenseService;

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _expenseService.GetAllAsync(CurrentUserId, ct));

    [HttpGet("month/{year:int}/{month:int}")]
    public async Task<IActionResult> GetByMonth(int year, int month, CancellationToken ct)
        => Ok(await _expenseService.GetByMonthAsync(CurrentUserId, year, month, ct));

    [HttpGet("category/{category}")]
    public async Task<IActionResult> GetByCategory(string category, CancellationToken ct)
        => Ok(await _expenseService.GetByCategoryAsync(CurrentUserId, category, ct));

    [HttpGet("summary/{year:int}/{month:int}")]
    public async Task<IActionResult> GetSummary(int year, int month, CancellationToken ct)
        => Ok(await _expenseService.GetMonthlySummaryAsync(CurrentUserId, year, month, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var expense = await _expenseService.GetByIdAsync(id, CurrentUserId, ct);
        return expense is null ? NotFound() : Ok(expense);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateExpenseDto dto, CancellationToken ct)
    {
        var created = await _expenseService.CreateAsync(dto, CurrentUserId, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateExpenseDto dto, CancellationToken ct)
        => Ok(await _expenseService.UpdateAsync(id, dto, CurrentUserId, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _expenseService.DeleteAsync(id, CurrentUserId, ct);
        return NoContent();
    }
}
