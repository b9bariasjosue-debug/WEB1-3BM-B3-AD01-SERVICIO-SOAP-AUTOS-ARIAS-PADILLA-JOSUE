using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutosSOAP.Models
{
    [Table("TBL_VEHICULOS")]
    public class Vehiculo
    {
        [Key]
        public int IdVehiculo { get; set; }

        public string Placa { get; set; } = string.Empty;

        public string Marca { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;

        public int Anio { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        public bool Estado { get; set; }

        public int IdCategoria { get; set; }

        public Categoria? Categoria { get; set; }
    }
}