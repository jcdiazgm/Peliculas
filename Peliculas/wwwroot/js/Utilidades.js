function obtenerCurrentCount() {
    DotNet.invokeMethodAsync("Peliculas", "ObtenerCurrentCount")
        .then(resultado => {
            console.log(`Conteo desde JS: ${resultado}`); 
            })
}

function invocarIncrementCount(dotnetHelper) {
    dotnetHelper.invokeMethodAsync("IncrementCount");
}