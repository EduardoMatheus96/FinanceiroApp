namespace FinanceiroApi.DTOs;

public record RelatorioPessoaDto(
    Guid PessoaId,
    string Nome,
    decimal TotalReceitas,
    decimal TotalDespesas,
    decimal Saldo);

public record RelatorioGeralDto(
    IEnumerable<RelatorioPessoaDto> Pessoas,
    decimal TotalGeralReceitas,
    decimal TotalGeralDespesas,
    decimal SaldoGeral);

public record RelatorioCategoriaDto(
    Guid CategoriaId,
    string Descricao,
    decimal TotalReceitas,
    decimal TotalDespesas);
