using Peliculas.Components.Entidades;

namespace Peliculas.Components.Logica
{
    public class PeliculaDAO
    {
        private List<Pelicula> peliculas;
        public PeliculaDAO()
        {
            peliculas = new List<Pelicula>
            {
                new Pelicula
                {
                    Id=1,
                    Nombre="Spiderman",
                    Genero="Accion",
                    FechaLanzamiento= new DateTime(2026,07,20),
                    Ruta="https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSrUayfjKNpdazfGQd-tLCI8fRYUgZVzYve8IAHtPrkCq9xhpX60ibM5Xc&s=10",
                    Guardado=false
                    
                },
                new Pelicula
            {
                Id = 2,
                Nombre = "Interstellar",
                Genero = "Ciencia Ficcion",
                FechaLanzamiento = new DateTime(2014, 11, 7),
                Ruta = "https://image.tmdb.org/t/p/w500/gEU2QniE6E77NI6lCU6MxlNBvIx.jpg",
                Guardado=false
            },

            new Pelicula
            {
                Id = 3,
                Nombre = "The Dark Knight",
                Genero = "Accion",
                FechaLanzamiento = new DateTime(2008, 7, 18),
                Ruta = "https://image.tmdb.org/t/p/w500/qJ2tW6WMUDux911r6m7haRef0WH.jpg",
                Guardado=false
            },

            new Pelicula
            {
                Id = 4,
                Nombre = "Inception",
                Genero = "Ciencia Ficcion",
                FechaLanzamiento = new DateTime(2010, 7, 16),
                Ruta = "https://image.tmdb.org/t/p/w500/oYuLEt3zVCKq57qu2F8dT7NIa6f.jpg",
                Guardado=false
            },

            new Pelicula
            {
                Id = 5,
                Nombre = "Avengers Endgame",
                Genero = "Accion",
                FechaLanzamiento = new DateTime(2019, 4, 26),
                Ruta = "https://image.tmdb.org/t/p/w500/or06FN3Dka5tukK1e9sl16pB3iy.jpg",
                Guardado=false
            },

            new Pelicula
            {
                Id = 6,
                Nombre = "The Matrix",
                Genero = "Ciencia Ficcion",
                FechaLanzamiento = new DateTime(1999, 3, 31),
                Ruta = "https://image.tmdb.org/t/p/w500/f89U3ADr1oiB1s9GkdPOEpXUk5H.jpg",
                Guardado=true
            }
            };
        }
        public List<Pelicula> ObtenerPeliculas()
        {
            
            return peliculas;

        }

        public void actualizarPeli(Pelicula pelicula)
        {
            int indice=pelicula.Id;
            Pelicula seleccionado = pelicula;
            foreach (var item in peliculas)
            {
                if (item.Id==pelicula.Id)
                {
                    indice = item.Id - 1;
                    pelicula.Guardado = true;
                    seleccionado = pelicula;
                    Console.WriteLine("Se aactualizo  correctamente");
                }
            }
            peliculas[indice] = seleccionado;
        }
    }
}
