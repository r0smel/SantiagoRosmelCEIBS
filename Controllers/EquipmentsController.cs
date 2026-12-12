
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryMvcApp.Data;
using InventoryMvcApp.Models;

namespace InventoryMvcApp.Controllers
{
    public class EquipmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EquipmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Equipments
        public async Task<IActionResult> Index(string searchString, int? categoryId)
        {
            var equipments = _context.Equipments
                .Include(e => e.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                equipments = equipments.Where(e =>
                    e.ItemName.Contains(searchString) ||
                    e.AssetTag.Contains(searchString));
            }

            if (categoryId.HasValue)
            {
                equipments = equipments.Where(e =>
                    e.CategoryId == categoryId.Value);
            }

            ViewBag.Categories = new SelectList(
                _context.Categories, "Id", "Name", categoryId);

            ViewBag.SearchString = searchString;
            ViewBag.SelectedCategory = categoryId;

            return View(await equipments.ToListAsync());
        }

        // GET: Equipments/Create
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(
                _context.Categories, "Id", "Name");

            return View();
        }

        // POST: Equipments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Equipment equipment)
        {
            // Check whether the asset tag already exists
            bool assetTagExists = await _context.Equipments
                .AnyAsync(e => e.AssetTag == equipment.AssetTag);

            if (assetTagExists)
            {
                ModelState.AddModelError(
                    "AssetTag", "This Asset Tag already exists.");
            }

            // Check available stock
            if (equipment.AvailableStock > equipment.TotalQuantity)
            {
                ModelState.AddModelError(
                    "AvailableStock",
                    "Available Stock cannot exceed Total Quantity.");
            }

            // Check whether the selected category exists
            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == equipment.CategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    "CategoryId", "Please select a valid category.");
            }

            if (ModelState.IsValid)
            {
                _context.Equipments.Add(equipment);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(
                _context.Categories,
                "Id",
                "Name",
                equipment.CategoryId);

            return View(equipment);
        }

        // GET: Equipments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipments.FindAsync(id);

            if (equipment == null)
            {
                return NotFound();
            }

            ViewBag.CategoryId = new SelectList(
                _context.Categories,
                "Id",
                "Name",
                equipment.CategoryId);

            return View(equipment);
        }

        // POST: Equipments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Equipment equipment)
        {
            if (id != equipment.Id)
            {
                return NotFound();
            }

            bool assetTagExists = await _context.Equipments
                .AnyAsync(e => e.AssetTag == equipment.AssetTag
                    && e.Id != equipment.Id);

            if (assetTagExists)
            {
                ModelState.AddModelError(
                    "AssetTag", "This Asset Tag already exists.");
            }

            if (equipment.AvailableStock > equipment.TotalQuantity)
            {
                ModelState.AddModelError(
                    "AvailableStock",
                    "Available Stock cannot exceed Total Quantity.");
            }

            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == equipment.CategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    "CategoryId", "Please select a valid category.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(equipment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Equipments.Any(e => e.Id == equipment.Id))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(
                _context.Categories,
                "Id",
                "Name",
                equipment.CategoryId);

            return View(equipment);
        }

        // GET: Equipments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var equipment = await _context.Equipments
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipment == null)
            {
                return NotFound();
            }

            return View(equipment);
        }

        // POST: Equipments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var equipment = await _context.Equipments.FindAsync(id);

            if (equipment != null)
            {
                bool hasBorrowRecords = await _context.BorrowRecords
                    .AnyAsync(b => b.EquipmentId == id);

                if (hasBorrowRecords)
                {
                    TempData["Error"] =
                        "Cannot delete equipment with existing borrow records.";
                }
                else
                {
                    _context.Equipments.Remove(equipment);
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
