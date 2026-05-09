using Microsoft.AspNetCore.Mvc;
using MvcTest2026.Models;
using System.Diagnostics;

namespace MvcTest2026.Controllers
{
    public class HomeController : Controller
    {
        public Db _db = new Db();
        public Api _api = new Api();
        public IActionResult Index()
        {
            List<CompanyModel> companies = _db.Select();
            ViewBag.companies = companies;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AddCompany() {
            return View(new CompanyModel());
        }
        [HttpPost]
        public async Task<IActionResult> AddCompany(CompanyModel model)
        {
            if (!ModelState.IsValid) {
                return View(model);
            }
            Json validation = await _api.ValidateDic(model.Dic);
            if (validation == null || validation.valid == false ) {
                ViewBag.message = "Nepovedlo se najit dic";
                return View(model);
            }

            _db.Insert(model);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(string Nazev) { 
            _db.Delete(Nazev);
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
