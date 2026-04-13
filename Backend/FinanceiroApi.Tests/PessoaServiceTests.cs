using FinanceiroApi.DTOs;
using FinanceiroApi.Models;
using FinanceiroApi.Services;

namespace FinanceiroApi.Tests;

public class PessoaServiceTests
{
    private static PessoaService CriarService(string dbName) =>
        new(DbContextFactory.Create(dbName));

    [Fact]
    public async Task Criar_ComDadosValidos_RetornaPessoa()
    {
        var service = CriarService(nameof(Criar_ComDadosValidos_RetornaPessoa));

        var result = await service.CriarAsync(new PessoaCreateDto("Maria", 25));

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Maria", result.Nome);
        Assert.Equal(25, result.Idade);
    }

    [Fact]
    public async Task Listar_RetornaTodasAsPessoas()
    {
        var dbName = nameof(Listar_RetornaTodasAsPessoas);
        var service = CriarService(dbName);

        await service.CriarAsync(new PessoaCreateDto("Ana", 20));
        await service.CriarAsync(new PessoaCreateDto("Carlos", 35));

        var lista = await service.ListarAsync();
        Assert.Equal(2, lista.Count());
    }

    [Fact]
    public async Task ObterPorId_ExistenteSucesso()
    {
        var dbName = nameof(ObterPorId_ExistenteSucesso);
        var service = CriarService(dbName);
        var criada = await service.CriarAsync(new PessoaCreateDto("Luís", 40));

        var result = await service.ObterPorIdAsync(criada.Id);

        Assert.NotNull(result);
        Assert.Equal("Luís", result.Nome);
    }

    [Fact]
    public async Task ObterPorId_Inexistente_RetornaNull()
    {
        var service = CriarService(nameof(ObterPorId_Inexistente_RetornaNull));

        var result = await service.ObterPorIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task Atualizar_ComDadosValidos_Sucesso()
    {
        var dbName = nameof(Atualizar_ComDadosValidos_Sucesso);
        var service = CriarService(dbName);
        var criada = await service.CriarAsync(new PessoaCreateDto("Joana", 22));

        var result = await service.AtualizarAsync(criada.Id, new PessoaCreateDto("Joana Silva", 23));

        Assert.NotNull(result);
        Assert.Equal("Joana Silva", result.Nome);
        Assert.Equal(23, result.Idade);
    }

    [Fact]
    public async Task Atualizar_Inexistente_RetornaNull()
    {
        var service = CriarService(nameof(Atualizar_Inexistente_RetornaNull));

        var result = await service.AtualizarAsync(Guid.NewGuid(), new PessoaCreateDto("Teste", 30));

        Assert.Null(result);
    }

    [Fact]
    public async Task Deletar_ExistenteSucesso()
    {
        var dbName = nameof(Deletar_ExistenteSucesso);
        var service = CriarService(dbName);
        var criada = await service.CriarAsync(new PessoaCreateDto("Roberto", 50));

        var result = await service.DeletarAsync(criada.Id);

        Assert.True(result);
    }

    [Fact]
    public async Task Deletar_Inexistente_RetornaFalse()
    {
        var service = CriarService(nameof(Deletar_Inexistente_RetornaFalse));

        var result = await service.DeletarAsync(Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public async Task Deletar_NaoAparece_NaListagem_AposSoftDelete()
    {
        var dbName = nameof(Deletar_NaoAparece_NaListagem_AposSoftDelete);
        var service = CriarService(dbName);
        var criada = await service.CriarAsync(new PessoaCreateDto("Sofia", 27));

        await service.DeletarAsync(criada.Id);
        var lista = await service.ListarAsync();

        Assert.Empty(lista);
    }
}
