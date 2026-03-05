using Microsoft.AspNetCore.Mvc;
using TiendaWeb.Models;
using System.Collections.Generic;
using System.Linq;

namespace TiendaWeb.Controllers
{
    // Se recomienda usar ProductoController (singular) para coincidir con la carpeta Views/Producto/
    public class ProductoController : Controller
    {
        // Base de datos simulada coincidente con el laboratorio
        private static readonly List<Producto> _productos = new List<Producto>()
        {
            new Producto { Id = 1, Nombre = "Teclado Mecánico", Precio = 2500, Stock = 10 },
            new Producto { Id = 2, Nombre = "Monitor 27\"",     Precio = 15000, Stock = 5 },
            new Producto { Id = 3, Nombre = "Mouse Inalámbrico", Precio = 800, Stock = 25 },
        };

        // 1️⃣ LISTAR PRODUCTOS (GET: /Producto)
        public IActionResult Index()
        {
            return View(_productos); // Pasa la lista a la vista Index.cshtml
        }

        // 2️⃣ MOSTRAR FORMULARIO DE CREACIÓN (GET: /Producto/Crear)
        public IActionResult Crear()
        {
            return View(); // Busca Views/Producto/Crear.cshtml
        }

        // 3️⃣ PROCESAR CREACIÓN (POST: /Producto/Crear)
        [HttpPost]
        [ValidateAntiForgeryToken] // Protección CSRF requerida
        public IActionResult Crear(Producto modelo)
        {
            if (!ModelState.IsValid) // Validación basada en Data Annotations
            {
                return View(modelo);
            }

            // Lógica de ID sugerida en el mandato
            modelo.Id = _productos.Max(p => p.Id) + 1;
            _productos.Add(modelo);

            // Mensaje de éxito opcional pero recomendado en el texto
            TempData["Exito"] = $"Producto '{modelo.Nombre}' creado exitosamente.";

            return RedirectToAction("Index");
        }

        // 4️⃣ VER DETALLE (GET: /Producto/Detalle/1)
        public IActionResult Detalle(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);

            if (producto == null)
            {
                return NotFound($"Producto con id={id} no encontrado");
            }

            return View(producto); // Busca Views/Producto/Detalle.cshtml
        }
    }
}