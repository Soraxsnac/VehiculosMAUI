using System;

namespace VehiculosMAUI.Models;

public class ReporteFalla
{
    public int Id { get; set; }
    public int VehiculoId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
}