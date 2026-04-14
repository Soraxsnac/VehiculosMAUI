using VehiculosMAUI.Models;
using VehiculosMAUI.Services;

namespace VehiculosMAUI.Views;

public partial class RegistrarVehiculoPage : ContentPage
{
    private readonly VehiculoService _service = new VehiculoService();

    public RegistrarVehiculoPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarMarcas();
    }

    // Lo separamos en un método para poder llamarlo cuando agreguemos una marca nueva
    private async Task CargarMarcas()
    {
        var marcas = await _service.GetMarcasAsync();
        pckMarca.ItemsSource = marcas;
    }

    // NUEVO MÉTODO: La ventanita emergente para agregar la marca
    private async void OnAgregarMarcaClicked(object sender, EventArgs e)
    {
        // Abrimos un popup pidiendo el nombre
        string nuevaMarca = await DisplayPromptAsync("Nueva Marca", "¿Qué marca deseas agregar?", "Guardar", "Cancelar", "Ej. Tesla");

        if (!string.IsNullOrWhiteSpace(nuevaMarca))
        {
            var marca = new CatMarca { Marca = nuevaMarca };
            bool exito = await _service.SaveMarcaAsync(marca);

            if (exito)
            {
                await DisplayAlert("Éxito", "Marca agregada correctamente. Ya puedes seleccionarla.", "OK");
                await CargarMarcas(); // Recargamos la lista mágicamente
            }
            else
            {
                await DisplayAlert("Error", "No se pudo guardar la marca. Revisa la API.", "OK");
            }
        }
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        var marca = pckMarca.SelectedItem as CatMarca;
        if (marca == null)
        {
            await DisplayAlert("Atención", "Selecciona una marca de la lista o agrega una nueva.", "OK");
            return;
        }

        try
        {
            var nuevo = new Vehiculo
            {
                Placas = txtPlaca.Text,
                Modelo = txtModelo.Text,
                MarcaId = marca.Id,
                Year = txtAnio.Text
            };

            bool exito = await _service.SaveVehiculoAsync(nuevo);
            if (exito)
            {
                await DisplayAlert("Éxito", "Vehículo guardado correctamente", "OK");
                await Navigation.PopAsync();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}