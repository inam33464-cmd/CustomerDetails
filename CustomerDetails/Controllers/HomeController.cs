using CustomerDetails.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CustomerDetails.Controllers
{
    public class HomeController : Controller
    {
        private readonly CustomerDbContext customerDb;

        public HomeController(CustomerDbContext CustomerDb)
        {
            customerDb = CustomerDb;
        }
        public async Task <IActionResult> Index()
        {
            var CustomerData = await customerDb.Customers.ToListAsync();
            return View(CustomerData);
        } 

        public async Task <IActionResult> Create()
        {
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer ctm)
        {
            if (ModelState.IsValid)
            {
                await customerDb.Customers.AddAsync(ctm);
                await customerDb.SaveChangesAsync();
                TempData["Insert_Success"] = "Data has been inserted successfully";
                return RedirectToAction("Index","Home");

            }
           
            return View(ctm);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if(id == null || customerDb.Customers == null)
            {
                return NotFound();
            }
            var CustomerData = await customerDb.Customers.FirstOrDefaultAsync(x => x.CustomerId == id);
            if(CustomerData == null)
            {
                return NotFound();
            }


            return View(CustomerData);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null || customerDb.Customers == null)
            {
                return NotFound();
            }
            var customerData = await customerDb.Customers.FindAsync(id);

            return View(customerData);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id , Customer ctm)
        {
            if(id != ctm.CustomerId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                customerDb.Customers.Update(ctm);
                await customerDb.SaveChangesAsync();
                TempData["Update_Success"] = "Data has been Updated successfully";
                return RedirectToAction("Index","Home");
            }

            return View(ctm);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var customerData = await customerDb.Customers.FirstOrDefaultAsync(x => x.CustomerId == id);

            return View(customerData);
        }
        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]
        
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var customerData = await customerDb.Customers.FindAsync(id);
            if(customerData != null)
            {
                customerDb.Customers.Remove(customerData);
            }
           await customerDb.SaveChangesAsync();
            TempData["Delete_Success"] = "Data has been Deleted successfully";
            return RedirectToAction("Index","Home");

            return View(customerData);
        }





        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
