using Microsoft.AspNetCore.Mvc;

namespace CSharpTutorial.Controllers
{
  public class JobsController : Controller
  {
    public IActionResult GetJobs()
    {
      // The view needs a ViewModel, which will be all sites found in the database.
      // Might need some DB work since the Jobs/sites table is more like an updates table, not the current state.
      return View();
    }
  }
}