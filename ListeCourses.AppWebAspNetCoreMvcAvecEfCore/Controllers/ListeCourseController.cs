using ListeCourses.AppWebAspNetCoreMvcAvecEfCore.Models;
using Microsoft.AspNetCore.Mvc;
using ListeCourses.DataAccess.Repositories;
using ListeCourses.Models;

namespace ListeCourses.AppWebAspNetCoreMvcAvecEfCore.Controllers
{
    public class ListeCourseController : Controller
    {
        private readonly IListeCourseRepository _repository;

        public ListeCourseController(IListeCourseRepository repository)
        {
            _repository = repository;
        }
        public IActionResult Index()
        {
            var listeCourses = _repository.GetAll();
            return View(listeCourses);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ListeCourseViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var listeCourse = new ListeCourse
                {
                    Libelle = viewModel.Libelle,
                    Quantite = viewModel.Quantite
                };

                _repository.Add(listeCourse);
                TempData["Success"] = "L'article a été ajouté avec succès.";

                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }
        public IActionResult Edit(int id)
        {
            var listeCourse = _repository.GetById(id);

            if (listeCourse == null)
            {
                return NotFound();
            }

            var viewModel = new ListeCourseViewModel
            {
                IdObjet = listeCourse.IdObjet,
                Libelle = listeCourse.Libelle,
                Quantite = listeCourse.Quantite
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ListeCourseViewModel viewModel)
        {
            if (id != viewModel.IdObjet)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var listeCourse = new ListeCourse
                {
                    IdObjet = viewModel.IdObjet,
                    Libelle = viewModel.Libelle,
                    Quantite = viewModel.Quantite
                };

                _repository.Update(listeCourse);
                TempData["Success"] = "L'article a été modifié avec succès.";

                return RedirectToAction(nameof(Index));
            }

            return View(viewModel);
        }

        public IActionResult Details(int id)
        {
            var listeCourse = _repository.GetById(id);

            if (listeCourse == null)
            {
                return NotFound();
            }

            return View(listeCourse);
        }

        public IActionResult Delete(int id)
        {
            var listeCourse = _repository.GetById(id);

            if (listeCourse == null)
            {
                return NotFound();
            }

            return View(listeCourse);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, ListeCourse listeCourse)
        {
            _repository.Delete(id);
            TempData["Success"] = "L'article a été supprimé avec succès.";

            return RedirectToAction(nameof(Index));
        }
    }
}
