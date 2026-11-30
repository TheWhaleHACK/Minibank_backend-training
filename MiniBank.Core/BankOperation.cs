public abstract class BankOperation
{
    public decimal Amount { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public BankOperation(decimal amount)
    {
        Amount = amount;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public abstract string GetDescription();
}