using VehiculosMAUI.Models;
using VehiculosMAUI.Services;
using System.Collections.ObjectModel;

namespace VehiculosMAUI;

public partial class MainPage : ContentPage
{
    // Usamos el servicio que ya configuramos con 10.0.2.2
    private readonly VehiculoService _vehiculoService = new VehiculoService();

    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnCargarClicked(object sender, EventArgs e)
    {
        try
        {
            BtnCargar.IsEnabled = false;
            BtnCargar.Text = "Conectando...";

            // Llamada a la API
            var datos = await _vehiculoService.GetVehiculosAsync();

            if (datos != null && datos.Count > 0)
            {
                ListaVehiculos.ItemsSource = datos;
            }
            else
            {
                await DisplayAlert("API UG", "La conexión fue exitosa pero la base de datos está vacía o la API no respondió datos.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo conectar: {ex.Message}", "OK");
        }
        finally
        {
            BtnCargar.IsEnabled = true;
            BtnCargar.Text = "🔄 Cargar Datos de API";
        }
    }
}