using FinanceiroApi.Data;
using FinanceiroApi.DTOs;
using FinanceiroApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceiroApi.Services;

public class PessoaService
{
    private readonly AppDbContext _context;

    public PessoaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PessoaResponseDto>> ListarAsync()
    {
        return await _context.Pessoas
            .Select(p => new PessoaResponseDto(p.Id, p.Nome, p.Idade, p.CreatedAt))
            .ToListAsync();
    }

    public async Task<PessoaResponseDto?> ObterPorIdAsync(Guid id)
    {
        var pessoa = await _context.Pessoas.FindAsync(id);
        if (pessoa is null) return null;
        return new PessoaResponseDto(pessoa.Id, pessoa.Nome, pessoa.Idade, pessoa.CreatedAt);
    }

    public async Task<PessoaResponseDto> CriarAsync(PessoaCreateDto dto)
    {
        var pessoa = new Pessoa
        {
            Nome = dto.Nome,
            Idade = dto.Idade
        };

        _context.Pessoas.Add(pessoa);
        await _context.SaveChangesAsync();

        return new PessoaResponseDto(pessoa.Id, pessoa.Nome, pessoa.Idade, pessoa.CreatedAt);
    }

    public async Task<PessoaResponseDto?> AtualizarAsync(Guid id, PessoaCreateDto dto)
    {
        var pessoa = await _context.Pessoas.FindAsync(id);
        if (pessoa is null) return null;

        pessoa.Nome = dto.Nome;
        pessoa.Idade = dto.Idade;
        pessoa.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new PessoaResponseDto(pessoa.Id, pessoa.Nome, pessoa.Idade, pessoa.CreatedAt);
    }

    public async Task<bool> DeletarAsync(Guid id)
    {
        var pessoa = await _context.Pessoas
            .Include(p => p.Transacoes)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pessoa is null) return false;

        var now = DateTime.UtcNow;

        // Cascade soft delete nas transações
        foreach (var transacao in pessoa.Transacoes)
        {
            transacao.DeletedAt = now;
        }

        pessoa.DeletedAt = now;
        await _context.SaveChangesAsync();

        return true;
    }
}
