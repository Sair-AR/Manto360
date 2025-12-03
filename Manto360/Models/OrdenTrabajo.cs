using Google.Cloud.Firestore;
using System;

namespace Manto360.Models
{
    [FirestoreData]
    public class OrdenTrabajo
    {
        [FirestoreDocumentId]
        public string Id { get; set; }


        [FirestoreProperty]
        public string ClienteId { get; set; } 

        [FirestoreProperty]
        public string TecnicoId { get; set; } 

        [FirestoreProperty]
        public string Titulo { get; set; }

        [FirestoreProperty]
        public string Descripcion { get; set; }

        [FirestoreProperty]
        public DateTime FechaProgramada { get; set; }

        [FirestoreProperty]
        public string Estado { get; set; } // "PENDIENTE", "FINALIZADA"

  
        [FirestoreProperty]
        public string ReporteTecnico { get; set; }

        [FirestoreProperty]
        public DateTime? FechaFinReal { get; set; }
    }
}
