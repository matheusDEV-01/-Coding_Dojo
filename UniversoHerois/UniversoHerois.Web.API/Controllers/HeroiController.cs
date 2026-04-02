using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversoHerois.Web.API.DTO;
using UniversoHerois.Web.API.Interfaces;
using UniversoHerois.Web.API.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UniversoHerois.Web.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HeroiController : ControllerBase
{
    private readonly IHeroiRepository _heroiRepository;

    public HeroiController(IHeroiRepository heroiRepository)
    {
        _heroiRepository = heroiRepository;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_heroiRepository.Listar());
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
            return Ok(_heroiRepository.BuscarPorId(id));
        }
        catch (Exception erro)
        {

            return BadRequest(erro.Message);
        }

    }

    [HttpPost]
    public IActionResult Cadastrar(HeroiDTO heroi)
    {
        try
        {
            var novoHeroi = new Heroi
            {
                Nome = heroi.Nome,
                Poder = heroi.Poder,
                Equipe = heroi.EquipeID
            };

            _heroiRepository.Cadastrar(novoHeroi);

            return StatusCode(201, novoHeroi);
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
            _heroiRepository.Deletar(id);
            return NoContent();  // Retorna status code 204 para indicar que a operação foi bem-sucedida, mas não há conteúdo para retornar
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
}
