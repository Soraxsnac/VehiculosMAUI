using VehiculosMAUI.Models;
using VehiculosMAUI.Services;

namespace VehiculosMAUI.Views;

public partial class ReportarFallaPage : ContentPage
{
    private readonly VehiculoService _service = new VehiculoService();

    public ReportarFallaPage()
    {
        InitializeComponent();
    }

    // Este método se dispara solito cada vez que entras a la pestaña 'Reportar'
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            // Vamos a la API a traer los vehículos guardados
            var listaVehiculos = await _service.GetVehiculosAsync();

            if (listaVehiculos != null && listaVehiculos.Count > 0)
            {
                pckVehiculos.ItemsSource = listaVehiculos;
            }
            else
            {
                // Si entra aquí, es que la tabla 'Vehiculo' en MySQL está vacía
                await DisplayAlert("Aviso", "No hay vehículos registrados. Ve a la pestaña 'Nuevo' primero.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "No se pudo conectar con la API: " + ex.Message, "OK");
        }
    }

    private async void OnEnviarReporteClicked(object sender, EventArgs e)
    {
        // 1. Verificamos que haya seleccionado algo
        var vehiculo = pckVehiculos.SelectedItem as Vehiculo;

        if (vehiculo == null)
        {
            await DisplayAlert("Atención", "Por favor selecciona un vehículo de la lista.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
        {
            await DisplayAlert("Atención", "Escribe la descripción de la falla.", "OK");
            return;
        }

        // 2. Creamos el reporte
        var reporte = new ReporteFalla
        {
            VehiculoId = vehiculo.Id,
            Descripcion = txtDescripcion.Text,
            Fecha = DateTime.Now
        };

        // 3. Enviamos a la API
        bool exito = await _service.SaveReporteAsync(reporte);

        if (exito)
        {
            await DisplayAlert("Éxito", "Reporte de falla enviado correctamente.", "OK");
            txtDescripcion.Text = ""; // Limpiamos el texto
        }
        else
        {
            await DisplayAlert("Error", "No se pudo guardar el reporte. Revisa que la API de Reportes esté creada.", "OK");
        }
    }
}