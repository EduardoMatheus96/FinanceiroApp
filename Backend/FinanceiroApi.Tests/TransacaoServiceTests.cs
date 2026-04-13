using FinanceiroApi.DTOs;
using FinanceiroApi.Models;
using FinanceiroApi.Services;

namespace FinanceiroApi.Tests;

public class TransacaoServiceTests
{
    private static TransacaoService CriarService(string dbName) =>
        new(DbContextFactory.Create(dbName));

    // ── helpers ─────────────────────────────────────────────────────────────
    private static async Task<(Pessoa pessoa, Categoria categoriaReceita, Categoria categoriaDespesa)>
        SeedBasicoAsync(string dbName)
    {
        var ctx = DbContextFactory.Create(dbName);

        var pessoa = new Pessoa { Nome = "João", Idade = 30 };
        var catReceita = new Categoria { Descricao = "Salário", Finalidade = Finalidade.Receita };
        var catDespesa = new Categoria { Descricao = "Alimentação", Finalidade = Finalidade.Despesa };

        ctx.Pessoas.AddRange(pessoa);
        ctx.Categorias.AddRange(catReceita, catDespesa);
        await ctx.SaveChangesAsync();

        return (pessoa, catReceita, catDespesa);
    }

    // ── testes ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Criar_ComDadosValidos_RetornaTransacao()
    {
        var dbName = nameof(Criar_ComDadosValidos_RetornaTransacao);
        var (pessoa, catReceita, _) = await SeedBasicoAsync(dbName);
        var service = CriarService(dbName);

        var dto = new TransacaoCreateDto("Salário março", 5000, TipoTransacao.Receita, pessoa.Id, catReceita.Id);
        var (result, error) = await service.CriarAsync(dto);

        Assert.Null(error);
        Assert.NotNull(result);
        Assert.Equal("Salário março", result.Descricao);
        Assert.Equal(5000, result.Valor);
        Assert.Equal(TipoTransacao.Receita, result.Tipo);
    }

