using System.ComponentModel.DataAnnotations;

namespace FacturasWeb.Models
{
    public class Empleado
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(50)]
        public string Documento { get; set; } = string.Empty;

        [StringLength(50)]
        public string Telefono { get; set; } = string.Empty;

        [EmailAddress, StringLength(100)]
        public string Correo { get; set; } = string.Empty;
    }
}