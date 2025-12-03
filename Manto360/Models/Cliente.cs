using Google.Cloud.Firestore;

namespace Manto360.Models
{
    [FirestoreData]
    public class Cliente
    {
        [FirestoreDocumentId]
        public string Id { get; set; }

        [FirestoreProperty]
        public string NombreEmpresa { get; set; }

        [FirestoreProperty]
        public string Direccion { get; set; }

        // Opcionales para mapa
        [FirestoreProperty]
        public string? Latitud { get; set; }

        [FirestoreProperty]
        public string? Longitud { get; set; }
    }
}
