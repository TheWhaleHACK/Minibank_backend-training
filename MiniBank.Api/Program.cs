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

app.MapPost("/api/account/deposit", (DepositRequest request, BankService service, BankAccount account) =>
{
    bool success = service.Deposit(request.Amount, out string error);
    if (!success)
    {
        return Results.BadRequest(new
        {
            error
        });
    }
    return Results.Ok(new
    {
        account.Balance
    });
});

app.MapPost("/api/account/withdraw", (WithdrawRequest request, BankService service, BankAccount account) =>
{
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
        account.Balance
    });
});

app.MapGet("/api/account/history", (BankService service) =>
{
    var historySnapshot = service.GetHistorySnapshot();
    var result = historySnapshot.Select(op => new
    {
        type = op is DepositOperation ? "Deposit" : "Withdraw",
        amount = op.Amount,
        //date = op.Date // на будущее
    }).ToList();
    return Results.Ok(result);
});

app.Run();

public class EchoRequest
{
    public string Text { get; set; } = "";
}

public class DepositRequest
{
    public decimal Amount { get; set; }
}
public class WithdrawRequest
{
    public decimal Amount { get; set; }
}