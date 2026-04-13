using FinanceiroApi.Models;

namespace FinanceiroApi.DTOs;

public record TransacaoCreateDto(
    string Descricao,
    decimal Valor,
    TipoTransacao Tipo,
    Guid PessoaId,
    Guid CategoriaId);
