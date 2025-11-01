using Demo.BusinessLogicLayer.Repositories;
using Demo.BusinessLogicLayer.Interfaces;
using Demo.DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;

namespace Demo.PresentationLayer.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepo _departmentRepo;

        public DepartmentController(IDepartmentRepo departmentRepo)
        {
            _departmentRepo = departmentRepo;
        }
        public IActionResult Index()
        {
            var departments = _departmentRepo.GetAll();
            return View(departments);
        }
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Department model)
        {
            if (ModelState.IsValid)
            {
                var count = _departmentRepo.Add(model);
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }
        public IActionResult Details(int? id)
        {
            if (id is null) return BadRequest(); //400
            var department = _departmentRepo.Get(id.Value);
            if (department == null) return NotFound(); //400
            return View(department);
        }
        public IActionResult Update(int? id)
        {
            if (id is null) return BadRequest(); //400
            var department = _departmentRepo.Get(id.Value);
            if (department == null) return NotFound(); //400
            return View(department);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApplyUpdate(Department department)
        {
            if (!ModelState.IsValid)
            {
                return View("Update", department);
            }
            else
            {
                _departmentRepo.Update(department);
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Department department)
        {
            if (ModelState.IsValid)
            {
                var count = _departmentRepo.Remove(department);
                if (count > 0)
                {
                    return RedirectToAction(nameof(Index));
                }
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int? id)
        {
            if (id is null) return BadRequest(); //400
            var department = _departmentRepo.Get(id.Value);
            if (department == null) return NotFound(); //400
            return View(department);
        }
    }
}