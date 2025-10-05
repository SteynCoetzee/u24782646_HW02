using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Mvc;
using u24782646_HW02.Models;

namespace u24782646_HW02.Controllers
{
    public class PostController : Controller
    {
        private readonly RescuePetContext db = new RescuePetContext();

        // GET: Post/Create
        public ActionResult Create()
        {
            // Types (hard-coded list)
            var types = new List<string> { "Dog", "Cat", "Bird", "Rabbit", "Other" };
            ViewBag.Types = new SelectList(types);

            // Breeds (hard-coded list, you can extend or replace these)
            var breeds = new List<string> { "Labrador", "Persian", "Beagle", "Siamese", "Mixed", "Other" };
            ViewBag.Breeds = new SelectList(breeds);

            // South African provinces (static list)
            var provinces = new List<string>
            {
                "Eastern Cape",
                "Free State",
                "Gauteng",
                "KwaZulu-Natal",
                "Limpopo",
                "Mpumalanga",
                "Northern Cape",
                "North West",
                "Western Cape"
            };
            ViewBag.Locations = new SelectList(provinces);

            // Users (still pulled from DB)
            ViewBag.Users = new SelectList(db.Users, "UserId", "FirstName");

            return View();
        }

        // POST: Post/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Pet pet, HttpPostedFileBase imageFile)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (imageFile != null && imageFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(imageFile.FileName);
                    var unique = Guid.NewGuid().ToString("N") + Path.GetExtension(fileName);

                    var virtualPath = "~/Content/Images/" + unique;
                    var physicalPath = Server.MapPath(virtualPath);

                    // Ensure folder exists
                    var folder = Path.GetDirectoryName(physicalPath);
                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    imageFile.SaveAs(physicalPath);
                    pet.ImagePath = virtualPath; // save relative path in DB
                }

                pet.Status = "Available";
                db.Pets.Add(pet);
                db.SaveChanges();
                return RedirectToAction("Index", "Pets");
            }

            // Repopulate dropdowns if form fails validation
            var types = new List<string> { "Dog", "Cat", "Bird", "Rabbit", "Other" };
            ViewBag.Types = new SelectList(types, pet.Type);

            var breeds = new List<string> { "Labrador", "Persian", "Beagle", "Siamese", "Mixed", "Other" };
            ViewBag.Breeds = new SelectList(breeds, pet.Breed);

            var provinces = new List<string>
            {
                "Eastern Cape",
                "Free State",
                "Gauteng",
                "KwaZulu-Natal",
                "Limpopo",
                "Mpumalanga",
                "Northern Cape",
                "North West",
                "Western Cape"
            };
            ViewBag.Locations = new SelectList(provinces, pet.Location);

            ViewBag.Users = new SelectList(db.Users, "UserId", "FirstName", pet.PostedById);

            return View(pet);
        }
    }
}