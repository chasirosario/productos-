using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using productos.Models;

namespace productos.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult ConsultarProducto()
    {
        return View();
    }

    string BaseUrl = "http://localhost:5030/";

    public async Task<IActionResult> Resultado(int id)
    {
        Producto producto = new Producto();

        using (var httpC = new HttpClient())
        {
            httpC.BaseAddress = new Uri(BaseUrl);

            HttpResponseMessage respuesta =
                await httpC.GetAsync("api/producto/" + id);

            if (respuesta.IsSuccessStatusCode)
            {
                string datos =
                    await respuesta.Content.ReadAsStringAsync();

                var resultado =
                    JsonConvert.DeserializeObject<Producto>(datos);

                if (resultado != null)
                {
                    producto = resultado;
                }
            }
        }

        return View(producto);
    }
}