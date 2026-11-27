using System.Text;
public class BankService
{
    private readonly BankAccount account;
    private readonly INotification notification;
    private readonly object _historyLock = new object();

    private decimal _remainingLimit = 10000m;
    private readonly object _withdrawLock = new();
    private readonly List<BankOperation> history = new List<BankOperation>();
    private readonly SemaphoreSlim _historySemaphore = new SemaphoreSlim(1, 1);

    public BankService(BankAccount account, INotification notification)
    {
        this.account = account;
        this.notification = notification;
    }
    public bool Deposit(decimal amount, out string error)
    {
        if (amount <= 0)
        {
            error = "Некорректная сумма";
            notification.Send($"Ошибка пополнения: {error}");
            return false;
        }

        bool result = account.Deposit(amount);

        if (!result)
        {
            error = "Некорректная сумма";
            notification.Send($"Ошибка снятия: {error}");
            return false;
        }

        lock (_historyLock)
        {
            history.Add(new DepositOperation(amount));
        }

        notification.Send(
            $"Счёт пополнен на {amount} руб. " +
            $"Текущий баланс: {account.Balance} руб."
        );

        error = "";
        return true;
    }

    public bool Withdraw(
        decimal amount,
        ref decimal remainingLimit,
        out string error)
    {
        if (amount <= 0)
        {
            error = "Некорректная сумма";
            notification.Send($"Ошибка снятия: {error}");
            return false;
        }

        if (amount > remainingLimit)
        {
            error = "Превышен лимит снятия";
            notification.Send($"Ошибка снятия: {error}");
            return false;
        }

        bool result = account.Withdraw(amount);

        if (!result)
        {
            error = "Недостаточно денег на счёте";
            notification.Send($"Ошибка снятия: {error}");
            return false;
        }

        remainingLimit -= amount;
        lock (_historyLock)
        {
            history.Add(new WithdrawOperation(amount));
        }

        error = "";

        notification.Send(
            $"Со счёта снято {amount} руб. " +
            $"Текущий баланс: {account.Balance} руб."
        );

        return true;
    }

    public bool Withdraw(decimal amount, out string error)
    {
        lock (_withdrawLock)
        {
            return Withdraw(amount, ref _remainingLimit, out error);
        }
    }

    public decimal GetTotalDeposits()
    {
        // определяет что именно депозит операция, прошли на 2 неделе
        lock (_historyLock)
        {
            return history
                .Where(operation => operation is DepositOperation)
                .Sum(t => t.Amount);
        }
    }

    public decimal GetTotalWithdraws()
    {
        lock (_historyLock)
        {
            // определяет что именно депозит операция, прошли на 2 неделе
            return history
                .Where(operation => operation is WithdrawOperation)
                .Sum(t => t.Amount);
        }
    }

    public decimal GetBalanceChange()
    {
        lock (_historyLock)
        {
            // Можно по модулю, если не надо знать: ушли ли мы в минус например за месяц или нет
            return GetTotalDeposits() - GetTotalWithdraws();
        }
    }

    public decimal GetAverageDeposit()
    {
        // Среднее арифметическое число пополнения
        lock (_historyLock)
        {
            var deposits = history
                .Where(operation => operation is DepositOperation);

            if (!deposits.Any())
                return 0m;

            return deposits.Average(operation => operation.Amount);
        }
    }

    // По факту они оба одинаковые, просто разными способами. Второй более дешевый, меньше памяти занимает
    public void PrintHistory()
    {
        lock (_historyLock)
        {
            foreach (BankOperation operation in history)
            {
                Console.WriteLine(operation.GetDescription());
            }
        }
    }
    public string GetHistoryReport()
    {
        StringBuilder report = new StringBuilder();
        report.AppendLine("История операций:");

        lock (_historyLock)
        {
            if (history.Count == 0)
                report.AppendLine("Операций пока нет");
            else
            {
                foreach (BankOperation operation in history)
                {
                    report.AppendLine(operation.GetDescription());
                }
            }
        }
        return report.ToString();
    }

    public static string GetAccountOwner(BankAccount? account)
    {
        // Твоя реализация
        return account?.Owner ?? "Счёт не найден";
    }

    public void SaveHistoryToFile(string path)
    {
        // Твоя реализация
        using (StreamWriter writer = new StreamWriter(path)) // new нужен: если есть такой файл - то просто перезаписывает его
        {
            writer.WriteLine(GetHistoryReport());
        }
    }

    public async Task SaveHistoryToFileAsync(string path)
    {
        // Твоя реализация
        await _historySemaphore.WaitAsync();
        try
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                await writer.WriteAsync(GetHistoryReport());
            }
        }
        finally
        {
            _historySemaphore.Release();
        }
    }

    // Возвращает копию истории операций, чтобы избежать проблем с многопоточностью
    // snapshot - это снимок, копия состояния на данный момент времени
    public List<BankOperation> GetHistorySnapshot()
    {
        lock (_historyLock)
        {
            return history.ToList();
        }
    }
}

