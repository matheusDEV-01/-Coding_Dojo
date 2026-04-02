using UniversoHerois.Web.API.Models;

namespace UniversoHerois.Web.API.Interfaces;

public interface IEquipeRepository
{
    List<Equipe> Listar();
    void Cadastrar(Equipe equipe);

    void Atualizar(Guid id, Equipe equipe);

    void Deletar(Guid id);
    Equipe BuscarPorId(Guid id);
}
