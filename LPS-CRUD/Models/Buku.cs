using System;
using System.Collections.Generic;

namespace LPS_CRUD.Models;

public partial class Buku
{
    public int Id { get; set; }

    public string Judul { get; set; } = null!;

    public string Penulis { get; set; } = null!;

    public int JenisBukuId { get; set; }

    public DateTime TanggalRilis { get; set; }

    public int JumlahHalaman { get; set; }

    public virtual JenisBuku JenisBuku { get; set; } = null!;
}
