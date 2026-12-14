namespace MiniBank.Data.Entities;

public class AccountEntity
{
    public int Id { get; set; }
    public string Owner { get; set; } = string.Empty;
    public decimal Balance { get; set; }

    public uint Version { get; set; }
    public List<OperationEntity> Operations { get; set; } = new();

    public bool IsActive { get; set; } = true;
}
