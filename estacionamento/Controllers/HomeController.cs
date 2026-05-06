using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace Estacionamento_dapper.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }


    
}
