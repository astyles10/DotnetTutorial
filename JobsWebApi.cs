using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CSharpTutorial;

class JobsWebApi
{
  public record CreateJobRequest(string Site, JobStatus Status);
  private readonly WebApplication _webApi;
  private readonly JobsDatabase jobsDatabase;
  public bool Running { get; set; } = false;
  public bool Initialised { get; private set; } = false;

  public JobsWebApi(ref JobsDatabase database, ref WebApplication webapp)
  {
    jobsDatabase = database;
    _webApi = webapp;
  }

  public void Initialise()
  {
    BuildWebApi();
    ConfigureWebApi();
    SetupApiEndpoints();
    Initialised = true;
  }

  private void BuildWebApi()
  {

  }

  private void ConfigureWebApi()
  {
    if (_webApi.Environment.IsDevelopment())
    {
      _webApi.MapOpenApi(); // Still need to look at OpenAPI..
    }
    _webApi.UseHttpsRedirection();
    _webApi.UseRouting();
  }

  private void SetupApiEndpoints() // How extensible/configurable should this be?
  // Could inherit from a Web API base class instead with a protected ConfigureWebApiEndpoint(struct ApiEndpoint) function
  {
    _webApi.Use(async (context, next) => ParseMetadata(context, next));
    // What is the '?' actually doing?
    // A: Similar syntax to Javascript where the succeeding calls will only be invoked if the object is not null
    _webApi?.MapGet("/api/jobs/sites/{site}", (string site) =>
    {
      Models.Job job = jobsDatabase.GetJobStatusForSite(site);
      Console.WriteLine($"Got site request {site}");
      return job;
    }).WithName("GetApiJobs");

    _webApi?.MapPost("/api/jobs", (CreateJobRequest req) => HandleJobStatusUpdate(req))
      .WithName("PostApiJobs");
  }

  private IResult HandleJobStatusUpdate (CreateJobRequest req)
  {
      // How get json data?
      // A: The pre-built middleware handles it under the hood.
      // The middleware would see the incoming application/json data type
      // Then serialise the incoming JSON to the CreateJobRequest record type, handled by the compiler.
      Console.WriteLine("Got a POST request wow");
      Models.Job job = new()
      {
        Id = Guid.NewGuid(),
        Site = req.Site,
        Status = req.Status,
        UpdatedAt = DateTime.Now
      };
      bool insertSuccess = jobsDatabase.InsertNewJob(job);
      if (insertSuccess)
      {
        return Results.Created($"/api/jobs/{job.Id}", job); 
      }
      return Results.BadRequest("Failed to create new job.");
  }

  private static async void ParseMetadata(HttpContext context, RequestDelegate next)
  {
    var currentEndpoint = context.GetEndpoint();
    if (currentEndpoint == null)
    {
      await next(context);
      return;
    }
    Console.WriteLine($"Endpoint: {currentEndpoint.DisplayName}");
    foreach (var metadata in currentEndpoint.Metadata)
    {
      Console.WriteLine($"Metadata: {metadata}");
    }
    await next(context);
  }

}