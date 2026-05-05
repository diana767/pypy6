using System;
using System.Collections.Generic;

namespace Day6ForRub1.Models;

public partial class Postavshik
{
    public int IdPost { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
