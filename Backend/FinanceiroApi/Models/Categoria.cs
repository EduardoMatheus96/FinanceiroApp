namespace FinanceiroApi.Models;

public enum Finalidade
{
    Receita,
    Despesa,
    Ambas
}

public class Categoria : BaseEntity
{
    public string Descricao { get; set; } = string.Empty;
    public Finalidade Finalidade { get; set; }
    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}
