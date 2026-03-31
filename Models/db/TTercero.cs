using System;
using System.Collections.Generic;

namespace iyg_backend.Models.db;

public partial class TTercero
{
    public string IdTercero { get; set; } = null!;

    public string NomTercero { get; set; } = null!;

    public string? AuxTxtTrcro { get; set; }

    public decimal? AuxValorTrcro { get; set; }

    public string IndustriaTercero { get; set; } = null!;

    public virtual ICollection<TRepositorio> TRepositorios { get; set; } = new List<TRepositorio>();
}
