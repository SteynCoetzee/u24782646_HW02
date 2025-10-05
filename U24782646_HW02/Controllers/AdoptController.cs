using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u24782646_HW02.Models;


namespace u24782646_HW02.Controllers
{
    public class AdoptController : Controller
    {
        private readonly RescuePetContext db = new RescuePetContext();

        // GET: Adopt/Index/{id}
        public ActionResult Index(int id)
        {
            var pet = db.Pets.Find(id);
            if (pet == null) return HttpNotFound();

            // Build FullName property on the fly (no need to change your model)
            var users = db.Users
                .Select(u => new
                {
                    u.UserId,
                    FullName = u.FirstName + " " + u.LastName
                })
                .ToList();

            ViewBag.Users = new SelectList(users, "UserId", "FullName");
            ViewBag.Phones = new SelectList(Enumerable.Empty<string>());

            return View(pet);
        }

        // AJAX: get phone number by selected user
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
        public ActionResult AdoptNow(int petId, int userId)
        {
            var pet = db.Pets.Find(petId);
            if (pet == null) return HttpNotFound();

            var adoption = new Adoption
            {
                PetId = petId,
                UserId = userId,
                AdoptionDate = DateTime.Now
            };
            db.Adoptions.Add(adoption);

            pet.Status = "Adopted";
            db.SaveChanges();

            TempData["Message"] = "🎉 Adoption successful!";
            return RedirectToAction("Index", "Pets");
        }
    }
}