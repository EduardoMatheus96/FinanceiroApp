namespace FinanceiroApi.DTOs;

public record PessoaResponseDto(Guid Id, string Nome, int Idade, DateTime CreatedAt);
