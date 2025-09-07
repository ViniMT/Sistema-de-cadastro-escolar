using Microsoft.AspNetCore.Mvc;
using EM.Repository.Repositories;
using EM.Domain.Models;
using EM.Repository.Utilities;

namespace EM.Web.Controllers
{
    public class AlunoController : Controller
    {
        private readonly AlunoRepository _repo;

        public AlunoController(AlunoRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var list = _repo.GetAll();
            return View(list);
        }

        public IActionResult Add()
        {
            ViewBag.Title = "Adicionar Aluno";
            return View("Edit", new Aluno { Nascimento = System.DateTime.Now });
        }

        public IActionResult Edit(int id)
        {
            var al = _repo.GetByMatricula(id);
            if (al == null) return NotFound();
            ViewBag.Title = "Edição de Aluno";
            return View("Edit", al);
        }

        [HttpPost]
        public IActionResult Save(Aluno aluno)
        {
            // server-side validation
            if (string.IsNullOrWhiteSpace(aluno.Nome) || aluno.Nome.Length < 3 || aluno.Nome.Length > 100)
            {
                ModelState.AddModelError("Nome", "Nome é obrigatório, entre 3 e 100 caracteres.");
            }

            if (!string.IsNullOrWhiteSpace(aluno.CPF) && !CpfHelper.ValidarCpf(aluno.CPF))
            {
                ModelState.AddModelError("CPF", "CPF informado é inválido.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Title = aluno.Matricula == 0 ? "Adicionar Aluno" : "Edição de Aluno";
                return View("Edit", aluno);
            }

            if (aluno.Matricula == 0)
                _repo.Add(aluno);
            else
                _repo.Update(aluno);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var a = _repo.GetByMatricula(id);
            if (a != null)
                _repo.Remove(a);
            return RedirectToAction("Index");
        }
    }
}
