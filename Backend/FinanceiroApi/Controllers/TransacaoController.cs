using FinanceiroApi.DTOs;
using FinanceiroApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceiroApi.Controllers;

[Authorize]
[ApiController]
[Route("transacoes")]
public class TransacaoController : ControllerBase
{
    private readonly TransacaoService _service;

    public TransacaoController(TransacaoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransacaoResponseDto>>> Listar(
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim)
    {
        var transacoes = await _service.ListarAsync(dataInicio, dataFim);
        return Ok(transacoes);
    }

    [HttpPost]
    public async Task<ActionResult<TransacaoResponseDto>> Criar([FromBody] TransacaoCreateDto dto)
    {
        var (result, error) = await _service.CriarAsync(dto);
        if (error is not null) return BadRequest(new { message = error });
        return Created($"/transacoes/{result!.Id}", result);
    }
}
