using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UniversoHerois.Web.API.Models;

[Table("Heroi")]
public partial class Heroi
{
    [Key]
    public Guid HeroiId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Poder { get; set; } = null!;

    public Guid? Equipe { get; set; }

    [ForeignKey("Equipe")]
    [InverseProperty("Herois")]
    public virtual Equipe? EquipeNavigation { get; set; }

    [InverseProperty("HeroiNavigation")]
    public virtual ICollection<Missao> Missaos { get; set; } = new List<Missao>();
}
