using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DEC3MI_STORE.Config;
using DEC3MI_STORE.Models;

namespace DEC3MI_STORE.Controllers
{
    public class VentaDetalleModelsController : Controller
    {
        private readonly StoreAppContext _context;

        public VentaDetalleModelsController(StoreAppContext context)
        {
            _context = context;
        }

        // GET: VentaDetalleModels
        public async Task<IActionResult> Index()
        {
            var storeAppContext = _context.DetallesVentas.Include(v => v.Producto).Include(v => v.Venta);
            return View(await storeAppContext.ToListAsync());
        }

        // GET: VentaDetalleModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ventaDetalleModels = await _context.DetallesVentas
                .Include(v => v.Producto)
                .Include(v => v.Venta)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ventaDetalleModels == null)
            {
                return NotFound();
            }

            return View(ventaDetalleModels);
        }

        // GET: VentaDetalleModels/Create
        public IActionResult Create()
        {
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre");
            ViewData["VentaId"] = new SelectList(_context.Ventas, "Id", "Cliente");
            return View();
        }

        // POST: VentaDetalleModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,VentaId,ProductoId,Cantidad,PrecioUnitario")] VentaDetalleModels ventaDetalleModels)
        {
            //if (ModelState.IsValid)
            //{
                _context.Add(ventaDetalleModels);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
           // }
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", ventaDetalleModels.ProductoId);
            ViewData["VentaId"] = new SelectList(_context.Ventas, "Id", "Cliente", ventaDetalleModels.VentaId);
            return View(ventaDetalleModels);
        }

        // GET: VentaDetalleModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ventaDetalleModels = await _context.DetallesVentas.FindAsync(id);
            if (ventaDetalleModels == null)
            {
                return NotFound();
            }
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", ventaDetalleModels.ProductoId);
            ViewData["VentaId"] = new SelectList(_context.Ventas, "Id", "Cliente", ventaDetalleModels.VentaId);
            return View(ventaDetalleModels);
        }

        // POST: VentaDetalleModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,VentaId,ProductoId,Cantidad,PrecioUnitario")] VentaDetalleModels ventaDetalleModels)
        {
            if (id != ventaDetalleModels.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ventaDetalleModels);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VentaDetalleModelsExists(ventaDetalleModels.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductoId"] = new SelectList(_context.Productos, "Id", "Nombre", ventaDetalleModels.ProductoId);
            ViewData["VentaId"] = new SelectList(_context.Ventas, "Id", "Cliente", ventaDetalleModels.VentaId);
            return View(ventaDetalleModels);
        }

        // GET: VentaDetalleModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ventaDetalleModels = await _context.DetallesVentas
                .Include(v => v.Producto)
                .Include(v => v.Venta)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ventaDetalleModels == null)
            {
                return NotFound();
            }

            return View(ventaDetalleModels);
        }

        // POST: VentaDetalleModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ventaDetalleModels = await _context.DetallesVentas.FindAsync(id);
            if (ventaDetalleModels != null)
            {
                _context.DetallesVentas.Remove(ventaDetalleModels);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VentaDetalleModelsExists(int id)
        {
            return _context.DetallesVentas.Any(e => e.Id == id);
        }
    }
}
