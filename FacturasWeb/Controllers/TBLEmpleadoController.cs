using System.Threading.Tasks;
using FacturasWeb.Data;
using FacturasWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacturasWeb.Controllers
{
    public class TBLEmpleadoController : Controller
    {
        private readonly AppDbContext _context;

        public TBLEmpleadoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TBLEmpleado
        public async Task<IActionResult> Index()
        {
            var list = await _context.Empleados.AsNoTracking().ToListAsync();
            return View(list);
        }

        // GET: TBLEmpleado/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.Id == id);
            if (empleado == null) return NotFound();
            return View(empleado);
        }

        // GET: TBLEmpleado/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TBLEmpleado/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Documento,Telefono,Correo")] Empleado empleado)
        {
            if (ModelState.IsValid)
            {
                _context.Add(empleado);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(empleado);
        }

        // GET: TBLEmpleado/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null) return NotFound();
            return View(empleado);
        }

        // POST: TBLEmpleado/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Documento,Telefono,Correo")] Empleado empleado)
        {
            if (id != empleado.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(empleado);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Empleados.AnyAsync(e => e.Id == id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(empleado);
        }

        // GET: TBLEmpleado/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var empleado = await _context.Empleados.FirstOrDefaultAsync(e => e.Id == id);
            if (empleado == null) return NotFound();
            return View(empleado);
        }

        // POST: TBLEmpleado/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado != null)
            {
                _context.Empleados.Remove(empleado);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}