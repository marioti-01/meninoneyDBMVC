using Microsoft.AspNetCore.Mvc;
using meninoNey_mvc.Models;

namespace meninoNey_mvc.Controllers
{
    public class MotivoController : Controller
    {
        private static List<Motivo> motivos = new List<Motivo>();

        public IActionResult Index()
        {
            return View(motivos);
        }

        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(Motivo motivo)
        {
            motivo.Id = motivos.Count + 1;

            motivos.Add(motivo);

            return RedirectToAction("Index");
        }

        public IActionResult Deletar(int id)
        {
            var motivo = motivos.FirstOrDefault(x => x.Id == id);

            if (motivo != null)
            {
                motivos.Remove(motivo);
            }

            return RedirectToAction("Index");
        }
    }
}