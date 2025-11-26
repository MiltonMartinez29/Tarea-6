using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;
using Microsoft.Extensions.DependencyInjection;
namespace DiLifetimesDemo.Controllers {
 [ApiController]
 [Route("api/scopes")]
 public class ScopesController: ControllerBase{
   private readonly IScopedService _scoped;
   private readonly IServiceProvider _sp;
   public ScopesController(IScopedService scoped, IServiceProvider sp){_scoped=scoped;_sp=sp;}
   [HttpGet("compare")]
   public object Compare(){
     using var scope=_sp.CreateScope();
     var other=scope.ServiceProvider.GetRequiredService<IScopedService>();
     return new {RequestScoped=_scoped.Id, ManualScope=other.Id};
   }
 }
}