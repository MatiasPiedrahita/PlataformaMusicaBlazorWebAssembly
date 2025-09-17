using PlataformaMusicaLib.Models;
using PlataformaMusicaLib.Enums;

namespace PlataformaMusicaBlazor.Client.Services
{
    public class PlataformaMusicaService
    {
        private PlataformaMusica _plataforma;

        public PlataformaMusicaService()
        {
            _plataforma = new PlataformaMusica("MusicStream Web");
            CargarDatosPrueba();
        }

        public PlataformaMusica ObtenerPlataforma() => _plataforma;
        public List<Usuario> ObtenerUsuarios() => _plataforma.UsuariosRegistrados;
        public List<Artista> ObtenerArtistas() => _plataforma.Catalogo.Artistas;
        public List<Cancion> ObtenerCanciones() => _plataforma.Catalogo.Canciones;

        public bool RegistrarUsuario(Usuario usuario)
        {
            return _plataforma.RegistrarUsuario(usuario);
        }

        public List<Cancion> BuscarCanciones(string query)
        {
            return _plataforma.BuscarCancion(query);
        }

        public List<Cancion> ObtenerRecomendaciones(Usuario usuario)
        {
            return _plataforma.RecomendarCanciones(usuario);
        }

        public List<Cancion> GenerarRadio(Artista artista)
        {
            return _plataforma.GenerarRadio(artista);
        }

        private void CargarDatosPrueba()
        {
            // Crear artistas
            var shakira = new Artista("Shakira", "shakira@music.com", "Cantante colombiana internacional");
            var maluma = new Artista("Maluma", "maluma@music.com", "Artista urbano colombiano");
            var coldplay = new Artista("Coldplay", "coldplay@music.com", "Banda británica de rock alternativo");

            _plataforma.Catalogo.Artistas.Add(shakira);
            _plataforma.Catalogo.Artistas.Add(maluma);
            _plataforma.Catalogo.Artistas.Add(coldplay);

            // Crear canciones
            var canciones = new List<Cancion>
            {
                new Cancion("Waka Waka", shakira, GeneroMusical.POP, 215) { Reproducciones = 1500000 },
                new Cancion("Hips Don't Lie", shakira, GeneroMusical.POP, 218) { Reproducciones = 2300000 },
                new Cancion("Felices los 4", maluma, GeneroMusical.REGGAETON, 189) { Reproducciones = 890000 },
                new Cancion("Corazón", maluma, GeneroMusical.REGGAETON, 195) { Reproducciones = 567000 },
                new Cancion("Yellow", coldplay, GeneroMusical.ROCK, 269) { Reproducciones = 1800000 },
                new Cancion("Fix You", coldplay, GeneroMusical.ROCK, 292) { Reproducciones = 1200000 }
            };

            foreach (var cancion in canciones)
            {
                _plataforma.Catalogo.AgregarCancion(cancion);
                cancion.Artista?.AgregarCancion(cancion);
            }

            // Crear álbumes
            var albumShakira = new Album("Grandes Éxitos", shakira, TipoAlbum.ALBUM);
            albumShakira.AgregarCancion(canciones[0]);
            albumShakira.AgregarCancion(canciones[1]);
            _plataforma.Catalogo.AgregarAlbum(albumShakira);
        }
    }

    // Clase PlataformaMusica dentro del mismo archivo para simplicidad
    public class PlataformaMusica
    {
        public string Nombre { get; private set; } = string.Empty;
        public DateTime FechaFundacion { get; private set; }
        public List<Usuario> UsuariosRegistrados { get; private set; }
        public CatalogoMusical Catalogo { get; private set; }

        public PlataformaMusica(string nombre)
        {
            Nombre = nombre;
            FechaFundacion = DateTime.Now;
            UsuariosRegistrados = new List<Usuario>();
            Catalogo = new CatalogoMusical();
        }

        public bool RegistrarUsuario(Usuario usuario)
        {
            if (UsuariosRegistrados.Any(u => u.Email == usuario.Email))
            {
                return false;
            }
            UsuariosRegistrados.Add(usuario);
            return true;
        }

        public List<Cancion> BuscarCancion(string query)
        {
            return Catalogo.BuscarPorTitulo(query);
        }

        public List<Cancion> RecomendarCanciones(Usuario usuario)
        {
            var recomendaciones = new List<Cancion>();
            foreach (var artista in usuario.ArtistasSeguidos)
            {
                var cancionesArtista = artista.Canciones.Take(2);
                recomendaciones.AddRange(cancionesArtista);
            }
            var topCanciones = Catalogo.ObtenerTopGlobal(3);
            foreach (var cancion in topCanciones)
            {
                if (!recomendaciones.Contains(cancion))
                {
                    recomendaciones.Add(cancion);
                }
            }
            return recomendaciones.Take(5).ToList();
        }

        public List<Cancion> GenerarRadio(Artista artista)
        {
            var cancionesRadio = new List<Cancion>();
            cancionesRadio.AddRange(artista.Canciones);

            if (artista.Canciones.Any())
            {
                var genero = artista.Canciones.First().Genero;
                var cancionesSimilares = Catalogo.BuscarPorGenero(genero)
                    .Where(c => c.Artista != artista)
                    .Take(3);
                cancionesRadio.AddRange(cancionesSimilares);
            }
            return cancionesRadio;
        }
    }
}