    [Fact]
    public async Task Criar_ComValorZero_RetornaErro()
    {
        var dbName = nameof(Criar_ComValorZero_RetornaErro);
        var (pessoa, catReceita, _) = await SeedBasicoAsync(dbName);
        var service = CriarService(dbName);

        var dto = new TransacaoCreateDto("Teste", 0, TipoTransacao.Receita, pessoa.Id, catReceita.Id);
        var (result, error) = await service.CriarAsync(dto);

        Assert.Null(result);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Criar_ComValorNegativo_RetornaErro()
    {
        var dbName = nameof(Criar_ComValorNegativo_RetornaErro);
        var (pessoa, catReceita, _) = await SeedBasicoAsync(dbName);
        var service = CriarService(dbName);

        var dto = new TransacaoCreateDto("Teste", -100, TipoTransacao.Receita, pessoa.Id, catReceita.Id);
        var (result, error) = await service.CriarAsync(dto);

        Assert.Null(result);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Criar_MenorDeIdade_ComReceita_RetornaErro()
    {
        var dbName = nameof(Criar_MenorDeIdade_ComReceita_RetornaErro);
        var ctx = DbContextFactory.Create(dbName);

        var menor = new Pessoa { Nome = "Pedro", Idade = 16 };
        var catReceita = new Categoria { Descricao = "Salário", Finalidade = Finalidade.Receita };
        ctx.Pessoas.Add(menor);
        ctx.Categorias.Add(catReceita);
        await ctx.SaveChangesAsync();

        var service = CriarService(dbName);
        var dto = new TransacaoCreateDto("Receita inválida", 100, TipoTransacao.Receita, menor.Id, catReceita.Id);
        var (result, error) = await service.CriarAsync(dto);

        Assert.Null(result);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Criar_MenorDeIdade_ComDespesa_Sucesso()
    {
        var dbName = nameof(Criar_MenorDeIdade_ComDespesa_Sucesso);
        var ctx = DbContextFactory.Create(dbName);

        var menor = new Pessoa { Nome = "Pedro", Idade = 16 };
        var catDespesa = new Categoria { Descricao = "Alimentação", Finalidade = Finalidade.Despesa };
        ctx.Pessoas.Add(menor);
        ctx.Categorias.Add(catDespesa);
        await ctx.SaveChangesAsync();

        var service = CriarService(dbName);
        var dto = new TransacaoCreateDto("Lanche", 50, TipoTransacao.Despesa, menor.Id, catDespesa.Id);
        var (result, error) = await service.CriarAsync(dto);

        Assert.Null(error);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task Criar_CategoriaIncompativel_ComReceita_RetornaErro()
    {
        var dbName = nameof(Criar_CategoriaIncompativel_ComReceita_RetornaErro);
        var (pessoa, _, catDespesa) = await SeedBasicoAsync(dbName);
        var service = CriarService(dbName);

        // Tenta usar categoria de despesa para uma receita
        var dto = new TransacaoCreateDto("Receita", 100, TipoTransacao.Receita, pessoa.Id, catDespesa.Id);
        var (result, error) = await service.CriarAsync(dto);

        Assert.Null(result);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Criar_CategoriaAmbas_AceitaReceita()
    {
        var dbName = nameof(Criar_CategoriaAmbas_AceitaReceita);
        var ctx = DbContextFactory.Create(dbName);

        var pessoa = new Pessoa { Nome = "Maria", Idade = 25 };
        var catAmbas = new Categoria { Descricao = "Outros", Finalidade = Finalidade.Ambas };
        ctx.Pessoas.Add(pessoa);
        ctx.Categorias.Add(catAmbas);
        await ctx.SaveChangesAsync();

        var service = CriarService(dbName);
        var dto = new TransacaoCreateDto("Receita misc", 200, TipoTransacao.Receita, pessoa.Id, catAmbas.Id);
        var (result, error) = await service.CriarAsync(dto);

        Assert.Null(error);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task Criar_PessoaInexistente_RetornaErro()
    {
        var dbName = nameof(Criar_PessoaInexistente_RetornaErro);
        var ctx = DbContextFactory.Create(dbName);
        var catReceita = new Categoria { Descricao = "Salário", Finalidade = Finalidade.Receita };
        ctx.Categorias.Add(catReceita);
        await ctx.SaveChangesAsync();

        var service = CriarService(dbName);
        var dto = new TransacaoCreateDto("Teste", 100, TipoTransacao.Receita, Guid.NewGuid(), catReceita.Id);
        var (result, error) = await service.CriarAsync(dto);

        Assert.Null(result);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task Listar_SemFiltro_RetornaTodas()
    {
        var dbName = nameof(Listar_SemFiltro_RetornaTodas);
        var (pessoa, catReceita, catDespesa) = await SeedBasicoAsync(dbName);
        var service = CriarService(dbName);

        await service.CriarAsync(new TransacaoCreateDto("T1", 100, TipoTransacao.Receita, pessoa.Id, catReceita.Id));
        await service.CriarAsync(new TransacaoCreateDto("T2", 50, TipoTransacao.Despesa, pessoa.Id, catDespesa.Id));

        var lista = await service.ListarAsync();
        Assert.Equal(2, lista.Count());
    }

    [Fact]
    public async Task Listar_ComFiltroData_RetornaApenasDoPeriodo()
    {
        var dbName = nameof(Listar_ComFiltroData_RetornaApenasDoPeriodo);
        var ctx = DbContextFactory.Create(dbName);

        var pessoa = new Pessoa { Nome = "Ana", Idade = 28 };
        var cat = new Categoria { Descricao = "Salário", Finalidade = Finalidade.Receita };
        ctx.Pessoas.Add(pessoa);
        ctx.Categorias.Add(cat);
        await ctx.SaveChangesAsync();

        var transacaoAntiga = new Transacao
        {
            Descricao = "Antiga",
            Valor = 100,
            Tipo = TipoTransacao.Receita,
            PessoaId = pessoa.Id,
            CategoriaId = cat.Id,
            CreatedAt = DateTime.UtcNow.AddDays(-30)
        };
        ctx.Transacoes.Add(transacaoAntiga);
        await ctx.SaveChangesAsync();

        var service = CriarService(dbName);
        await service.CriarAsync(new TransacaoCreateDto("Nova", 200, TipoTransacao.Receita, pessoa.Id, cat.Id));

        // Filtra só a partir de hoje
        var lista = await service.ListarAsync(DateTime.UtcNow.Date, null);
        Assert.Single(lista);
        Assert.Equal("Nova", lista.First().Descricao);
    }
}
