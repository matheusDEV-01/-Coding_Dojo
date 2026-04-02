using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UniversoHerois.Web.API.Models;

[Table("Equipe")]
public partial class Equipe
{
    [Key]
    public Guid EquipeId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Base { get; set; } = null!;

    [InverseProperty("EquipeNavigation")]
    public virtual ICollection<Heroi> Herois { get; set; } = new List<Heroi>();

    [InverseProperty("EquipeNavigation")]
    public virtual ICollection<Missao> Missaos { get; set; } = new List<Missao>();
}
