using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using UniversoHerois.Web.API.Models;

namespace UniversoHerois.Web.API.DTO;

public class MissaoDTO
{
    public string Nome { get; set; } = null!;

    public string Descricao { get; set; } = null!;

    public Guid? Heroi { get; set; }

    public Guid? EquipeId { get; set; }

}
