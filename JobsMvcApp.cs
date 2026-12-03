using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace CSharpTutorial;

public class JobsMvcApp
{
  private readonly WebApplication _mvcWebApp;
  public JobsMvcApp(ref WebApplication webApp)
  {
    _mvcWebApp = webApp;
  }

  public void Initialise()
  {
    ConfigureMiddleware();
    MapRoutes();
  }

  private void ConfigureMiddleware()
  {
    _mvcWebApp.UseHttpsRedirection();
    _mvcWebApp.UseRouting();
    _mvcWebApp.UseAuthorization();
    _mvcWebApp.MapStaticAssets();
  }

  private void MapRoutes()
  {
    _mvcWebApp.MapControllerRoute(
      name: "test",
      pattern: "test/{controller=Jobs}/{action=GetJobs}"
    ).WithStaticAssets();
  }

  public void Run()
  {
    _mvcWebApp.Run();
  }
}