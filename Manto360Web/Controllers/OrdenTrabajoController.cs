using Microsoft.AspNetCore.Mvc;
using Manto360Web.Models;
using Manto360Web.Service;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Manto360Web.Models.DTO;

namespace Manto360Web.Controllers
{
    public class OrdenTrabajoController : Controller
    {
        private readonly ApiClienteService _apiClienteService;

       
        public OrdenTrabajoController(ApiClienteService apiClienteService)
        {
            _apiClienteService = apiClienteService;
        }
 
        public async Task<IActionResult> Create()
        {
            var tecnicos = await _apiClienteService.GetTecnicosAsync();
            var clientes = await _apiClienteService.GetClientesAsync();

            // Usamos ViewBag para pasar las listas a la vista HTML
            ViewBag.Tecnicos = new SelectList(tecnicos, "Id", "Nombre");
            ViewBag.Clientes = new SelectList(clientes, "Id", "NombreEmpresa");

            return View(); 
        }

        [HttpPost]
        public async Task<IActionResult> Create(OrdenTrabajo orden)
        {
            if (!ModelState.IsValid)
            {
          
                var tecnicos = await _apiClienteService.GetTecnicosAsync();
                var clientes = await _apiClienteService.GetClientesAsync();
                ViewBag.Tecnicos = new SelectList(tecnicos, "Id", "Nombre");
                ViewBag.Clientes = new SelectList(clientes, "Id", "NombreEmpresa");
                return View(orden);
            }


            bool exito = await _apiClienteService.CrearOrdenAsync(orden);

            if (exito)
            {

                TempData["MensajeExito"] = $"¡Orden asignada correctamente! ID: {orden.Id}";
                return RedirectToAction("Index", "Home");
            }

            TempData["MensajeError"] = "Error al crear la orden. Revise la conexión de la API o los datos.";
            return View(orden);
        }
    }
}