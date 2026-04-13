using FinanceiroApi.DTOs;
using FinanceiroApi.Models;
using FinanceiroApi.Services;

namespace FinanceiroApi.Tests;

public class CategoriaServiceTests
{
    private static CategoriaService CriarService(string dbName) =>
        new(DbContextFactory.Create(dbName));

    [Fact]
    public async Task Criar_ComFinalidadeReceita_Sucesso()
    {
        var service = CriarService(nameof(Criar_ComFinalidadeReceita_Sucesso));

        var result = await service.CriarAsync(new CategoriaCreateDto("Salário", Finalidade.Receita));

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Salário", result.Descricao);
        Assert.Equal(Finalidade.Receita, result.Finalidade);
    }

    [Fact]
    public async Task Criar_ComFinalidadeDespesa_Sucesso()
    {
        var service = CriarService(nameof(Criar_ComFinalidadeDespesa_Sucesso));

        var result = await service.CriarAsync(new CategoriaCreateDto("Alimentação", Finalidade.Despesa));

        Assert.Equal(Finalidade.Despesa, result.Finalidade);
    }

    [Fact]
    public async Task Criar_ComFinalidadeAmbas_Sucesso()
    {
        var service = CriarService(nameof(Criar_ComFinalidadeAmbas_Sucesso));

        var result = await service.CriarAsync(new CategoriaCreateDto("Outros", Finalidade.Ambas));

        Assert.Equal(Finalidade.Ambas, result.Finalidade);
    }

    [Fact]
    public async Task Listar_RetornaTodasAsCategorias()
    {
        var dbName = nameof(Listar_RetornaTodasAsCategorias);
        var service = CriarService(dbName);

        await service.CriarAsync(new CategoriaCreateDto("Salário", Finalidade.Receita));
        await service.CriarAsync(new CategoriaCreateDto("Alimentação", Finalidade.Despesa));
        await service.CriarAsync(new CategoriaCreateDto("Outros", Finalidade.Ambas));

        var lista = await service.ListarAsync();
        Assert.Equal(3, lista.Count());
    }

    [Fact]
    public async Task Listar_BancoVazio_RetornaListaVazia()
    {
        var service = CriarService(nameof(Listar_BancoVazio_RetornaListaVazia));

        var lista = await service.ListarAsync();

        Assert.Empty(lista);
    }
}
