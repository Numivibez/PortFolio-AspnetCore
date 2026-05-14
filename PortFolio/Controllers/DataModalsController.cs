using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspNetCoreGeneratedDocument;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PortFolio.Data;
using PortFolio.Models;
using PortFolio.Services;

namespace PortFolio.Controllers
{
    public class DataModalsController : Controller
    {
        private readonly StoreDbContext _context;
        private readonly IEmailService _emailService;

        public DataModalsController(StoreDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: DataModals
        public async Task<IActionResult> Index()
        {
            return View(await _context.DataModals.ToListAsync());
        }

        // GET: DataModals/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dataModal = await _context.DataModals
                .FirstOrDefaultAsync(m => m.Id == id);
            if (dataModal == null)
            {
                return NotFound();
            }

            return View(dataModal);
        }

        // GET: DataModals/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DataModals/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Email,Mobile,Message")] DataModal dataModal)
        {
            if (ModelState.IsValid)
            {
                _context.Add(dataModal);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Your Request Has Been Submitted Successfully, We Will Get Back To You Soon";
                //return RedirectToAction(nameof(Index));
                return RedirectToAction("Index", "Home");

            }
            //return View(dataModal);
            return View(dataModal);
        }

        // GET: DataModals/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dataModal = await _context.DataModals.FindAsync(id);
            if (dataModal == null)
            {
                return NotFound();
            }
            return View(dataModal);
        }

        // POST: DataModals/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Mobile,Message")] DataModal dataModal)
        {
            if (id != dataModal.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(dataModal);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DataModalExists(dataModal.Id))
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
            return View(dataModal);
        }

        // GET: DataModals/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dataModal = await _context.DataModals
                .FirstOrDefaultAsync(m => m.Id == id);
            if (dataModal == null)
            {
                return NotFound();
            }

            return View(dataModal);
        }

        // POST: DataModals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dataModal = await _context.DataModals.FindAsync(id);
            if (dataModal != null)
            {
                _context.DataModals.Remove(dataModal);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DataModalExists(int id)
        {
            return _context.DataModals.Any(e => e.Id == id);
        }
    }
}
