public class BankAccount
{
    public string Owner { get; set; }
    public decimal Balance { get; private set; }
    private readonly object _balanceLock = new object();

    public BankAccount(string name, decimal balance)
    {
        Owner = name;
        Balance = balance >= 0 ? balance : 0;
    }

    public bool Deposit(decimal amount)
    {
        lock (_balanceLock)
        {
            if (amount <= 0)
                return false;

            Balance += amount;
            return true;
        }
    }

    public bool Withdraw(decimal amount)
    {
        // lock это защита от асинхронности(2 человека пытаются снять деньги одновреремнно)
        lock (_balanceLock)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            else return false;
        }
    }
}