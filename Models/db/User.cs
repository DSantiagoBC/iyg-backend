using System;
using System.Collections.Generic;

namespace iyg_backend.Models.db;

public partial class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public byte[] Password { get; set; } = null!;

    public virtual ICollection<TRepositorio> TRepositorios { get; set; } = new List<TRepositorio>();
}
