using AutosAPI.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutosController : ControllerBase
    {
        private static List<Auto> autos = new()
        {
            new Auto
            {
                Id = 1,
                Placa = "ABC123",
                Marca = "Toyota",
                Modelo = "Corolla"
            },

            new Auto
            {
                Id = 2,
                Placa = "XYZ456",
                Marca = "Honda",
                Modelo = "Civic"
            }
        };

        [HttpGet]
        public IActionResult ObtenerAutos()
        {
            return Ok(autos);
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerAuto(int id)
        {
            var auto = autos.FirstOrDefault(a => a.Id == id);

            if (auto == null)
            {
                return NotFound();
            }

            return Ok(auto);
        }

        [HttpPost]
        public IActionResult AgregarAuto(Auto auto)
        {
            autos.Add(auto);

            return Created("", auto);
        }

        [HttpPut("{id}")]
        public IActionResult ActualizarAuto(int id, Auto autoActualizado)
        {
            var auto = autos.FirstOrDefault(a => a.Id == id);

            if (auto == null)
            {
                return NotFound();
            }

            auto.Placa = autoActualizado.Placa;
            auto.Marca = autoActualizado.Marca;
            auto.Modelo = autoActualizado.Modelo;

            return Ok(auto);
        }

        [HttpDelete]
        public IActionResult EliminarAuto(int id)
        {
            var auto = autos.FirstOrDefault(a => a.Id == id);

            if (auto == null)
            {
                return NotFound();
            }

            autos.Remove(auto);

            return Ok();
        }
    }
}