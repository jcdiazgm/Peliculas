using Microsoft.JSInterop;

namespace Peliculas.Utilidades;

public static class IJSRuntimeExtensionMethod
{
    public async static ValueTask<bool> Confirm(this IJSRuntime jsRuntime, string mensaje)
    {
        return await jsRuntime.InvokeAsync<bool>("confirm", mensaje);
    }
}
