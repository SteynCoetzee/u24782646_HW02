using System;
using System.Linq;
using System.Web.Mvc;
using u24782646_HW02.Models;

namespace u24782646_HW02.Controllers
{
    public class DonateController : Controller
    {
        private readonly RescuePetContext db = new RescuePetContext();
        private const decimal Goal = 10000;

       
        public ActionResult Index()
        {
            var total = db.Donations.Sum(d => (decimal?)d.Amount) ?? 0;
            ViewBag.Total = total;
            ViewBag.Goal = Goal;

            
            var users = db.Users
                .Select(u => new
                {
                    u.UserId,
                    FullName = u.FirstName + " " + u.LastName
                })
                .ToList();

            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            return View();
        }

        [HttpGet]
        public JsonResult GetPhoneNumber(int userId)
        {
            var user = db.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return Json(new { phone = "" }, JsonRequestBehavior.AllowGet);

            return Json(new { phone = user.PhoneNumber }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MakeDonation(int userId, decimal amount)
        {
            if (amount <= 0)
            {
                TempData["Error"] = "Please enter a valid donation amount.";
                return RedirectToAction("Index");
            }

            db.Donations.Add(new Donation
            {
                UserId = userId,
                Amount = amount,
                DonationDate = DateTime.Now
            });

            db.SaveChanges();

            TempData["Message"] = "🎉 Thank you for your donation!";
            return RedirectToAction("Index");
        }
    }
}