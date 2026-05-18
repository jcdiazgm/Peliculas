namespace Peliculas.Entidades;

public class Pelicula
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public DateTime FechaLanzamiento { get; set; }
    public string? PosterUrl { get; set; }
}
