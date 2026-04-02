using UniversoHerois.Web.API.Models;

namespace UniversoHerois.Web.API.Interfaces;

public interface IHeroiRepository
{
    List<Heroi> Listar();
    void Cadastrar(Heroi heroi);

    void Atualizar(Guid id, Heroi heroi);

    void Deletar(Guid id);
    Heroi BuscarPorId(Guid id);
}
