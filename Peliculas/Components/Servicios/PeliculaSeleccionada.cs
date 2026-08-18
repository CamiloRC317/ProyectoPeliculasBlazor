using Peliculas.Components.Entidades;

namespace Peliculas.Components.Servicios
{
    public class PeliculaSeleccionada
    {
        public Pelicula? peliculaSeleccionada { get; set; }
        public void GuardarPelicula(Pelicula pelicula)
        {
            peliculaSeleccionada = pelicula;
        }
    }
}
