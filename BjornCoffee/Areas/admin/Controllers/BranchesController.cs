using BjornCoffee.Data;
using BjornCoffee.Entities;
using BjornCoffee.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace BjornCoffee.Areas.admin.Controllers
{
    [Area("admin"), Authorize]
    public class BranchesController : Controller
    {
        private readonly DatabaseContext _context;

        public BranchesController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: admin/Branches
        public async Task<IActionResult> Index()
        {
            return View(await _context.Branches.ToListAsync());
        }

       

        // GET: admin/Branches/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: admin/Branches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Image,Address,Phone,Email,mapLink,Language")] Branches branches,IFormFile? Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null) branches.Image = await FileHelper.FileLoaderAsync(Image);
                _context.Add(branches);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(branches);
        }

        // GET: admin/Branches/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var branches = await _context.Branches.FindAsync(id);
            if (branches == null)
            {
                return NotFound();
            }
            return View(branches);
        }

        // POST: admin/Branches/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Image,Address,Phone,Email,mapLink,Language")] Branches branches,IFormFile? Image)
        {
            if (id != branches.Id)
            {
                return NotFound();
            }
            if(!ModelState.IsValid)
                return View(branches);
            var dbBranches =  await _context.Branches.FindAsync(id);
            if (dbBranches == null) return NotFound();
            dbBranches.Name = branches.Name;
            dbBranches.Address = branches.Address;
            dbBranches.Phone = branches.Phone;
            dbBranches.Email = branches.Email;
            dbBranches.mapLink = branches.mapLink;
            dbBranches.Language = branches.Language;
            if (Image is not null)
            {
                if (!string.IsNullOrEmpty(dbBranches.Image))
                {
                    FileHelper.DeleteFile(dbBranches.Image);
                }
                dbBranches.Image = await FileHelper.FileLoaderAsync(Image);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Branches", new { area = "Admin" });

           
        }

        // GET: admin/Branches/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var branches = await _context.Branches
                .FirstOrDefaultAsync(m => m.Id == id);
            if (branches == null)
            {
                return NotFound();
            }

            return View(branches);
        }

        // POST: admin/Branches/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var branches = await _context.Branches.FindAsync(id);
            if (branches != null)
            {
                if (!string.IsNullOrEmpty(branches.Image))
                {
                    FileHelper.DeleteFile(branches.Image);
                }
                _context.Branches.Remove(branches);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BranchesExists(int id)
        {
            return _context.Branches.Any(e => e.Id == id);
        }
    }
}
