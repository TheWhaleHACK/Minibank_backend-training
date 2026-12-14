using MiniBank.Api.DTOs;
using Microsoft.EntityFrameworkCore;
using MiniBank.Data;
using MiniBank.Data.Entities;

var builder = WebApplication.CreateBuilder(args);

var MiniBankDatabase = builder.Configuration
    .GetConnectionString("MiniBankDatabase") ?? throw new InvalidOperationException(
        "Connection string not found");

builder.Services.AddDbContext<BankDbContext>(options =>
{
    options.UseNpgsql(MiniBankDatabase);
});

var app = builder.Build();


app.MapPost("/api/echo", (EchoRequest request) =>
{
    return Results.Ok(new
    {
        received = request.Text
    });
});

app.MapPost("/api/accounts/{id:int}/deposit", async (int id, DepositRequest request, BankDbContext db) =>
{
    var account = await db.Accounts.FirstOrDefaultAsync(p => p.Id == id);
    if (account == null)
    {
        return Results.NotFound(new
        {
            error = "Счёт не найден"
        });
    }
    if (request.Amount == null)
    {
        return Results.BadRequest(new
        {
            error = "Необходимо указать сумму пополнения"
        });
    }
    if (request.Amount <= 0)
    {
        return Results.BadRequest(new
        {
            error = "Необходимо указать сумму пополнения больше нуля"
        });
    }
    account.Balance += request.Amount.Value;
    OperationEntity operation = new OperationEntity
    {
        AccountId = account.Id,
        Type = "Deposit",
        Amount = request.Amount.Value,
        CreatedAt = DateTimeOffset.UtcNow
    };
    db.Operations.Add(operation);
    //await Task.Delay(5000); // Временно для тестирования

    try
    {
        await db.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        return Results.Conflict(new
        {
            error = "Состояние счёта изменилось. Повторите операцию"
        });
    }
    return Results.Ok(new
    {
        id,
        account.Balance
    });
});


app.MapPost("/api/accounts/{id:int}/withdraw", async (int id, WithdrawRequest request, BankDbContext db) =>
{
    var account = await db.Accounts.FirstOrDefaultAsync(p => p.Id == id);
    if (account == null)
    {
        return Results.NotFound(new
        {
            error = "Счёт не найден"
        });
    }

    if (request.Amount <= 0)
    {
        return Results.BadRequest(new
        {
            error = "Необходимо указать сумму снятия больше нуля"
        });
    }
    if (account.Balance < request.Amount)
    {
        return Results.BadRequest(new
        {
            error = "Недостаточно средств на счёте"
        });
    }
    account.Balance -= request.Amount;
    OperationEntity operation = new OperationEntity
    {
        AccountId = account.Id,
        Type = "Withdraw",
        Amount = request.Amount,
        CreatedAt = DateTimeOffset.UtcNow
    };
    db.Operations.Add(operation);
    try
    {
        await db.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        return Results.Conflict(new
        {
            error = "Состояние счёта изменилось. Повторите операцию"
        });
    }
    return Results.Ok(new
    {
        id,
        account.Balance
    });
});


app.MapGet("/api/accounts/{id:int}/details", async (int id, BankDbContext db) =>
{
    var account = await db.Accounts
        .AsNoTracking()
        .Include(a => a.Operations)
        .FirstOrDefaultAsync(p => p.Id == id);
    if (account == null)
    {
        return Results.NotFound(new
        {
            error = "Счёт не найден"
        });
    }
    return Results.Ok(new
    {
        account.Id,
        account.Owner,
        account.Balance,
        Operations = account.Operations.OrderByDescending(op => op.Id).Select(op => new OperationResponse
        {
            Type = op.Type,
            Amount = op.Amount,
            Date = op.CreatedAt
        }).ToList()
    });
});

app.MapGet("/api/accounts/{id:int}/history", async (int id, BankDbContext db) =>
{
    var accountExists = await db.Accounts.AnyAsync(p => p.Id == id);
    if (!accountExists)
    {
        return Results.NotFound(new
        {
            error = "Счёт не найден"
        });
    }
    var operations = await db.Operations
        .Where(op => op.AccountId == id)
        .OrderByDescending(o => o.Id)
        .Select(op => new OperationResponse
        {
            Type = op.Type,
            Amount = op.Amount,
            Date = op.CreatedAt
        })
        .ToListAsync();
    return Results.Ok(operations);
});

// ГЕТ запрос на получение информации о счёте по его идентификатору
app.MapGet("/api/accounts/{id:int}", async (int id, BankDbContext db) =>
{
    // Твоя реализация
    var accounts = await db.Accounts
    .AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
    if (accounts == null)
    {
        return Results.NotFound(new
        {
            error = "Счёт не найден"
        });
    }
    return Results.Ok(accounts);
});

app.MapGet("/api/accounts/", async (
    decimal? minBalance,
    decimal? maxBalance,
    BankDbContext db) =>
{
    IQueryable<AccountEntity> query = db.Accounts
    .AsNoTracking();

    if (minBalance.HasValue)
    {
        query = query.Where(p => p.Balance >= minBalance.Value);
    }
    if (maxBalance.HasValue)
    {
        query = query.Where(p => p.Balance <= maxBalance.Value);
    }
    var accounts = await query
    .Select(a => new
    {
        a.Id,
        a.Owner,
        a.Balance,
        OperationsCount = a.Operations.Count()
    })
    .OrderBy(a => a.Id)
    .ToListAsync();
    return Results.Ok(accounts);
});

app.Run();

public class EchoRequest
{
    public string Text { get; set; } = "";
}

public class DepositRequest
{
    public decimal? Amount { get; set; }
}
public class WithdrawRequest
{
    public decimal Amount { get; set; }
}