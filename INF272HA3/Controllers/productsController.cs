using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using INF272HA3.Models;

namespace INF272HA3.Controllers
{
    //Franky Liu u24673898
    public class productsController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        // GET: products
        public async Task<ActionResult> Index()
        {
            // Load products and their related brands and categories
            var productsQuery = db.products.Include(p => p.brands).Include(p => p.categories);
            var productsList = await productsQuery.ToListAsync();

         
            // This ensures all products of the same brand share the same image reference.

            // Get all unique brands that are present in the loaded product list
            var uniqueBrands = productsList.Select(p => p.brands).Distinct();

            foreach (var brand in uniqueBrands)
            {
               //map image to brand
                switch (brand.brand_id)
                {
                    case 1:
                        brand.ImageFileName = "Electra_Cruiser.jpeg"; 
                        break;
                    case 2:
                        brand.ImageFileName = "Haro_Bikes1.jpeg"; 
                        break;
                    case 3:
                        brand.ImageFileName = "Trek_Marlin_bike.jpeg"; 
                        break;
                    case 4:
                        brand.ImageFileName = "Pure_Cycles1.jpeg"; 
                        break;
                    case 5:
                        brand.ImageFileName = "Sun_Bicycles1.jpeg"; 
                        break;
                    case 6:
                        brand.ImageFileName = "Surly_bike.jpeg"; 
                        break;
                    case 7:
                        brand.ImageFileName = "Ritchey_bike2.jpeg"; 
                        break;
                    case 8:
                        brand.ImageFileName = "Strider_balance_bike1.jpeg"; 
                        break;
                    case 9:
                        brand.ImageFileName = "Trek_Marlin_bike.jpeg"; 
                        break;
                    default:
                        brand.ImageFileName = null;
                        break;
                }
            }

            // Now, productsList has products, and each product.brands object has ImageFileName populated.
            return View(productsList);
        }

        // GET: products/Details/5 
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            products products = await db.products.FindAsync(id);
            if (products == null)
            {
                return HttpNotFound();
            }
            return View(products);
        }

        // GET: products/Create
        public ActionResult Create()
        {
            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name");
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name");
            return View();
        }

        // POST: products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "product_id,product_name,brand_id,category_id,model_year,list_price")] products products)
        {
            if (ModelState.IsValid)
            {
                db.products.Add(products);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", products.brand_id);
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", products.category_id);
            return View(products);
        }

        // GET: products/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            products products = await db.products.FindAsync(id);
            if (products == null)
            {
                return HttpNotFound();
            }
            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", products.brand_id);
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", products.category_id);
            return View(products);
        }

        // POST: products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "product_id,product_name,brand_id,category_id,model_year,list_price")] products products)
        {
            if (ModelState.IsValid)
            {
                db.Entry(products).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.brand_id = new SelectList(db.brands, "brand_id", "brand_name", products.brand_id);
            ViewBag.category_id = new SelectList(db.categories, "category_id", "category_name", products.category_id);
            return View(products);
        }

        // GET: products/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            products products = await db.products.FindAsync(id);
            if (products == null)
            {
                return HttpNotFound();
            }
            return View(products);
        }

        // POST: products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            products products = await db.products.FindAsync(id);
            db.products.Remove(products);
            await db.SaveChangesAsync();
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