using System;
using System.Collections.Generic;

namespace iyg_backend.Models.db;

public partial class TSconceptosXcto
{
    public string SubConceptoMov { get; set; } = null!;

    public string ConceptoSubC { get; set; } = null!;

    public string TipoMov { get; set; } = null!;

    public virtual ICollection<TRepositorio> TRepositorios { get; set; } = new List<TRepositorio>();
}
