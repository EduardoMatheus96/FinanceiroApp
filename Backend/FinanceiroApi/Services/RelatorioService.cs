using FinanceiroApi.Data;
using FinanceiroApi.DTOs;
using FinanceiroApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceiroApi.Services;

public class RelatorioService
{
    private readonly AppDbContext _context;

    public RelatorioService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RelatorioGeralDto> ObterTotaisporPessoaAsync()
    {
        var pessoas = await _context.Pessoas.ToListAsync();
        var transacoes = await _context.Transacoes.ToListAsync();

        var pessoasDtos = pessoas.Select(p =>
        {
            var transacoesDaPessoa = transacoes.Where(t => t.PessoaId == p.Id).ToList();
            var receitas = transacoesDaPessoa.Where(t => t.Tipo == TipoTransacao.Receita).Sum(t => t.Valor);
            var despesas = transacoesDaPessoa.Where(t => t.Tipo == TipoTransacao.Despesa).Sum(t => t.Valor);
            return new RelatorioPessoaDto(p.Id, p.Nome, receitas, despesas, receitas - despesas);
        }).ToList();

        var totalReceitas = pessoasDtos.Sum(p => p.TotalReceitas);
        var totalDespesas = pessoasDtos.Sum(p => p.TotalDespesas);

        return new RelatorioGeralDto(pessoasDtos, totalReceitas, totalDespesas, totalReceitas - totalDespesas);
    }

    public async Task<IEnumerable<RelatorioCategoriaDto>> ObterTotaisPorCategoriaAsync()
    {
        var categorias = await _context.Categorias.ToListAsync();
        var transacoes = await _context.Transacoes.ToListAsync();

        return categorias.Select(c =>
        {
            var tDaCategoria = transacoes.Where(t => t.CategoriaId == c.Id).ToList();
            var receitas = tDaCategoria.Where(t => t.Tipo == TipoTransacao.Receita).Sum(t => t.Valor);
            var despesas = tDaCategoria.Where(t => t.Tipo == TipoTransacao.Despesa).Sum(t => t.Valor);
            return new RelatorioCategoriaDto(c.Id, c.Descricao, receitas, despesas);
        }).ToList();
    }
}
