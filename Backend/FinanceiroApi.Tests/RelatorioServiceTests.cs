using FinanceiroApi.Models;
using FinanceiroApi.Services;

namespace FinanceiroApi.Tests;

public class RelatorioServiceTests
{
    private static RelatorioService CriarService(string dbName) =>
        new(DbContextFactory.Create(dbName));

    private static async Task<(Guid pessoaId, Guid catReceitaId, Guid catDespesaId)>
        SeedAsync(string dbName)
    {
        var ctx = DbContextFactory.Create(dbName);

        var pessoa = new Pessoa { Nome = "João", Idade = 30 };
        var catReceita = new Categoria { Descricao = "Salário", Finalidade = Finalidade.Receita };
        var catDespesa = new Categoria { Descricao = "Alimentação", Finalidade = Finalidade.Despesa };

        ctx.Pessoas.AddRange(pessoa);
        ctx.Categorias.AddRange(catReceita, catDespesa);
        await ctx.SaveChangesAsync();

        return (pessoa.Id, catReceita.Id, catDespesa.Id);
    }

    [Fact]
    public async Task ObterTotaisPorPessoa_SemTransacoes_RetornaSaldoZero()
    {
        var dbName = nameof(ObterTotaisPorPessoa_SemTransacoes_RetornaSaldoZero);
        var ctx = DbContextFactory.Create(dbName);
        ctx.Pessoas.Add(new Pessoa { Nome = "Ana", Idade = 28 });
        await ctx.SaveChangesAsync();

        var service = CriarService(dbName);
        var relatorio = await service.ObterTotaisporPessoaAsync();

        Assert.Equal(0, relatorio.TotalGeralReceitas);
        Assert.Equal(0, relatorio.TotalGeralDespesas);
        Assert.Equal(0, relatorio.SaldoGeral);
        Assert.Single(relatorio.Pessoas);
        Assert.Equal(0, relatorio.Pessoas.First().Saldo);
    }

    [Fact]
    public async Task ObterTotaisPorPessoa_ComTransacoes_CalculaCorretamente()
    {
        var dbName = nameof(ObterTotaisPorPessoa_ComTransacoes_CalculaCorretamente);
        var (pessoaId, catReceitaId, catDespesaId) = await SeedAsync(dbName);
        var ctx = DbContextFactory.Create(dbName);

        ctx.Transacoes.AddRange(
            new Transacao { Descricao = "Salário", Valor = 5000, Tipo = TipoTransacao.Receita, PessoaId = pessoaId, CategoriaId = catReceitaId },
            new Transacao { Descricao = "Supermercado", Valor = 800, Tipo = TipoTransacao.Despesa, PessoaId = pessoaId, CategoriaId = catDespesaId }
        );
        await ctx.SaveChangesAsync();

        var service = CriarService(dbName);
        var relatorio = await service.ObterTotaisporPessoaAsync();

        Assert.Equal(5000, relatorio.TotalGeralReceitas);
        Assert.Equal(800, relatorio.TotalGeralDespesas);
        Assert.Equal(4200, relatorio.SaldoGeral);

        var pessoaRelatorio = relatorio.Pessoas.First();
        Assert.Equal(5000, pessoaRelatorio.TotalReceitas);
        Assert.Equal(800, pessoaRelatorio.TotalDespesas);
        Assert.Equal(4200, pessoaRelatorio.Saldo);
    }

    [Fact]
    public async Task ObterTotaisPorPessoa_MultiplasPessoas_SaldosIsolados()
    {
        var dbName = nameof(ObterTotaisPorPessoa_MultiplasPessoas_SaldosIsolados);
        var ctx = DbContextFactory.Create(dbName);

        var p1 = new Pessoa { Nome = "Alice", Idade = 30 };
        var p2 = new Pessoa { Nome = "Bruno", Idade = 25 };
        var cat = new Categoria { Descricao = "Salário", Finalidade = Finalidade.Receita };
        var catD = new Categoria { Descricao = "Alimentação", Finalidade = Finalidade.Despesa };

        ctx.Pessoas.AddRange(p1, p2);
        ctx.Categorias.AddRange(cat, catD);
        await ctx.SaveChangesAsync();

        ctx.Transacoes.AddRange(
            new Transacao { Descricao = "R1", Valor = 3000, Tipo = TipoTransacao.Receita, PessoaId = p1.Id, CategoriaId = cat.Id },
            new Transacao { Descricao = "D1", Valor = 500, Tipo = TipoTransacao.Despesa, PessoaId = p1.Id, CategoriaId = catD.Id },
            new Transacao { Descricao = "R2", Valor = 1500, Tipo = TipoTransacao.Receita, PessoaId = p2.Id, CategoriaId = cat.Id }
        );
        await ctx.SaveChangesAsync();

        var service = CriarService(dbName);
        var relatorio = await service.ObterTotaisporPessoaAsync();

        Assert.Equal(4500, relatorio.TotalGeralReceitas);
        Assert.Equal(500, relatorio.TotalGeralDespesas);
        Assert.Equal(4000, relatorio.SaldoGeral);

        var rP1 = relatorio.Pessoas.First(p => p.Nome == "Alice");
        var rP2 = relatorio.Pessoas.First(p => p.Nome == "Bruno");

        Assert.Equal(2500, rP1.Saldo);
        Assert.Equal(1500, rP2.Saldo);
    }

    [Fact]
    public async Task ObterTotaisPorCategoria_RetornaAgrupamentoCorreto()
    {
        var dbName = nameof(ObterTotaisPorCategoria_RetornaAgrupamentoCorreto);
        var (pessoaId, catReceitaId, catDespesaId) = await SeedAsync(dbName);
        var ctx = DbContextFactory.Create(dbName);

        ctx.Transacoes.AddRange(
            new Transacao { Descricao = "T1", Valor = 2000, Tipo = TipoTransacao.Receita, PessoaId = pessoaId, CategoriaId = catReceitaId },
            new Transacao { Descricao = "T2", Valor = 300, Tipo = TipoTransacao.Despesa, PessoaId = pessoaId, CategoriaId = catDespesaId }
        );
        await ctx.SaveChangesAsync();

        var service = CriarService(dbName);
        var resultado = (await service.ObterTotaisPorCategoriaAsync()).ToList();

        Assert.Equal(2, resultado.Count);
        Assert.Equal(2000, resultado.First(c => c.Descricao == "Salário").TotalReceitas);
        Assert.Equal(300, resultado.First(c => c.Descricao == "Alimentação").TotalDespesas);
    }
}
