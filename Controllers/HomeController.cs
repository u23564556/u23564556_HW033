using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using u23564556_HW033.Models;

namespace u23564556_HW033.Controllers
{
    public class HomeController : Controller
    {
        public async Task<ActionResult> Index()
        {
            using (var db = new BikeStoresEntities())
            {
                var viewModel = new CombinedViewModel
                {
                    Staffs = await db.staffs
                        .Include(s => s.stores)
                        .Include(s => s.orders.Select(o => o.order_items.Select(oi => oi.products)))
                        .ToListAsync(),
                    Customers = await db.customers
                        .Include(c => c.orders.Select(o => o.order_items.Select(oi => oi.products)))
                        .ToListAsync(),
                    Products = await db.products
                        .Include(p => p.brands)
                        .Include(p => p.categories)
                        .ToListAsync(),
                    Brands = await db.brands.ToListAsync(),
                    Categories = await db.categories.ToListAsync(),
                    Stores = await db.stores.ToListAsync() // Add this for the staff create modal
                };
                return View(viewModel);
            }
        }


        public async Task<ActionResult> Maintain()
        {
            using (var db = new BikeStoresEntities())
            {
                // Get data for dropdowns
                var stores = await db.stores.ToListAsync();
                var staffs = await db.staffs.ToListAsync();
                var brands = await db.brands.ToListAsync();
                var categories = await db.categories.ToListAsync();

                // Pass to ViewBag for modal forms
                ViewBag.Stores = new SelectList(stores, "store_id", "store_name");
                ViewBag.Managers = new SelectList(staffs, "staff_id", "first_name");
                ViewBag.Brands = new SelectList(brands, "brand_id", "brand_name");
                ViewBag.Categories = new SelectList(categories, "category_id", "category_name");

                var viewModel = new CombinedViewModel
                {
                    Staffs = await db.staffs
                        .Include(s => s.stores)
                        .Include(s => s.staffs2)
                        .Include(s => s.orders.Select(o => o.order_items.Select(oi => oi.products)))
                        .ToListAsync(),
                    Customers = await db.customers
                        .Include(c => c.orders.Select(o => o.order_items.Select(oi => oi.products)))
                        .ToListAsync(),
                    Products = await db.products
                        .Include(p => p.brands)
                        .Include(p => p.categories)
                        .ToListAsync(),
                    Brands = brands,
                    Categories = categories,
                    Stores = stores
                };
                return View(viewModel);
            }
        }


        public async Task<ActionResult> Reports(DateTime? startDate, DateTime? endDate, int? storeId)
        {
            using (var db = new BikeStoresEntities())
            {
                // Base query for orders with optional filters
                var ordersQuery = db.orders.AsQueryable();

                if (startDate.HasValue)
                    ordersQuery = ordersQuery.Where(o => o.order_date >= startDate.Value);

                if (endDate.HasValue)
                    ordersQuery = ordersQuery.Where(o => o.order_date <= endDate.Value);

                if (storeId.HasValue)
                    ordersQuery = ordersQuery.Where(o => o.store_id == storeId.Value);

                // Calculate filtered sales data
                var orderItemsQuery = ordersQuery.SelectMany(o => o.order_items);
                var totalSales = await orderItemsQuery.SumAsync(oi => oi.quantity * oi.list_price * (1 - oi.discount));

                // Get top selling products (filtered)
                var topProducts = await orderItemsQuery
                    .GroupBy(oi => oi.products)
                    .Select(g => new TopProductReport
                    {
                        ProductName = g.Key.product_name,
                        BrandName = g.Key.brands.brand_name,
                        TotalSales = g.Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)),
                        TotalQuantity = g.Sum(oi => oi.quantity)
                    })
                    .OrderByDescending(x => x.TotalSales)
                    .Take(5)
                    .ToListAsync();

                // Get staff performance (filtered)
                var staffPerformance = await ordersQuery
                    .GroupBy(o => o.staffs)
                    .Select(g => new StaffPerformanceReport
                    {
                        StaffName = g.Key.first_name + " " + g.Key.last_name,
                        StoreName = g.Key.stores.store_name,
                        TotalOrders = g.Count(),
                        TotalSales = g.Sum(o => o.order_items.Sum(oi => oi.quantity * oi.list_price * (1 - oi.discount)))
                    })
                    .OrderByDescending(x => x.TotalSales)
                    .Take(5)
                    .ToListAsync();

                var viewModel = new CombinedViewModel
                {
                    Staffs = await db.staffs.Include(s => s.stores).ToListAsync(),
                    Customers = await db.customers.ToListAsync(),
                    Products = await db.products.Include(p => p.brands).Include(p => p.categories).ToListAsync(),
                    Brands = await db.brands.ToListAsync(),
                    Categories = await db.categories.ToListAsync(),
                    Stores = await db.stores.ToListAsync()
                };

                // Pass data to ViewBag
                ViewBag.TotalSales = totalSales.ToString("F2");
                ViewBag.TopProducts = topProducts;
                ViewBag.StaffPerformance = staffPerformance;
                ViewBag.TotalOrders = await ordersQuery.CountAsync();
                ViewBag.StartDate = startDate;
                ViewBag.EndDate = endDate;
                ViewBag.StoreId = storeId;

                return View(viewModel);
            }
        }


        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}