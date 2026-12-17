using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockLinkORM.Models;

public class Producto
{
	[Key]
	public int Id { get; set; }

	public string Nombre { get; set; } = string.Empty;

	public double Precio { get; set; }

	public int Stock { get; set; }

	[NotMapped]
	public string PrecioTexto => $"{Precio:F2} EUR";

	[NotMapped]
	public string StockTexto => $"Stock actual: {Stock} uds.";

	[NotMapped]
	public string EstadoImagen { get; set; } = "sello_orm_ok.png";

	[NotMapped]
	public Color ColorTarjeta { get; set; } = Color.FromArgb("#FBF8F1");

	[NotMapped]
	public Brush ColorBorde { get; set; } = new SolidColorBrush(Color.FromArgb("#2C4A52"));
}
