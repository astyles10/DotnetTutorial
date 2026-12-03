using System.ComponentModel.DataAnnotations;
using TestAttributes;

namespace CSharpTutorial;

class Program
{
  // Since .NET 6 templates use 'top-level statements', where the compiler wraps the top level code in a generated class and entry point.
  // The .csproj file defines "ImplicitUsings", which automatically includes a certain subset of libraries from the .NET SDK.
  // The subset of libraries included depends on the template; a Console app is different to a Webapp.
  // Think of how the Arduino libaries kept the main function hidden away in C++ sources, and how I needed to set an implicit include for specific Arduino projects in VSCode.

  // The C++ equivalent for this is typedef std::function<int>(void) cbFunctionType;
  public delegate int PostHandler();
  private static JobsDatabase _jobsDatabase = new();
  private readonly static JobsWebApi _jobsApi = new(ref _jobsDatabase);
  private readonly static JobsMvcApp _mvcApp = new();

  static void Main(string[] args)
  {
    if (!InitialiseJobsDatabase())
    {
      return;
    }
    // Ida Thunk the [Range] attribute would be applied at compile time but I was wrong.
    // We can write a validation step as shown below, which could be applied to middleware in the API if needed.
    Class1 class1 = new (50);
    Console.WriteLine(class1.Credits());
    var results = new List<ValidationResult>();
    bool isValid = Validator.TryValidateObject(class1, new ValidationContext(class1), results, validateAllProperties: true);
    if (!isValid)
    {
      foreach (var error in results)
      {
        Console.WriteLine(error.ErrorMessage);
      }
    }

    ParseCommandLineArgs(ref args);
    // Next steps: Extend the Web API and integrate it with the database
    // Create a simple Web UI to interact with the API. There's probably some .NET MVC thing to use
    // Probably extend and modify the database
    // _jobsApi.Initialise();
    // _jobsApi.Run();
    _mvcApp.Initialise();
    _mvcApp.Run();

    // Can also just pass a function directly
    // Ctrl+C signal closes an application gracefully (at least in this instance)
    Console.WriteLine("Closing webapp");
    _jobsDatabase.Close();
  }

  private static void ParseCommandLineArgs(ref string[] args)
  {
    foreach (string arg in args)
    {
      if (arg == "--seed-db")
      {
        JobDbSeeder seeder = new(ref _jobsDatabase);
        seeder.Seed();
      }
    }
  }

  private static bool InitialiseJobsDatabase()
  {
    // TODO: At some point after filling functionality, implement try catches properly
    try
    {
      _jobsDatabase.Init();
      return true;
    }
    catch
    {
      return false;
    }
  }
}
