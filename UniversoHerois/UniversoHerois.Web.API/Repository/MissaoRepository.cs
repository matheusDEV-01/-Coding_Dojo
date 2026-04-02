using Microsoft.EntityFrameworkCore;
using UniversoHerois.Web.API.BdContextUniverso;
using UniversoHerois.Web.API.Interfaces;
using UniversoHerois.Web.API.Models;

namespace UniversoHerois.Web.API.Repository;

public class MissaoRepository : IMissaoRepository
{
    private readonly UniversoContext _context;

    public MissaoRepository(UniversoContext context)
    {
        _context = context;
    }

    public void Atualizar(Guid id, Missao missao)
    {
        {
            var MissaoBuscado = _context.Missaos.Find(id);

            if (MissaoBuscado != null)
            {
                MissaoBuscado.Nome = missao.Nome;
                MissaoBuscado.Descricao = missao.Descricao;
                MissaoBuscado.Heroi = missao.Heroi;
                MissaoBuscado.Nome = missao.Nome;
                MissaoBuscado.Equipe = missao.Equipe;
               
                //O SaveChanges() detecta as mudanças na propriedade "Titulo" automaticamente
                _context.SaveChanges();
            }
        }
    }

    public Missao BuscarPorId(Guid id)
    {
         return _context.Missaos.Find(id)!;
    }

    public void Cadastrar(Missao missao)
    {
         _context.Missaos.Add(missao);
        _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var MissaoBuscado = _context.Missaos.Find(id);

        if (MissaoBuscado != null) // Verifica se o tipo de evento existe antes de tentar deletar
        {
            _context.Missaos.Remove(MissaoBuscado);
            _context.SaveChanges(); // Salva as mudanças no banco de dados
        }
    }


    public List<Missao> Listar()
    {
        return _context.Missaos.Include(e => e.EquipeNavigation)
         .Include(e => e.EquipeNavigation).ToList();
    }
}
