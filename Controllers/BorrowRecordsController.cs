using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using InventoryMvcApp.Data;
using InventoryMvcApp.Models;

namespace InventoryMvcApp.Controllers
{
    public class BorrowRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BorrowRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: BorrowRecords
        public async Task<IActionResult> Index()
        {
            var records = await _context.BorrowRecords
                .Include(b => b.Borrower)
                .Include(b => b.Equipment)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();

            return View(records);
        }

        // GET: BorrowRecords/Create
        public IActionResult Create()
        {
            ViewBag.BorrowerId = new SelectList(
                _context.Borrowers, "Id", "FullName");

            ViewBag.EquipmentId = new SelectList(
                _context.Equipments, "Id", "ItemName");

            return View();
        }

        // POST: BorrowRecords/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BorrowRecord borrowRecord)
        {
            // Check borrower
            var borrower = await _context.Borrowers
                .FindAsync(borrowRecord.BorrowerId);

            if (borrower == null)
            {
                ModelState.AddModelError(
                    "BorrowerId", "Please select a valid borrower.");
            }

            // Check equipment
            var equipment = await _context.Equipments
                .FindAsync(borrowRecord.EquipmentId);

            if (equipment == null)
            {
                ModelState.AddModelError(
                    "EquipmentId", "Please select valid equipment.");
            }
            else
            {
                if (!equipment.IsOperational)
                {
                    ModelState.AddModelError(
                        "EquipmentId", "This equipment is not operational.");
                }

                if (borrowRecord.Quantity < 1)
                {
                    ModelState.AddModelError(
                        "Quantity", "Quantity must be at least 1.");
                }
                else if (equipment.AvailableStock < borrowRecord.Quantity)
                {
                    ModelState.AddModelError(
                        "Quantity", "Not enough available stock.");
                }
            }

            if (ModelState.IsValid)
            {
                equipment!.AvailableStock -= borrowRecord.Quantity;

                borrowRecord.BorrowDate = DateTime.Today;
                borrowRecord.IsReturned = false;

                _context.BorrowRecords.Add(borrowRecord);

                await _context.SaveChangesAsync();

                TempData["Success"] = "Borrow record created successfully.";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.BorrowerId = new SelectList(
                _context.Borrowers,
                "Id",
                "FullName",
                borrowRecord.BorrowerId);

            ViewBag.EquipmentId = new SelectList(
                _context.Equipments,
                "Id",
                "ItemName",
                borrowRecord.EquipmentId);

            return View(borrowRecord);
        }

        // POST: BorrowRecords/Return/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var record = await _context.BorrowRecords
                .Include(b => b.Equipment)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (record == null)
            {
                return NotFound();
            }

            if (!record.IsReturned)
            {
                record.Equipment.AvailableStock += record.Quantity;
                record.IsReturned = true;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Equipment returned successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
