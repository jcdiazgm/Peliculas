using Peliculas.Entidades;

namespace Peliculas.servicios;

public class ServicioPeliculasEnMemoria : IServicioPeliculas
{
    public List<Pelicula> ObtenerPeliculas()
    {
        return new List<Pelicula>
        {
            new Pelicula 
            { 
                Id = 1, Titulo = "El Padrino", 
                FechaLanzamiento = new DateTime(2010, 1, 1),
                PosterUrl = "/images/Godfather_ver1.jpg"
            },
            new Pelicula 
            { 
                Id = 2, 
                Titulo = "Forrest Gump", 
                FechaLanzamiento = new DateTime(1994, 1, 1), 
                PosterUrl = "/images/ForrestGump.jpg"
            },
            new Pelicula 
            { 
                Id = 3, Titulo = "Inception", 
                FechaLanzamiento = new DateTime(2010, 1, 1), 
                PosterUrl = "/images/Inception.jpg" 
            }
        };
    }
}
