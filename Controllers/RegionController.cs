using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class RegionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RegionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Region
        public async Task<IActionResult> Index()
        {
            return View(await _context.Regions.ToListAsync());
        }

        // GET: /Region/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Region/Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateRegionRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var region = new Region { Name = request.Name };
            _context.Regions.Add(region);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // GET: /Region/Edit/1
        public async Task<IActionResult> Edit(int id)
        {
            var region = await _context.Regions.FindAsync(id);
            if (region == null)
                return NotFound();

            return View(region);
        }

        // POST: /Region/Edit/1
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Region request)
        {
            var region = await _context.Regions.FindAsync(id);
            if (region == null)
                return NotFound();

            region.Name = request.Name;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: /Region/Delete/1
        public async Task<IActionResult> Delete(int id)
        {
            var region = await _context.Regions.FindAsync(id);
            if (region == null)
                return NotFound();

            return View(region);
        }

        // POST: /Region/Delete/1
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var region = await _context.Regions.FindAsync(id);
            if (region == null)
                return NotFound();

            _context.Regions.Remove(region);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
