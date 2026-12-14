using System;
using System.Collections.Generic;

namespace MiniBank.Data.Generated.Entities;

public partial class Account
{
    public int Id { get; set; }

    public string Owner { get; set; } = null!;

    public decimal Balance { get; set; }

    public virtual ICollection<Operation> Operations { get; set; } = new List<Operation>();
}
