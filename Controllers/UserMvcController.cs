using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    public class UserMvcController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserMvcController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Include(u => u.region)
                .Include(u => u.role)
                .ToListAsync();

            return View(users);
        }

        // GET: /UserMvc/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.RegionList = new SelectList(await _context.Regions.ToListAsync(), "regionId", "Name");
            ViewBag.RoleList = new SelectList(await _context.Roles.ToListAsync(), "roleId", "Name");
            return View();
        }

        // POST: /UserMvc/Create
        [HttpPost]
        public async Task<IActionResult> Create(User model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RegionList = new SelectList(await _context.Regions.ToListAsync(), "regionId", "Name");
                ViewBag.RoleList = new SelectList(await _context.Roles.ToListAsync(), "roleId", "Name");
                return View(model);
            }

            _context.Users.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: /UserMvc/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            ViewBag.RegionList = new SelectList(await _context.Regions.ToListAsync(), "regionId", "Name", user.regionId);
            ViewBag.RoleList = new SelectList(await _context.Roles.ToListAsync(), "roleId", "Name", user.roleId);

            return View(user);
        }

        // POST: /UserMvc/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, User model)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            user.username = model.username;
            user.regionId = model.regionId;
            user.roleId = model.roleId;
            user.linkAvatar = model.linkAvatar;
            user.otp = model.otp;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // GET: /UserMvc/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users
                .Include(u => u.region)
                .Include(u => u.role)
                .FirstOrDefaultAsync(u => u.userId == id);

            if (user == null) return NotFound();

            return View(user);
        }

        // POST: /UserMvc/DeleteConfirmed/5
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
