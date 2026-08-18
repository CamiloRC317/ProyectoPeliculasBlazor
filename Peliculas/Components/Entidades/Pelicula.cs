namespace Peliculas.Components.Entidades
{
    public class Pelicula
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Genero { get;set;  }
        public DateTime FechaLanzamiento { get; set;  }
        public string? Ruta {  get; set; }
        public bool Guardado { get; set; }
    }
}
