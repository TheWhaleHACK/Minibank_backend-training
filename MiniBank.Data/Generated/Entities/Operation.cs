using System;
using System.Collections.Generic;

namespace MiniBank.Data.Generated.Entities;

public partial class Operation
{
    public int Id { get; set; }

    public int AccountId { get; set; }

    public string Type { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Account Account { get; set; } = null!;
}
