using System.Globalization;
using StockLinkORM.Models;
using StockLinkORM.Services;

namespace StockLinkORM;

public partial class MainPage : ContentPage
{
	private readonly InventarioService _servicio;

	public MainPage()
	{
		InitializeComponent();
		_servicio = new InventarioService();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		ActualizarCabeceraUmbral();
		await CargarInventarioAsync();
	}

	private void ActualizarCabeceraUmbral()
	{
		int umbral = Preferences.Get("UmbralStockMinimo", 5);
		LblUmbralActual.Text = $"Umbral minimo: {umbral} uds.";
	}

	private async Task CargarInventarioAsync()
	{
		List<Producto> productos = await _servicio.ObtenerProductosAsync();
		ListaProductos.ItemsSource = productos;
		LblResumenTotal.Text = $"Articulos registrados: {productos.Count}";
	}

	private async void OnGuardarProductoClicked(object sender, EventArgs e)
	{
		string nombre = EntryNombre.Text?.Trim() ?? string.Empty;
		string precioTexto = EntryPrecio.Text?.Trim().Replace(',', '.') ?? string.Empty;
		string stockTexto = EntryStock.Text?.Trim() ?? string.Empty;

		if (string.IsNullOrEmpty(nombre))
		{
			await DisplayAlert("Faltan datos", "Escribe el nombre del producto.", "Aceptar");
			return;
		}

		if (!double.TryParse(precioTexto, NumberStyles.Any, CultureInfo.InvariantCulture, out double precio) || precio < 0)
		{
			await DisplayAlert("Dato incorrecto", "Introduce un precio valido.", "Aceptar");
			return;
		}

		if (!int.TryParse(stockTexto, out int stock) || stock < 0)
		{
			await DisplayAlert("Dato incorrecto", "Introduce una cantidad de stock valida.", "Aceptar");
			return;
		}

		Producto nuevo = new Producto
		{
			Nombre = nombre,
			Precio = precio,
			Stock = stock
		};

		await _servicio.GuardarProductoAsync(nuevo);

		EntryNombre.Text = string.Empty;
		EntryPrecio.Text = string.Empty;
		EntryStock.Text = string.Empty;

		await CargarInventarioAsync();
	}

	private async void OnComprobarStockClicked(object sender, EventArgs e)
	{
		int umbral = Preferences.Get("UmbralStockMinimo", 5);
		List<Producto> productos = await _servicio.ObtenerProductosAsync();

		if (productos.Count == 0)
		{
			await DisplayAlert("Inventario vacio", "No hay articulos guardados en la base de datos.", "Aceptar");
			return;
		}

		List<string> avisos = new List<string>();

		foreach (Producto item in productos)
		{
			if (item.Stock == 0)
			{
				item.EstadoImagen = "sello_orm_agotado.png";
				item.ColorTarjeta = Color.FromArgb("#F6DCE0");
				item.ColorBorde = new SolidColorBrush(Color.FromArgb("#8E2A32"));
				avisos.Add($"- {item.Nombre}: AGOTADO (0 uds.)");
			}
			else if (item.Stock < umbral)
			{
				item.EstadoImagen = "sello_orm_critico.png";
				item.ColorTarjeta = Color.FromArgb("#FAECD8");
				item.ColorBorde = new SolidColorBrush(Color.FromArgb("#B8661C"));
				avisos.Add($"- {item.Nombre}: STOCK CRITICO ({item.Stock} uds.)");
			}
			else
			{
				item.EstadoImagen = "sello_orm_ok.png";
				item.ColorTarjeta = Color.FromArgb("#FBF8F1");
				item.ColorBorde = new SolidColorBrush(Color.FromArgb("#2E6B52"));
			}
		}

		ListaProductos.ItemsSource = null;
		ListaProductos.ItemsSource = productos;

		if (avisos.Count > 0)
		{
			string texto = $"Articulos por debajo del umbral ({umbral} uds.):\n\n" + string.Join("\n", avisos);
			await DisplayAlert("Alerta de Inventario", texto, "Aceptar");
		}
		else
		{
			await DisplayAlert("Inventario al dia", $"Todos los articulos tienen al menos {umbral} unidades.", "Aceptar");
		}
	}

	private async void OnEliminarProductoClicked(object sender, EventArgs e)
	{
		if (sender is Button boton && boton.CommandParameter is Producto producto)
		{
			bool confirmar = await DisplayAlert("Confirmar", $"Seguro que quieres borrar {producto.Nombre}?", "Si", "No");
			if (confirmar)
			{
				await _servicio.EliminarProductoAsync(producto);
				await CargarInventarioAsync();
			}
		}
	}
}
