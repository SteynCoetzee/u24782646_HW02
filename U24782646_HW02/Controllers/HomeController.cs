using System.Linq;
using System.Web.Mvc;
using u24782646_HW02.Models;
using u24782646_HW02.Models.ViewModels;

namespace u24782646_HW02.Controllers
{
    public class HomeController : Controller
    {
        private readonly RescuePetContext db = new RescuePetContext();

        public ActionResult Index()
        {
            // Count of adoptions
            var adoptedCount = db.Adoptions.Count();

            // Project database data into ViewModel
            var adopters = db.Adoptions
                             .Select(a => new AdopterViewModel
                             {
                                 FirstName = a.User.FirstName,
                                 LastName = a.User.LastName,
                                 PetName = a.Pet.Name
                             })
                             .ToList();

            ViewBag.AdoptedCount = adoptedCount; // keep using ViewBag for count
            return View(adopters); // pass adopters as the model
        }
    }
}