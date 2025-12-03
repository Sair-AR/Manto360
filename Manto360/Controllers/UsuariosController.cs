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
    public class UsuariosController : ControllerBase
    {
        private readonly FirestoreDb _db;

        public UsuariosController(FirestoreProvider provider)
        {
            _db = provider.GetDb();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            Query query = _db.Collection("Usuarios")
                .WhereEqualTo("Email", login.Email)
                .WhereEqualTo("Password", login.Password);

            QuerySnapshot snapshot = await query.GetSnapshotAsync();

            if (snapshot.Documents.Count == 0)
                return Unauthorized(new { mensaje = "Credenciales incorrectas" });

            var usuario = snapshot.Documents[0].ConvertTo<Usuario>();
            return Ok(usuario);
        }

        [HttpGet("tecnicos")]
        public async Task<IActionResult> GetTecnicos()
        {
            Query query = _db.Collection("Usuarios").WhereEqualTo("Rol", "TECNICO");
            QuerySnapshot snapshot = await query.GetSnapshotAsync();
            var lista = snapshot.Documents.Select(doc => doc.ConvertTo<Usuario>()).ToList();
            return Ok(lista);
        }
        [HttpPost]
        public async Task<IActionResult> CrearUsuario([FromBody] Usuario usuario)
        {
            CollectionReference usuariosRef = _db.Collection("Usuarios");
            Query query = usuariosRef.OrderByDescending(FieldPath.DocumentId).Limit(1);
            QuerySnapshot snapshot = await query.GetSnapshotAsync();

            int siguienteNumero = 1;

            if (snapshot.Documents.Count > 0)
            {
                string ultimoId = snapshot.Documents[0].Id; 

         
                if (ultimoId.StartsWith("USER") && ultimoId.Length > 4)
                {
                    string numeroStr = ultimoId.Substring(4); 
                    if (int.TryParse(numeroStr, out int ultimoNumero))
                    {
                        siguienteNumero = ultimoNumero + 1;
                    }
                }
            }


            string nuevoId = $"USER{siguienteNumero:D4}";
            usuario.Id = nuevoId;

            await usuariosRef.Document(nuevoId).SetAsync(usuario);

            return Created("", new { mensaje = "Usuario creado exitosamente", id = nuevoId });
        }
    }
}