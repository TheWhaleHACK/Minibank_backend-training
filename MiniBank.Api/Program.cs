using MiniBank.Api.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(
    new BankAccount("Alex", 5000m)
);

builder.Services.AddSingleton<INotification, SmsNotification>();

builder.Services.AddSingleton<BankService>();

var app = builder.Build();

app.MapGet("/api/account/balance", (BankAccount account) =>
{
    return Results.Ok(new
    {
        owner = account.Owner,
        balance = account.Balance
    });
});

app.MapPost("/api/echo", (EchoRequest request) =>
{
    return Results.Ok(new
    {
        received = request.Text
    });
});

app.MapPost("/api/accounts/{id:int}/deposit", (int id, DepositRequest request, BankService service, BankAccount account) =>
{
    if (id != 1)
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
    bool success = service.Deposit(request.Amount.Value, out string error);
    if (!success)
    {
        return Results.BadRequest(new
        {
            error
        });
    }
    return Results.Ok(new
    {
        id,
        account.Balance

    });
});

app.MapPost("/api/accounts/{id:int}/withdraw", (int id, WithdrawRequest request, BankService service, BankAccount account) =>
{
    if (id != 1)
    {
        return Results.NotFound(new
        {
            error = "Счёт не найден"
        });
    }
    bool success = service.Withdraw(request.Amount, out string error);
    if (!success)
    {
        return Results.BadRequest(new
        {
            error
        });
    }
    return Results.Ok(new
    {
        id,
        account.Balance
    });
});


app.MapGet("/api/account/history", (BankService service, decimal? minAmount) =>
{
    var historySnapshot = service.GetHistorySnapshot();
    //Если minAmount == null — пропускаем все операции.
    //Иначе пропускаем только операции, сумма которых не меньше minAmount.
    var result = historySnapshot
        .Where(op => minAmount == null || op.Amount >= minAmount.Value)
        .Select(op => new OperationResponse
        {
            Type = op is DepositOperation ? "Deposit" : "Withdraw",
            Amount = op.Amount,
            Date = op.CreatedAt
        })
        .ToList();

    return Results.Ok(result);
});

app.MapGet("/api/accounts/{id:int}", (int id, BankAccount account) =>
{
    // Твоя реализация
    if (id != 1)
    {
        return Results.NotFound(new
        {
            error = "Счёт не найден"
        });
    }
    return Results.Ok(new
    {
        id,
        owner = account.Owner,
        balance = account.Balance
    });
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