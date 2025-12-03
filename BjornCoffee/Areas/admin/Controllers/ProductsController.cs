using BjornCoffee.Data;
using BjornCoffee.Entities;
using BjornCoffee.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BjornCoffee.Areas.admin.Controllers
{
    [Area("admin")]
    public class ProductsController : Controller
    {
        private readonly DatabaseContext _context;

        public ProductsController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: admin/Products
        public async Task<IActionResult> Index()
        {
            return View(await _context.Products.ToListAsync());
        }

      

        // GET: admin/Products/Create
        public IActionResult Create()
        {
            var list = _context.Products.Where(x=>x.ParentId==0).ToList();
            ViewBag.ParentId = new SelectList(list, "Id", "Name");
            return View();
        }

        // POST: admin/Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product,IFormFile? Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null) product.Image = await FileHelper.FileLoaderAsync(Image);
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var list = _context.Products.Where(x => x.ParentId == 0).ToList();
            ViewBag.ParentId = new SelectList(list, "Id", "Name");
            return View(product);
        }

        // GET: admin/Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            var list = _context.Products.Where(x => x.ParentId == 0).ToList();
            ViewBag.ParentId = new SelectList(list, "Id", "Name");
            return View(product);
        }

        // POST: admin/Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,Product product, IFormFile? Image)
        {
            if (id != product.Id)
            {
                return NotFound();
            }
            if(!ModelState.IsValid)
            {
                var list = _context.Products.Where(x => x.ParentId == 0).ToList();
                ViewBag.ParentId = new SelectList(list, "Id", "Name");
                return View(product);
            }
            
            var dbProduct=await _context.Products.FirstOrDefaultAsync(x=>x.Id==id);
            if (dbProduct is null) return NotFound();
            if (Image is not null)
            {
                if (!string.IsNullOrEmpty(dbProduct.Image))
                {
                    FileHelper.DeleteFile(dbProduct.Image);
                }
                dbProduct.Image = await FileHelper.FileLoaderAsync(Image);
            }
            dbProduct.Name = product.Name;
            dbProduct.ParentId = product.ParentId;
            dbProduct.Keywords = product.Keywords;
            dbProduct.MetaDescription = product.MetaDescription;
            dbProduct.MetaTitle = product.MetaTitle;
            dbProduct.Language = product.Language;

            _context.Update(dbProduct);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Products", new { area = "Admin" });
           
        }

        // GET: admin/Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}
