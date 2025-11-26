using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;
namespace DiLifetimesDemo.Controllers {
 [ApiController]
 [Route("api/diagnostics")]
 public class DiagnosticsController: ControllerBase{
   public DiagnosticsController(ITransientService t1,ITransientService t2, IScopedService s1, IScopedService s2, ISingletonService sg1, ISingletonService sg2){}
   [HttpGet("lifetimes")]
   public object Get([FromServices]ITransientService t1,[FromServices]ITransientService t2,[FromServices]IScopedService s1,[FromServices]IScopedService s2,[FromServices]ISingletonService sg1,[FromServices]ISingletonService sg2)
   => new {Transient1=t1.Id,Transient2=t2.Id,Scoped1=s1.Id,Scoped2=s2.Id,Singleton1=sg1.Id,Singleton2=sg2.Id};
 }
}