using Microsoft.EntityFrameworkCore;
using UniversoHerois.Web.API.BdContextUniverso;
using UniversoHerois.Web.API.Interfaces;
using UniversoHerois.Web.API.Models;

namespace UniversoHerois.Web.API.Repository;

public class HeroiRepository : IHeroiRepository
{
    private readonly UniversoContext _context;

    public HeroiRepository(UniversoContext context)
    {
        _context = context;
    }

    public void Atualizar(Guid id, Heroi heroi)
    {
        {
            var HeroiBuscado = _context.Herois.Find(id);

            if (HeroiBuscado != null)
            {
                HeroiBuscado.Nome = heroi.Nome;
                HeroiBuscado.Poder = heroi.Poder;
                HeroiBuscado.Equipe = heroi.Equipe;
                

                //O SaveChanges() detecta as mudanças na propriedade "Titulo" automaticamente
                _context.SaveChanges();
            }
        }
    }

    public Heroi BuscarPorId(Guid id)
    {
        return _context.Herois.Find(id)!;
    }

    public void Cadastrar(Heroi heroi)
    {
        _context.Herois.Add(heroi);
        _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var HeroiBuscado = _context.Herois.Find(id);

        if (HeroiBuscado != null) // Verifica se o tipo de evento existe antes de tentar deletar
        {
            _context.Herois.Remove(HeroiBuscado);
            _context.SaveChanges(); // Salva as mudanças no banco de dados
        }
    }

    public List<Heroi> Listar()
    {
        return _context.Herois
            .Include(h => h.Equipe)
            .ToList();
    }
}
