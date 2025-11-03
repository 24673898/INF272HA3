using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using INF272HA3.Models;



namespace INF272HA3.Controllers
{
    //Franky Liu u24673898
    public class ReportsController : Controller
    {
        private BikeStoresEntities db = new BikeStoresEntities();

        // GET: Reports - LOADS ALL DATA SERVER-SIDE
        public async Task<ActionResult> Index()
        {
            var viewModel = new ReportsViewModel();

            // Calculate Sales by Category
            viewModel.SalesByCategory = await db.order_items
                .Include(oi => oi.products.categories)
                .GroupBy(oi => oi.products.categories.category_name)
                .Select(g => new SalesByCategoryData
                {
                    Category = g.Key,
                    TotalQuantity = g.Sum(oi => oi.quantity)
                })
                .ToListAsync();

            // Calculate Inventory by Brand
            viewModel.InventoryByBrand = await db.stocks
                .Include(s => s.products.brands)
                .GroupBy(s => s.products.brands.brand_name)
                .Select(g => new InventoryByBrandData
                {
                    Brand = g.Key,
                    TotalStock = g.Sum(s => s.quantity ?? 0)
                })
                .OrderByDescending(x => x.TotalStock)
                .ToListAsync();

            return View(viewModel);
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

    // ========== VIEW MODELS AND DATA CLASSES ==========

    public class ReportsViewModel
    {
        // Sales data
        public List<SalesByCategoryData> SalesByCategory { get; set; }

        // Inventory data
        public List<InventoryByBrandData> InventoryByBrand { get; set; }
    }

    public class ReportFileInfo
    {
        public string FileName { get; set; }
        public string FileType { get; set; }
        public DateTime CreatedDate { get; set; }
        public long FileSize { get; set; }
        public string Description { get; set; }
    }

    public class ReportData
    {
        public List<string> Headers { get; set; }
        public List<List<string>> Rows { get; set; }
        public int ColumnCount => Headers?.Count ?? 0;
    }

    public class SalesByCategoryData
    {
        public string Category { get; set; }
        public int TotalQuantity { get; set; }
    }

    public class InventoryByBrandData
    {
        public string Brand { get; set; }
        public int TotalStock { get; set; }
    }
}