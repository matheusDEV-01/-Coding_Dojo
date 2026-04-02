using UniversoHerois.Web.API.Models;

namespace UniversoHerois.Web.API.Interfaces;

public interface IMissaoRepository
{
    List<Missao> Listar();
    void Cadastrar(Missao missao);

    void Atualizar(Guid id, Missao missao);

    void Deletar(Guid id);
    Missao BuscarPorId(Guid id);
}
