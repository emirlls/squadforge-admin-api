using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Volo.Abp.AspNetCore.Mvc;

namespace SquadForge.Controllers;

public class HomeController : AbpController
{
    private readonly IWebHostEnvironment _environment;

    public HomeController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    /// <summary>Swagger UI in development; production has no API reference to point to.</summary>
    public ActionResult Index()
    {
        return _environment.IsDevelopment() ? Redirect("~/swagger") : Content("SquadForge API");
    }
}
