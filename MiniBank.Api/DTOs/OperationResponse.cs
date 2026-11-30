namespace MiniBank.Api.DTOs;

public class OperationResponse
{
    public decimal Amount { get;  set; }
    public string Type { get;  set; } = "";
    public DateTimeOffset Date { get;  set; }
}