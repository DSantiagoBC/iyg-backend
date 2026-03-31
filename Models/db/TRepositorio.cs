using System;
using System.Collections.Generic;

namespace iyg_backend.Models.db;

public partial class TRepositorio
{
    public int IdRepositorio { get; set; }

    public int UserId { get; set; }

    public string? TipoMov { get; set; }

    public DateOnly? FechaMov { get; set; }

    public string? IdTercero { get; set; }

    public string? DetalleMov { get; set; }

    public string? SubConceptoMov { get; set; }

    public decimal? ValorMov { get; set; }

    public string? TipoMovRoE { get; set; }

    public decimal? ImpuestoPrcMov { get; set; }

    public string? PeriodicidadMov { get; set; }

    public virtual TTercero? IdTerceroNavigation { get; set; }

    public virtual TSconceptosXcto? SubConceptoMovNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
