using Microsoft.EntityFrameworkCore;
using StockLinkORM.Data;
using StockLinkORM.Models;

namespace StockLinkORM.Services;

public class InventarioService
{
	public async Task<List<Producto>> ObtenerProductosAsync()
	{
		using AppDbContext db = new AppDbContext();
		return await db.Productos.OrderBy(p => p.Nombre).ToListAsync();
	}

	public async Task GuardarProductoAsync(Producto producto)
	{
		using AppDbContext db = new AppDbContext();
		db.Productos.Add(producto);
		await db.SaveChangesAsync();
	}

	public async Task EliminarProductoAsync(Producto producto)
	{
		using AppDbContext db = new AppDbContext();
		db.Productos.Remove(producto);
		await db.SaveChangesAsync();
	}
}
