
using AutosWeb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Reflection.Metadata.Ecma335;

namespace AutosCampeon.Web.Controllers
{
    public class AutoController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AutoController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client =
                _httpClientFactory.CreateClient();

            var autos =
                await client.GetFromJsonAsync<List<Auto>>
                (
                    $"https://localhost:7084/api/autos"
                );

            return View(autos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Auto auto)
        {
            var client = _httpClientFactory.CreateClient();

            await client.PostAsJsonAsync($"https://localhost:7084/api/autos", auto);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient();

            var auto =
                await client.GetFromJsonAsync<Auto>($"https://localhost:7084/api/autos/{id}");

            if (auto == null)
            {
                return NotFound();
            }
            return View(auto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Auto auto)
        {
            var client = _httpClientFactory.CreateClient();

            await client.PutAsJsonAsync($"https://localhost:7084/api/autos/{id}", auto);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();

            await client.DeleteAsync($"https://localhost:7084/api/autos/{id}");

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var auto = await client.GetFromJsonAsync<Auto>($"https://localhost:7084/api/autos/{id}");

            if(auto == null)
            {
                return NotFound(); 
            }
            return View(auto);
        }


    }
}