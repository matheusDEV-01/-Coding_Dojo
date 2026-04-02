using Microsoft.EntityFrameworkCore;
using UniversoHerois.Web.API.BdContextUniverso;
using UniversoHerois.Web.API.Interfaces;
using UniversoHerois.Web.API.Models;

namespace UniversoHerois.Web.API.Repository;

public class EquipeRepository : IEquipeRepository
{
    private readonly UniversoContext _context;

    public EquipeRepository(UniversoContext context)
    {
        _context = context;
    }

    public void Atualizar(Guid id, Equipe equipe)
    {
        {
            var EquipeBuscado = _context.Equipes.Find(id);

            if (EquipeBuscado != null)
            {
                EquipeBuscado.Nome = equipe.Nome;
                EquipeBuscado.Base = equipe.Base;
                EquipeBuscado.Herois = equipe.Herois;
                EquipeBuscado.Missaos = equipe.Missaos;


                //O SaveChanges() detecta as mudanças na propriedade "Titulo" automaticamente
                _context.SaveChanges();
            }
        }
    }

    public Equipe BuscarPorId(Guid id)
    {
        return _context.Equipes.Find(id)!;
    }

    public void Cadastrar(Equipe equipe)
    {
        _context.Equipes.Add(equipe);
        _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var EquipeBuscado = _context.Equipes.Find(id);

        if (EquipeBuscado != null) // Verifica se o tipo de evento existe antes de tentar deletar
        {
            _context.Equipes.Remove(EquipeBuscado);
            _context.SaveChanges(); // Salva as mudanças no banco de dados
        }
    }

    public List<Equipe> Listar()
    {
        return _context.Equipes
            .Include(e => e.Herois)
            .Include(e => e.Missaos)
            .ToList();
    }
}
