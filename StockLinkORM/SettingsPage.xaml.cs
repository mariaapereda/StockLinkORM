namespace StockLinkORM;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		int umbralGuardado = Preferences.Get("UmbralStockMinimo", 5);
		EntryUmbral.Text = umbralGuardado.ToString();
		LblEstadoGuardado.Text = string.Empty;
	}

	private async void OnGuardarAjusteClicked(object sender, EventArgs e)
	{
		string texto = EntryUmbral.Text?.Trim() ?? string.Empty;

		if (!int.TryParse(texto, out int nuevoUmbral) || nuevoUmbral < 1)
		{
			await DisplayAlert("Aviso", "Introduce un numero entero mayor o igual a 1.", "Aceptar");
			return;
		}

		Preferences.Set("UmbralStockMinimo", nuevoUmbral);
		LblEstadoGuardado.Text = $"Umbral guardado correctamente: {nuevoUmbral} unidades.";
		await DisplayAlert("Ajuste guardado", $"El nuevo umbral minimo es de {nuevoUmbral} unidades.", "Aceptar");
	}
}
