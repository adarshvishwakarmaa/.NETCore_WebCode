using Microsoft.AspNetCore.Mvc;
using WebCode.Models;

namespace WebCode.Controllers
{
    public class MaterialController : Controller
    {
        private readonly WebCodeDbContext context;
        public MaterialController(WebCodeDbContext context)
        {
            this.context = context;
        }
        public IActionResult Index()
        {
            
            var mate = context.Materials.ToList();
            return View(mate);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Material material)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    context.Materials.Add(material);
                    context.SaveChanges();
                }
                else
                {
                    return View(material);
                }
            }
            catch(Exception ex)
            {
                ViewBag.ErrorMessage = "Error OCcuring While Create Material.....";
                ViewBag.ExceptionMessage = ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            try
            {
                var material = context.Materials
                               .FirstOrDefault(a => a.Material_Id == id);
                if (material == null)
                {
                    return NotFound();
                }
                return View(material);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error OCcuring While Showing Details Material.....";
                ViewBag.ExceptionMessage = ex.Message;
            }
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            try
            {
                var material = context.Materials
                    .FirstOrDefault(a => a.Material_Id == id);
                if (material != null)
                {
                    return NotFound();
                }
                return View(material);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error OCcuring While Edit  Material.....";
                ViewBag.ExceptionMessage = ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Edit(Material material)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    context.Materials.Update(material);
                    context.SaveChanges();
                }
                else
                {
                    return View(material);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error OCcuring While Update Material.....";
                ViewBag.ExceptionMessage = ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            try
            {
                var material = context.Materials
                    .FirstOrDefault(a => a.Material_Id == id);
                if (material == null)
                {
                    return NotFound();
                }
                return View(material);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error OCcuring While Edit  Material.....";
                ViewBag.ExceptionMessage = ex.Message;
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(Material material)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    context.Materials.Remove(material);
                    context.SaveChanges();
                }
                else
                {
                    return View(material);
                }
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error OCcuring While Update Material.....";
                ViewBag.ExceptionMessage = ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
