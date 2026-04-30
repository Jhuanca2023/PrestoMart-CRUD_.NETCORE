using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PrestomartCrud.Data;
using PrestomartCrud.Models;

namespace PrestomartCrud.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

    
        public async Task<IActionResult> Index()
        {
           
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
      
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            return View(products);
        }


        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }


        public async Task<IActionResult> Create()
        {
          
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
           
            ModelState.Remove("Category");
            ModelState.Remove("CategoryName");

            if (ModelState.IsValid)
            {
              
                if (imageFile != null)
                {
                    product.ImageUrl = await SaveImage(imageFile);
                }

            
                var category = await _context.Categories.FindAsync(product.CategoryId);
                if (category != null)
                {
                    product.CategoryName = category.Name;
                }

             
                product.RegistrationDate = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                _context.Add(product);
                await _context.SaveChangesAsync();
                
                
                TempData["Success"] = "Producto creado correctamente";
                return RedirectToAction(nameof(Index));
            }
            
        
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            
           
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, Product product, IFormFile? imageFile)
        {
            if (id != product.Id) return NotFound();

            ModelState.Remove("Category");
            ModelState.Remove("CategoryName");

            if (ModelState.IsValid)
            {
                try
                {
                   
                    if (imageFile != null)
                    {
                        if (!string.IsNullOrEmpty(product.ImageUrl))
                        {
                            DeleteImage(product.ImageUrl);
                        }
                        product.ImageUrl = await SaveImage(imageFile);
                    }

                  
                    var category = await _context.Categories.FindAsync(product.CategoryId);
                    if (category != null)
                    {
                        product.CategoryName = category.Name;
                    }

                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Producto actualizado correctamente";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

     
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

   
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
           
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    DeleteImage(product.ImageUrl);
                }
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Producto eliminado correctamente";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(long id)
        {
            return _context.Products.Any(e => e.Id == id);
        }


        private async Task<string> SaveImage(IFormFile imageFile)
        {
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "products");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            return "/images/products/" + uniqueFileName;
        }


        private void DeleteImage(string imageUrl)
        {
            string filePath = Path.Combine(_webHostEnvironment.WebRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
