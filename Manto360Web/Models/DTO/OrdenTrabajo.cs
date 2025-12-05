using System.ComponentModel.DataAnnotations;

namespace Manto360Web.Models
{
    public class OrdenTrabajo
    {

        public string Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        public string ClienteId { get; set; } 

        [Required(ErrorMessage = "Debe asignar un técnico.")]
        public string TecnicoId { get; set; } // ID del Técnico asignado

        [DataType(DataType.Date)]
        [Display(Name = "Fecha Programada")]
        public DateTime FechaProgramada { get; set; } = DateTime.Now;

        public string Estado { get; set; } = "Pendiente"; // Estado inicial

        // Agrega otras propiedades necesarias como la ubicación, comentarios, etc.
    }
}