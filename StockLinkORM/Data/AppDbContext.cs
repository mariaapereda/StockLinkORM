using Microsoft.EntityFrameworkCore;
using StockLinkORM.Models;

namespace StockLinkORM.Data;

public class AppDbContext : DbContext
{
	private static bool _creada = false;

	public DbSet<Producto> Productos { get; set; }

	public AppDbContext()
	{
		if (!_creada)
		{
			Database.EnsureCreated();
			_creada = true;
		}
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		string dbPath = Path.Combine(FileSystem.AppDataDirectory, "stocklink_orm.db3");
		optionsBuilder.UseSqlite($"Filename={dbPath}");
	}
}
