using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace practica.Models
{
    [Table("Usuarios")]
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        [StringLength(256)]
        public string Contrasena { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string PrimerApellido { get; set; } = string.Empty;

        [StringLength(100)]
        public string? SegundoApellido { get; set; }

        [StringLength(20)]
        public string TipoDocumento { get; set; } = "DNI";

        [StringLength(20)]
        public string? NumeroDocumento { get; set; }

        public DateTime? FechaNacimiento { get; set; }

        [StringLength(50)]
        public string Nacionalidad { get; set; } = "Peruana";

        [StringLength(20)]
        public string? Sexo { get; set; }

        [StringLength(150)]
        public string? CorreoElectronico { get; set; }

        [StringLength(20)]
        public string? TelefonoPrincipal { get; set; }

        [StringLength(20)]
        public string? TelefonoSecundario { get; set; }

        [StringLength(50)]
        public string? TipoContratacion { get; set; }

        [StringLength(100)]
        public string? Cargo { get; set; }

        [StringLength(150)]
        public string? Dependencia { get; set; }

        [StringLength(150)]
        public string? CorreoInstitucional { get; set; }

        public int IntentosLogin { get; set; } = 0;

        public DateTime? BloqueadoHasta { get; set; }

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? UltimoAcceso { get; set; }

        // Computed properties
        [NotMapped]
        public string NombreCompleto => $"{PrimerApellido} {SegundoApellido}, {Nombres}".Trim();

        [NotMapped]
        public bool EstaBloqueado => BloqueadoHasta.HasValue && BloqueadoHasta.Value > DateTime.Now;
    }
}
