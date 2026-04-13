using FinanceiroApi.DTOs;
using FinanceiroApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceiroApi.Controllers;

[Authorize]
[ApiController]
[Route("relatorios")]
public class RelatorioController : ControllerBase
{
    private readonly RelatorioService _service;

    public RelatorioController(RelatorioService service)
    {
        _service = service;
    }

    [HttpGet("por-pessoa")]
    public async Task<ActionResult<RelatorioGeralDto>> TotaisPorPessoa()
    {
        var resultado = await _service.ObterTotaisporPessoaAsync();
        return Ok(resultado);
    }

    [HttpGet("por-categoria")]
    public async Task<ActionResult<IEnumerable<RelatorioCategoriaDto>>> TotaisPorCategoria()
    {
        var resultado = await _service.ObterTotaisPorCategoriaAsync();
        return Ok(resultado);
    }
}
