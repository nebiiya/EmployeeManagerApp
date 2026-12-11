using EmployeeManagerApp.Data;
using EmployeeManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagerApp.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructor injection — ApplicationDbContext is resolved from the DI
        // container registered in Program.cs.
        public EquipmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Equipment
        public async Task<IActionResult> Index()
        {
            var equipment = await _context.Equipments
                .AsNoTracking()
                .OrderBy(e => e.ItemName)
                .ToListAsync();

            return View(equipment);
        }

        // GET: /Equipment/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Equipment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ItemName,Category,Price")] Equipment equipment)
        {
            if (!ModelState.IsValid)
            {
                return View(equipment);
            }

            _context.Add(equipment);
            await _context.SaveChangesAsync();

            TempData["StatusMessage"] = $"\"{equipment.ItemName}\" was added.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Equipment/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipments.FindAsync(id);

            if (equipment is null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        // POST: /Equipment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,ItemName,Category,Price")] Equipment equipment)
        {
            if (id != equipment.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(equipment);
            }

            try
            {
                _context.Update(equipment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await EquipmentExistsAsync(equipment.Id))
                {
                    return NotFound();
                }

                throw;
            }

            TempData["StatusMessage"] = $"\"{equipment.ItemName}\" was updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Equipment/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipments
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipment is null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        // POST: /Equipment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);

            if (equipment is not null)
            {
                _context.Equipments.Remove(equipment);
                await _context.SaveChangesAsync();
                TempData["StatusMessage"] = $"\"{equipment.ItemName}\" was deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> EquipmentExistsAsync(int id)
        {
            return await _context.Equipments.AnyAsync(e => e.Id == id);
        }
    }
}
