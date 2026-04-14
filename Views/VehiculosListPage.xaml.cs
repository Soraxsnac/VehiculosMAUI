using VehiculosMAUI.Models;
using VehiculosMAUI.Services;
using System.Collections.ObjectModel;

namespace VehiculosMAUI.Views;

public partial class VehiculosListPage : ContentPage
{
    private readonly VehiculoService _service = new VehiculoService();

    public VehiculosListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarVehiculos();
    }

    private async Task CargarVehiculos()
    {
        try
        {
            var vehiculos = await _service.GetVehiculosAsync();
            if (vehiculos != null)
            {
                // Este nombre DEBE existir en el XAML anterior
                cvVehiculos.ItemsSource = vehiculos;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "No se pudo conectar con la API: " + ex.Message, "OK");
        }
    }

    private async void OnNuevoClicked(object sender, EventArgs e)
    {
        // Esto te lleva a la página de registro
        await Navigation.PushAsync(new RegistrarVehiculoPage());
    }
}