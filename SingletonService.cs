using System;
using Microsoft.Extensions.DependencyInjection;
namespace DiLifetimesDemo.Services {
    public interface ISingletonService { Guid Id {get;} Guid GetScopedId(IServiceProvider sp);}
    public class SingletonService : ISingletonService {
        public Guid Id {get;} = Guid.NewGuid();
        public Guid GetScopedId(IServiceProvider sp){
            using var scope=sp.CreateScope();
            var svc=scope.ServiceProvider.GetRequiredService<IScopedService>();
            return svc.Id;
        }
    }
}