using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using INF272HA3.Models;
using INF272HA3.ViewModels;

namespace INF272HA3.Controllers
{
    //Franky Liu u24673898
    public class HomeController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        // GET: Home
        public async Task<ActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                //  Include orders and related data for staff
                AllStaff = await db.staffs
                    .Include(s => s.stores)
                    .Include(s => s.staffs2)
                    .Include(s => s.orders.Select(o => o.order_items.Select(oi => oi.products))) // 
                    .ToListAsync(),

                //  Include orders and related data for customers
                AllCustomers = await db.customers
                    .Include(c => c.orders.Select(o => o.order_items.Select(oi => oi.products))) // 
                    .ToListAsync(),

                // Fetch all products with related data
                AllProducts = await db.products
                    .Include(p => p.brands)
                    .Include(p => p.categories)
                    .ToListAsync()
            };

            // Get all brands that appear in the products
            var brandsInProducts = viewModel.AllProducts
                .Where(p => p.brands != null)
                .Select(p => p.brands)
                .GroupBy(b => b.brand_id)
                .Select(g => g.First())
                .ToList();

            foreach (var brand in brandsInProducts)
            {
                if (brand != null)
                {
                    // Map image to brand based on brand_id
                    brand.ImageFileName = GetBrandImageFileName(brand.brand_id);
                }
            }

            // Populate ViewBag for dropdowns in Create modals
            ViewBag.Stores = await db.stores.ToListAsync();
            ViewBag.Brands = await db.brands.ToListAsync();
            ViewBag.Categories = await db.categories.ToListAsync();
            ViewBag.AllStaffForManager = await db.staffs.ToListAsync();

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

        // POST: Create Staff (called from modal on Home page)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff([Bind(Include = "staff_id,first_name,last_name,email,phone,active,store_id,manager_id")] staffs staff)
        {
            if (ModelState.IsValid)
            {
                db.staffs.Add(staff);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        // POST: Create Customer (called from modal on Home page)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer([Bind(Include = "customer_id,first_name,last_name,phone,email,street,city,state,zip_code")] customers customer)
        {
            if (ModelState.IsValid)
            {
                db.customers.Add(customer);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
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