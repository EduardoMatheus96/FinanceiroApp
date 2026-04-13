using FinanceiroApi.DTOs;
using FinanceiroApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceiroApi.Controllers;

[Authorize]
[ApiController]
[Route("categorias")]
public class CategoriaController : ControllerBase
{
    private readonly CategoriaService _service;

    public CategoriaController(CategoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaResponseDto>>> Listar()
    {
        var categorias = await _service.ListarAsync();
        return Ok(categorias);
    }

    [HttpPost]
    public async Task<ActionResult<CategoriaResponseDto>> Criar([FromBody] CategoriaCreateDto dto)
    {
        var categoria = await _service.CriarAsync(dto);
        return Created($"/categorias/{categoria.Id}", categoria);
    }
}
