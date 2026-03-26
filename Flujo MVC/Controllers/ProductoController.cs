using Flujo_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Flujo_MVC.Controllers
{
    public class ProductoController : Controller
    {
        public static List<Producto> _productos = new List<Producto>
        {
                new Producto { Id = 1, Nombre = "Laptop", Precio = 800.00 },
                new Producto { Id = 2, Nombre = "TV", Precio = 400.00 },
                new Producto { Id = 3, Nombre = "Mouse", Precio = 10.00 },
                new Producto { Id = 4, Nombre = "Teclado", Precio = 20.00 },
                new Producto { Id = 5, Nombre = "Monitor", Precio = 150.00 },
                new Producto { Id = 6, Nombre = "Audífonos", Precio = 30.00 },
                new Producto { Id = 7, Nombre = "Webcam", Precio = 25.00 },
                new Producto { Id = 8, Nombre = "Impresora", Precio = 120.00 },
                new Producto { Id = 9, Nombre = "USB 32GB", Precio = 8.00 },
                new Producto { Id = 10, Nombre = "Disco Duro", Precio = 90.00 }
         };
        public IActionResult Index()
        {
            return View(_productos);
        }

        //GET: ProductoController Delete
        public IActionResult Detalle(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);
                if(producto == null)
                {
                return NotFound();
                }
                return View(producto);
                        }

        public ActionResult Delete(int id) { 
        var producto = _productos.FirstOrDefault(p=>p.Id == id);
            if (producto == null)
            {  return NotFound(); }
            return View(producto);
                }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id,  Producto producto)
        {
            try
            {
                var productoEliminar = _productos.FirstOrDefault(p => p.Id == id);
                if (productoEliminar == null)
                {
                    return NotFound();
                }

                _productos.Remove(productoEliminar);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(producto);
            }
        }


        //Create
        public IActionResult Create()
        {
            return View();
        }

        //Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producto producto)
        {
            try
            {
                producto.Id = _productos.Max(p => p.Id) + 1;
                _productos.Add(producto);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(producto);
            }
        }


        //Update
        public IActionResult Update(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int id, Producto producto)
        {
            try
            {
                var productoEditar = _productos.FirstOrDefault(p => p.Id == id);

                if (productoEditar == null)
                {
                    return NotFound();
                }

                productoEditar.Nombre = producto.Nombre;
                productoEditar.Precio = producto.Precio;

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(producto);
            }
        }
    }
}
