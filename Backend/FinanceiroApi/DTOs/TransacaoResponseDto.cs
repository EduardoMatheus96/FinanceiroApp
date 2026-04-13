using FinanceiroApi.Models;

namespace FinanceiroApi.DTOs;

public record TransacaoResponseDto(
    Guid Id,
    string Descricao,
    decimal Valor,
    TipoTransacao Tipo,
    Guid PessoaId,
    string PessoaNome,
    Guid CategoriaId,
    string CategoriaDescricao,
    DateTime CreatedAt);
