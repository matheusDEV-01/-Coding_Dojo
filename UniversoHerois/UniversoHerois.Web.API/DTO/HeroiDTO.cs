using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UniversoHerois.Web.API.Models;

namespace UniversoHerois.Web.API.DTO;

public class HeroiDTO
{
    public string Nome { get; set; } = null!;
    public string Poder { get; set; } = null!;
    public Guid? EquipeID { get; set; }
}
