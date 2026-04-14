using System.Net.Http.Json;
using VehiculosMAUI.Models;
using System.Collections.ObjectModel;

namespace VehiculosMAUI.Services;

public class VehiculoService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl = "http://localhost:5256/api";

    public VehiculoService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<ObservableCollection<CatMarca>> GetMarcasAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ObservableCollection<CatMarca>>($"{_baseUrl}/CatMarcas")
                   ?? new ObservableCollection<CatMarca>();
        }
        catch { return new ObservableCollection<CatMarca>(); }
    }

    
    public async Task<bool> SaveMarcaAsync(CatMarca marca)
    {
        try
        {
            var res = await _httpClient.PostAsJsonAsync($"{_baseUrl}/CatMarcas", marca);
            return res.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<ObservableCollection<Vehiculo>> GetVehiculosAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ObservableCollection<Vehiculo>>($"{_baseUrl}/Vehiculo")
                   ?? new ObservableCollection<Vehiculo>();
        }
        catch { return new ObservableCollection<Vehiculo>(); }
    }

    public async Task<bool> SaveVehiculoAsync(Vehiculo vehiculo)
    {
        try
        {
            var res = await _httpClient.PostAsJsonAsync($"{_baseUrl}/Vehiculo", vehiculo);
            return res.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> SaveReporteAsync(ReporteFalla reporte)
    {
        try
        {
            var res = await _httpClient.PostAsJsonAsync($"{_baseUrl}/ReporteFalla", reporte);
            return res.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}