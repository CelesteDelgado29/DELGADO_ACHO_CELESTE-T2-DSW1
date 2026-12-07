using System.ComponentModel.DataAnnotations;

namespace GestionVehiculos.Models;

public class Vehiculo
{
    public int Id { get; set; }

    [Required]
    [StringLength(10)]
    public string Placa { get; set; } = "";

    [Required]
    [StringLength(60)]
    public string Marca { get; set; } = "";

    [Required]
    [StringLength(60)]
    public string Modelo { get; set; } = "";

    [Range(1886, 2100)]
    public int Anio { get; set; }

    [Range(typeof(decimal), "0.01", "99999999.99")]
    public decimal Precio { get; set; }

    [Required]
    [RegularExpression("Disponible|Reservado|Mantenimiento")]
    public string Estado { get; set; } = "Disponible";
}
