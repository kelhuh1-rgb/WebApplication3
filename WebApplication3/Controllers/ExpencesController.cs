using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.Data;
using WebApplication3.Data.Services;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class ExpencesController : Controller
    {
        // GET: ExpencesController
        private readonly IExpencesService _expencesService;

        public ExpencesController(IExpencesService expencesService)
        {
            _expencesService = expencesService;
        }
        public async Task<IActionResult> Index()
        {
            var expences = await _expencesService.GetAll();

            return View(expences);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Create(Expence expence)
        {
            if(ModelState.IsValid)
            {
               await _expencesService.Add(expence);
               

                return RedirectToAction("Index");
            }

            return View(expence);
        }

        public IActionResult GetChart()
        {
            var data = _expencesService.GetChartData();

            return Json(data);
        }

        public async Task<IActionResult> Delete()
        {
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (ModelState.IsValid)
            {
                await _expencesService.Delete(id);

                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public IActionResult Edit()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Edit( Expence expence)
        {
            if (ModelState.IsValid)
            {
                await _expencesService.Edit(expence);

                return RedirectToAction("Index");
            }
            return View(expence);
        }

        
    }
}
