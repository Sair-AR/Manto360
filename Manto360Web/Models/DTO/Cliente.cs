namespace Manto360Web.Models.DTO
{
    public class Cliente
    {
        public string Id { get; set; }
        public string NombreEmpresa { get; set; } // Nombre que se mostrará en el dropdown
        public string Direccion { get; set; }
        // Agrega otras propiedades que tu API devuelva (Latitud, Longitud, etc.)
    }
}
