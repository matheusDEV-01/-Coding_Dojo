using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversoHerois.Web.API.DTO;
using UniversoHerois.Web.API.Interfaces;
using UniversoHerois.Web.API.Models;
using UniversoHerois.Web.API.Repository;

namespace UniversoHerois.Web.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MissaoController : ControllerBase
{
    private readonly IMissaoRepository _missaoRepository;

    public MissaoController(IMissaoRepository missaoRepository)
    {
        _missaoRepository = missaoRepository;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_missaoRepository.Listar());
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    [HttpGet("{id}")]

    public IActionResult BuscarPorId(Guid id)
    {
        try
        {
            return Ok(_missaoRepository.BuscarPorId(id));
        }
        catch (Exception erro)
        {

            return BadRequest(erro.Message);
        }
    }

    [HttpPost]
    public IActionResult Cadastrar(MissaoDTO missao)
    {
        try
        {
            var novomissao = new Missao
            {
                Nome = missao.Nome,
                Heroi = missao.Heroi,
                Equipe = missao.EquipeId
            };

            _missaoRepository.Cadastrar(novomissao);

            return StatusCode(201, novomissao);
        }
        catch (Exception error)
        {
            return BadRequest(error.Message);
        }
    }


    [HttpDelete("{id}")]
    public IActionResult Deletar(Guid id)
    {
        try
        {
            _missaoRepository.Deletar(id);
            return NoContent();  // Retorna status code 204 para indicar que a operação foi bem-sucedida, mas não há conteúdo para retornar
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
}
