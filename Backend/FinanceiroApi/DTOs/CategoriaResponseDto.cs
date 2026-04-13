using FinanceiroApi.Models;

namespace FinanceiroApi.DTOs;

public record CategoriaResponseDto(Guid Id, string Descricao, Finalidade Finalidade, DateTime CreatedAt);
