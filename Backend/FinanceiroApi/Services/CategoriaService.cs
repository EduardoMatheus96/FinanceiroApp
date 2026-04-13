using FinanceiroApi.Data;
using FinanceiroApi.DTOs;
using FinanceiroApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceiroApi.Services;

public class CategoriaService
{
    private readonly AppDbContext _context;

    public CategoriaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoriaResponseDto>> ListarAsync()
    {
        return await _context.Categorias
            .Select(c => new CategoriaResponseDto(c.Id, c.Descricao, c.Finalidade, c.CreatedAt))
            .ToListAsync();
    }

    public async Task<CategoriaResponseDto> CriarAsync(CategoriaCreateDto dto)
    {
        var categoria = new Categoria
        {
            Descricao = dto.Descricao,
            Finalidade = dto.Finalidade
        };

        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();

        return new CategoriaResponseDto(categoria.Id, categoria.Descricao, categoria.Finalidade, categoria.CreatedAt);
    }
}
