using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Google.Cloud.Firestore;
using Manto360.Models;
using Manto360.Service;
using Microsoft.AspNetCore.Mvc;

namespace Manto360.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdenesController : ControllerBase
    {
        private readonly FirestoreDb _db;

        public OrdenesController(FirestoreProvider provider)
        {
            _db = provider.GetDb();
        }

        [HttpPost]
        public async Task<IActionResult> CrearOrden([FromBody] OrdenTrabajo orden)
        {
            CollectionReference ordenesRef = _db.Collection("OrdenesTrabajo");
            Query query = ordenesRef.OrderByDescending(FieldPath.DocumentId).Limit(1);
            QuerySnapshot snapshot = await query.GetSnapshotAsync();

            int siguienteNumero = 1;

            if (snapshot.Documents.Count > 0)
            {
                string ultimoId = snapshot.Documents[0].Id;
                if (ultimoId.StartsWith("OT") && ultimoId.Length > 2)
                {
                    string numeroStr = ultimoId.Substring(2);
                    if (int.TryParse(numeroStr, out int ultimoNumero))
                    {
                        siguienteNumero = ultimoNumero + 1;
                    }
                }
            }

            string nuevoId = $"OT{siguienteNumero:D4}";
            orden.Id = nuevoId;
            orden.Estado = "PENDIENTE";

            var offsetPeru = TimeSpan.FromHours(-5);
            var fechaLimpia = DateTime.SpecifyKind(orden.FechaProgramada, DateTimeKind.Unspecified);
            var fechaPeru = new DateTimeOffset(fechaLimpia, offsetPeru);
            orden.FechaProgramada = fechaPeru.UtcDateTime;

            await ordenesRef.Document(nuevoId).SetAsync(orden);

            return Created("", new { mensaje = "Orden asignada", id = nuevoId });
        }

        [HttpGet("tecnico/{tecnicoId}")]
        public async Task<IActionResult> GetOrdenesPorTecnico(string tecnicoId)
        {
            Query query = _db.Collection("OrdenesTrabajo")
                             .WhereEqualTo("TecnicoId", tecnicoId)
                             .WhereEqualTo("Estado", "PENDIENTE");

            QuerySnapshot snapshot = await query.GetSnapshotAsync();
            var lista = new List<OrdenTrabajo>();

            foreach (var doc in snapshot.Documents)
            {
                if (doc.Exists)
                {
                    lista.Add(doc.ConvertTo<OrdenTrabajo>());
                }
            }

            return Ok(lista);
        }

        [HttpPut("finalizar/{id}")]
        public async Task<IActionResult> FinalizarOrden(string id, [FromBody] OrdenTrabajo datosCierre)
        {
            DocumentReference docRef = _db.Collection("OrdenesTrabajo").Document(id);
            DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

            if (!snapshot.Exists) return NotFound("La orden no existe");

            var updates = new Dictionary<string, object>
            {
                { "Estado", "FINALIZADA" },
                { "ReporteTecnico", datosCierre.ReporteTecnico },
                { "FechaFinReal", DateTime.UtcNow }
            };

            await docRef.UpdateAsync(updates);

            return Ok(new { mensaje = "Orden finalizada correctamente" });
        }
    }
}