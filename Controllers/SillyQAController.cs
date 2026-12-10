using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SillyQAWebApp.Data;
using SillyQAWebApp.Models;

namespace SillyQAWebApp.Controllers
{
    public class SillyQAController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SillyQAController(ApplicationDbContext context)
        {
            _context = context;
        }

        // URL: /SillyQA/Index
        public async Task<IActionResult> Index()
        {
            return View(await _context.SillyQA.ToListAsync());
        }

        // URL: /SillyQA/SillyQASearch
        public IActionResult SillyQASearch()
        {
            return View();
        }

        // URL: POST /SillyQA/ShowSillyQASearchResults
        [HttpPost]
        public async Task<IActionResult> ShowSillyQASearchResults(string searchPhrase)
        {
            return View("Index", await _context.SillyQA.Where(
                item => item.SillyQuestion.Contains(searchPhrase)).ToListAsync());
        }

        // URL: /SillyQA/Details/{id}
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sillyQA = await _context.SillyQA
                .FirstOrDefaultAsync(item => item.Id == id);
            if (sillyQA == null)
            {
                return NotFound();
            }

            return View(sillyQA);
        }

        // URL: /SillyQA/Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // URL: POST /SillyQA/Create
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SillyQuestion,SillyAnswer")] SillyQA sillyQA)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sillyQA);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sillyQA);
        }

        // URL: /SillyQA/Edit/{id}
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sillyQA = await _context.SillyQA.FindAsync(id);
            if (sillyQA == null)
            {
                return NotFound();
            }
            return View(sillyQA);
        }

        // URL: POST /SillyQA/Edit/{id}
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,SillyQuestion,SillyAnswer")] SillyQA sillyQA)
        {
            if (id != sillyQA.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sillyQA);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SillyQAExists(sillyQA.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(sillyQA);
        }

        // URL: /SillyQA/Delete/{id}
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sillyQA = await _context.SillyQA
                .FirstOrDefaultAsync(item => item.Id == id);
            if (sillyQA == null)
            {
                return NotFound();
            }

            return View(sillyQA);
        }

        // URL: POST /SillyQA/Delete/{id}
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var sillyQA = await _context.SillyQA.FindAsync(id);
            if (sillyQA != null)
            {
                _context.SillyQA.Remove(sillyQA);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SillyQAExists(int? id)
        {
            return _context.SillyQA.Any(item => item.Id == id);
        }
    }
}
