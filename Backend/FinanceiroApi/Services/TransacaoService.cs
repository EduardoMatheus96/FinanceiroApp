using FinanceiroApi.Data;
using FinanceiroApi.DTOs;
using FinanceiroApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceiroApi.Services;

public class TransacaoService
{
    private readonly AppDbContext _context;

    public TransacaoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TransacaoResponseDto>> ListarAsync(DateTime? dataInicio = null, DateTime? dataFim = null)
    {
        var query = _context.Transacoes
            .Include(t => t.Pessoa)
            .Include(t => t.Categoria)
            .AsQueryable();

        if (dataInicio.HasValue)
            query = query.Where(t => t.CreatedAt >= dataInicio.Value.Date);

        if (dataFim.HasValue)
            query = query.Where(t => t.CreatedAt <= dataFim.Value.Date.AddDays(1).AddSeconds(-1));

        return await query
            .Select(t => new TransacaoResponseDto(
                t.Id, t.Descricao, t.Valor, t.Tipo,
                t.PessoaId, t.Pessoa.Nome,
                t.CategoriaId, t.Categoria.Descricao,
                t.CreatedAt))
            .ToListAsync();
    }

    public async Task<(TransacaoResponseDto? Result, string? Error)> CriarAsync(TransacaoCreateDto dto)
    {
        if (dto.Valor <= 0)
            return (null, "O valor da transação deve ser maior que zero.");

        var pessoa = await _context.Pessoas.FindAsync(dto.PessoaId);
        if (pessoa is null)
            return (null, "Pessoa não encontrada.");

        if (pessoa.Idade < 18 && dto.Tipo != TipoTransacao.Despesa)
            return (null, "Pessoa menor de idade só pode registrar transações do tipo Despesa.");

        var categoria = await _context.Categorias.FindAsync(dto.CategoriaId);
        if (categoria is null)
            return (null, "Categoria não encontrada.");

        if (dto.Tipo == TipoTransacao.Receita &&
            categoria.Finalidade != Finalidade.Receita &&
            categoria.Finalidade != Finalidade.Ambas)
            return (null, "Categoria incompatível com o tipo Receita.");

        if (dto.Tipo == TipoTransacao.Despesa &&
            categoria.Finalidade != Finalidade.Despesa &&
            categoria.Finalidade != Finalidade.Ambas)
            return (null, "Categoria incompatível com o tipo Despesa.");

        var transacao = new Transacao
        {
            Descricao = dto.Descricao,
            Valor = dto.Valor,
            Tipo = dto.Tipo,
            PessoaId = dto.PessoaId,
            CategoriaId = dto.CategoriaId
        };

        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();

        var result = new TransacaoResponseDto(
            transacao.Id, transacao.Descricao, transacao.Valor, transacao.Tipo,
            transacao.PessoaId, pessoa.Nome,
            transacao.CategoriaId, categoria.Descricao,
            transacao.CreatedAt);

        return (result, null);
    }
}
