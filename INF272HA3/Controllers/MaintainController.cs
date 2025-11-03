using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using INF272HA3.Models;
using INF272HA3.Models.ViewModels;
using INF272HA3.ViewModels;

namespace INF272HA3.Models.ViewModels
{
    public class MaintainController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        // GET: Maintain - Load all data server-side 
        public async Task<ActionResult> Index(int? brandFilter, int? categoryFilter)
        {
            ViewBag.Stores = await db.stores.ToListAsync();
            ViewBag.Brands = await db.brands.ToListAsync();
            ViewBag.Categories = await db.categories.ToListAsync();
            ViewBag.AllStaffForManager = await db.staffs.ToListAsync();

            // Load all data server-side
            var viewModel = new MaintainViewModel
            {
                AllStaff = await db.staffs
                    .Include(s => s.stores)
                    .Include(s => s.staffs2)
                    .ToListAsync(),

                AllCustomers = await db.customers.ToListAsync(),

                AllProducts = await db.products
                    .Include(p => p.brands)
                    .Include(p => p.categories)
                    .ToListAsync()
            };

            // Map brand images for products
            var uniqueBrands = viewModel.AllProducts.Select(p => p.brands).Where(b => b != null).Distinct();
            foreach (var brand in uniqueBrands)
            {
                brand.ImageFileName = GetBrandImageFileName(brand.brand_id);
            }

            // Apply filters if provided
            if (brandFilter.HasValue)
            {
                viewModel.AllProducts = viewModel.AllProducts.Where(p => p.brand_id == brandFilter.Value).ToList();
                ViewBag.SelectedBrand = brandFilter.Value;
            }

            if (categoryFilter.HasValue)
            {
                viewModel.AllProducts = viewModel.AllProducts.Where(p => p.category_id == categoryFilter.Value).ToList();
                ViewBag.SelectedCategory = categoryFilter.Value;
            }

            return View(viewModel);
        }

        // Helper method to get brand image filename
        private string GetBrandImageFileName(int brandId)
        {
            switch (brandId)
            {
                case 1:
                    return "Electra_Cruiser.jpeg";
                case 2:
                    return "Haro_Bikes1.jpeg";
                case 3:
                    return "Trek_Marlin_bike.jpeg";
                case 4:
                    return "Pure_Cycles1.jpeg";
                case 5:
                    return "Sun_Bicycles1.jpeg";
                case 6:
                    return "Surly_bike.jpeg";
                case 7:
                    return "Ritchey_bike2.jpeg";
                case 8:
                    return "Strider_balance_bike1.jpeg";
                case 9:
                    return "Trek_Marlin_bike.jpeg";
                default:
                    return "default.jpg";
            }
        }

        // GET: Edit Staff
        public async Task<ActionResult> EditStaff(int id)
        {
            var staff = await db.staffs.FindAsync(id);
            if (staff == null)
            {
                TempData["Error"] = "Staff member not found.";
                return RedirectToAction("Index");
            }

            ViewBag.Stores = await db.stores.ToListAsync();
            ViewBag.AllStaffForManager = await db.staffs.Where(s => s.staff_id != id).ToListAsync();
            return View(staff);
        }

        // POST: Edit Staff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditStaff(staffs staff)
        {
            if (ModelState.IsValid)
            {
                db.Entry(staff).State = EntityState.Modified;
                await db.SaveChangesAsync();
                TempData["Success"] = "Staff updated successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.Stores = await db.stores.ToListAsync();
            ViewBag.AllStaffForManager = await db.staffs.Where(s => s.staff_id != staff.staff_id).ToListAsync();
            return View(staff);
        }

        // GET: Edit Customer
        public async Task<ActionResult> EditCustomer(int id)
        {
            var customer = await db.customers.FindAsync(id);
            if (customer == null)
            {
                TempData["Error"] = "Customer not found.";
                return RedirectToAction("Index");
            }

            return View(customer);
        }

        // POST: Edit Customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCustomer(customers customer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customer).State = EntityState.Modified;
                await db.SaveChangesAsync();
                TempData["Success"] = "Customer updated successfully!";
                return RedirectToAction("Index");
            }

            return View(customer);
        }

        // GET: Edit Product
        public async Task<ActionResult> EditProduct(int id)
        {
            var product = await db.products.FindAsync(id);
            if (product == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction("Index");
            }

            ViewBag.Brands = await db.brands.ToListAsync();
            ViewBag.Categories = await db.categories.ToListAsync();
            return View(product);
        }

        // POST: Edit Product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditProduct(products product)
        {
            if (ModelState.IsValid)
            {
                db.Entry(product).State = EntityState.Modified;
                await db.SaveChangesAsync();
                TempData["Success"] = "Product updated successfully!";
                return RedirectToAction("Index");
            }

            ViewBag.Brands = await db.brands.ToListAsync();
            ViewBag.Categories = await db.categories.ToListAsync();
            return View(product);
        }

        // POST: Delete Staff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            try
            {
                var staff = await db.staffs.FindAsync(id);
                if (staff != null)
                {
                    db.staffs.Remove(staff);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Staff deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Staff member not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting staff: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // POST: Delete Customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCustomer(int id)
        {
            try
            {
                var customer = await db.customers.FindAsync(id);
                if (customer != null)
                {
                    db.customers.Remove(customer);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Customer deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Customer not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting customer: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // POST: Delete Product
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            try
            {
                var product = await db.products.FindAsync(id);
                if (product != null)
                {
                    db.products.Remove(product);
                    await db.SaveChangesAsync();
                    TempData["Success"] = "Product deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Product not found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting product: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}