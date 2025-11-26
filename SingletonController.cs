using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;
namespace DiLifetimesDemo.Controllers {
 [ApiController]
 [Route("api/singletons")]
 public class SingletonController: ControllerBase{
   private readonly ISingletonService _sg; private readonly IServiceProvider _sp;
   public SingletonController(ISingletonService sg, IServiceProvider sp){_sg=sg;_sp=sp;}
   [HttpGet("safe-scoped")]
   public object Safe()=> new {Singleton=_sg.Id, Scoped=_sg.GetScopedId(_sp)};
 }
}