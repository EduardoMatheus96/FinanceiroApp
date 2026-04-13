using FinanceiroApi.DTOs;
using FinanceiroApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinanceiroApi.Controllers;

[Authorize]
[ApiController]
[Route("pessoas")]
public class PessoaController : ControllerBase
{
    private readonly PessoaService _service;

    public PessoaController(PessoaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PessoaResponseDto>>> Listar()
    {
        var pessoas = await _service.ListarAsync();
        return Ok(pessoas);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PessoaResponseDto>> ObterPorId(Guid id)
    {
        var pessoa = await _service.ObterPorIdAsync(id);
        if (pessoa is null) return NotFound(new { message = "Pessoa não encontrada." });
        return Ok(pessoa);
    }

    [HttpPost]
    public async Task<ActionResult<PessoaResponseDto>> Criar([FromBody] PessoaCreateDto dto)
    {
        var pessoa = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = pessoa.Id }, pessoa);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<PessoaResponseDto>> Atualizar(Guid id, [FromBody] PessoaCreateDto dto)
    {
        var pessoa = await _service.AtualizarAsync(id, dto);
        if (pessoa is null) return NotFound(new { message = "Pessoa não encontrada." });
        return Ok(pessoa);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        var removido = await _service.DeletarAsync(id);
        if (!removido) return NotFound(new { message = "Pessoa não encontrada." });
        return NoContent();
    }
}
