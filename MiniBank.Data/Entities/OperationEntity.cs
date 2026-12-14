namespace MiniBank.Data.Entities;

public class OperationEntity
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public string Type { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public AccountEntity Account { get; set; } = null!;

}
