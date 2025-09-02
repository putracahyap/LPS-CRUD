using System;
using System.Collections.Generic;

namespace LPS_CRUD.Models;

public partial class JenisBuku
{
    public int Id { get; set; }

    public string Jenis { get; set; } = null!;

    public virtual ICollection<Buku> Bukus { get; set; } = new List<Buku>();
}
