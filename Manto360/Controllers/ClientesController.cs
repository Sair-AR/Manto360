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
    public class ClientesController : ControllerBase
    {
        private readonly FirestoreDb _db;

        public ClientesController(FirestoreProvider provider)
        {
            _db = provider.GetDb();
        }

        [HttpGet]
        public async Task<IActionResult> GetClientes()
        {
            QuerySnapshot snapshot = await _db.Collection("Clientes").GetSnapshotAsync();
            var lista = snapshot.Documents.Select(doc => doc.ConvertTo<Cliente>()).ToList();
            return Ok(lista);
        }


        [HttpPost]
        public async Task<IActionResult> CrearCliente([FromBody] Cliente cliente)
        {
            CollectionReference clientesRef = _db.Collection("Clientes");

            Query query = clientesRef.OrderByDescending(FieldPath.DocumentId).Limit(1);
            QuerySnapshot snapshot = await query.GetSnapshotAsync();

            int siguienteNumero = 1;

            if (snapshot.Documents.Count > 0)
            {
                string ultimoId = snapshot.Documents[0].Id; 
                if (ultimoId.StartsWith("CLI") && ultimoId.Length > 3)
                {
                    string numeroStr = ultimoId.Substring(3);
                    if (int.TryParse(numeroStr, out int ultimoNumero))
                    {
                        siguienteNumero = ultimoNumero + 1;
                    }
                }
            }

            string nuevoId = $"CLI{siguienteNumero:D4}";
            cliente.Id = nuevoId;
            await clientesRef.Document(nuevoId).SetAsync(cliente);

            return Created("", new { mensaje = "Cliente registrado", id = nuevoId });
        }
    }
}