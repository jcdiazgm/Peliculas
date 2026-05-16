using Microsoft.JSInterop;

using Peliculas.Entidades;
using Peliculas.servicios;

namespace Peliculas.Components.Pages;

public partial class Counter(ServicioSingleton servicioSingleton, ServicioTransient servicioTransient, 
    ServicioScoped servicioScoped, IServicioPeliculas servicioPeliculas, IJSRuntime JS)
{ 
    private int currentCount = 0;
    private static int currentCountStatic = 0;

    [JSInvokable]
    public async Task IncrementCount()
    {
        currentCount++;
        currentCountStatic = currentCount;
        servicioSingleton.Valor = currentCount;
        servicioTransient.Valor = currentCount;
        servicioScoped.Valor = currentCount;
        await JS.InvokeVoidAsync("obtenerCurrentCount");
    }

    public async Task IncrementCountJavaScript()
    {
        await JS.InvokeVoidAsync("invocarIncrementeCount", DotNetObjectReference.Create(this));
    }

    private List<Pelicula>? futurosEstrenos = servicioPeliculas.ObtenerPeliculas();

    [JSInvokable]
    public static Task<int> ObtenerCurrentCount()
    {
        return Task.FromResult(currentCountStatic);
    }

}
