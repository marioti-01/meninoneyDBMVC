using Microsoft.AspNetCore.Mvc;
using meninoNey_mvc.Models;
using meninoNey_mvc.Repositories;

namespace meninoNey_mvc.Controllers
{
    public class MotivoController : Controller
    {
        private readonly MotivoRepository _repository;

        public MotivoController(MotivoRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            List<Motivo> motivos = _repository.ObterMotivos();
            return View(motivos);
        }

        public IActionResult Criar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Criar(Motivo motivo)
        {
            _repository.Adicionar(motivo);
            return RedirectToAction("Index");
        }

        public IActionResult Deletar(int id)
        {
            _repository.Deletar(id);
            return RedirectToAction("Index");
        }
    }
}