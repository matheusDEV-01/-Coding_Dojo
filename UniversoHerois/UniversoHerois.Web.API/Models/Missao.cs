using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace UniversoHerois.Web.API.Models;

[Table("Missao")]
public partial class Missao
{
    [Key]
    public Guid Id { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string Descricao { get; set; } = null!;

    public Guid? Heroi { get; set; }

    public Guid? Equipe { get; set; }

    [ForeignKey("Equipe")]
    [InverseProperty("Missaos")]
    public virtual Equipe? EquipeNavigation { get; set; }

    [ForeignKey("Heroi")]
    [InverseProperty("Missaos")]
    public virtual Heroi? HeroiNavigation { get; set; }
}
