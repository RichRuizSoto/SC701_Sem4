using Microsoft.AspNetCore.Mvc;

namespace AutosAPI.Web.Models
{
    public class Auto
    {
        public int Id { get; set; }

        public string Placa { get; set; }

        public string Marca { get; set; }

        public string Modelo { get; set; }
    }
}