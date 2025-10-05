using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u24782646_HW02.Models;

namespace u24782646_HW02.Controllers
{
    public class PetsController : Controller
    {
        private readonly RescuePetContext db = new RescuePetContext();

        public ActionResult Index(string type, string breed, string location, string search)
        {
            // Base query
            var pets = db.Pets.AsQueryable();

            // Filters
            if (!string.IsNullOrWhiteSpace(type))
                pets = pets.Where(p => p.Type == type);

            if (!string.IsNullOrWhiteSpace(breed))
                pets = pets.Where(p => p.Breed == breed);

            if (!string.IsNullOrWhiteSpace(location))
                pets = pets.Where(p => p.Location == location);

            if (!string.IsNullOrWhiteSpace(search))
                pets = pets.Where(p =>
                    p.Name.Contains(search) ||
                    p.Breed.Contains(search) ||
                    p.Location.Contains(search) ||
                    p.Type.Contains(search));

            // Dropdown sources (never null)
            var types = db.Pets.Select(p => p.Type).Where(s => s != null && s != "").Distinct().OrderBy(s => s).ToList();
            var breeds = db.Pets.Select(p => p.Breed).Where(s => s != null && s != "").Distinct().OrderBy(s => s).ToList();
            var locations = db.Pets.Select(p => p.Location).Where(s => s != null && s != "").Distinct().OrderBy(s => s).ToList();

            // SelectLists remember selected values
            ViewBag.Types = new SelectList(types, type);
            ViewBag.Breeds = new SelectList(breeds, breed);
            ViewBag.Locations = new SelectList(locations, location);

            // Keep search term
            ViewBag.Search = search ?? "";

            return View(pets.ToList());
        }
    }
}