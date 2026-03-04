using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProstaAplikacja.MVC.Entities;

namespace ProstaAplikacja.MVC.Controllers
{
    public class GryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Gry
        public async Task<IActionResult> Index()
        {
            return View(await _context.Gry.ToListAsync());
        }

        // GET: Gry/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gryEntity = await _context.Gry
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gryEntity == null)
            {
                return NotFound();
            }

            return View(gryEntity);
        }

        // GET: Gry/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Gry/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Address,Grade")] GryEntity gryEntity)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gryEntity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(gryEntity);
        }

        // GET: Gry/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gryEntity = await _context.Gry.FindAsync(id);
            if (gryEntity == null)
            {
                return NotFound();
            }
            return View(gryEntity);
        }

        // POST: Gry/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Address,Grade")] GryEntity gryEntity)
        {
            if (id != gryEntity.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gryEntity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GryEntityExists(gryEntity.Id))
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
            return View(gryEntity);
        }

        // GET: Gry/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gryEntity = await _context.Gry
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gryEntity == null)
            {
                return NotFound();
            }

            return View(gryEntity);
        }

        // POST: Gry/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gryEntity = await _context.Gry.FindAsync(id);
            if (gryEntity != null)
            {
                _context.Gry.Remove(gryEntity);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GryEntityExists(int id)
        {
            return _context.Gry.Any(e => e.Id == id);
        }
    }
}
