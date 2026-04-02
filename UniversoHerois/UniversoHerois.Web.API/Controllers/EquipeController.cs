using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UniversoHerois.Web.API.DTO;
using UniversoHerois.Web.API.Interfaces;
using UniversoHerois.Web.API.Models;
using UniversoHerois.Web.API.Repository;

namespace UniversoHerois.Web.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EquipeController : ControllerBase
{

    private readonly IEquipeRepository _equipeRepository;

    public EquipeController(IEquipeRepository equipeRepository)
    {
        _equipeRepository = equipeRepository;
    }


    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_equipeRepository.Listar());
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
            return Ok(_equipeRepository.BuscarPorId(id));
        }
        catch (Exception erro)
        {

            return BadRequest(erro.Message);
        }

    }

    [HttpPost]
    public IActionResult Cadastrar(EquipeDTO equipe)
    {
        try
        {
            var novoEquipe = new Equipe
            {
                Nome = equipe.Nome,
                Base = equipe.Base,
               
            };

            _equipeRepository.Cadastrar(novoEquipe);

            return StatusCode(201, novoEquipe);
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
            _equipeRepository.Deletar(id);
            return NoContent();  // Retorna status code 204 para indicar que a operação foi bem-sucedida, mas não há conteúdo para retornar
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
}
