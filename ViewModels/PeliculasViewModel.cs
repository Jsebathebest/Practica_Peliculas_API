using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Parcial2_Peliculas.Helpers;
using Parcial2_Peliculas.Models;

namespace Parcial2_Peliculas.ViewModels
{
    public class PeliculasViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly HttpClient httpClient;

       
        private const string API_KEY = " Generate your API_KEY and add it here ";

        private const string BASE_URL =
            "https://api.themoviedb.org/3/search/movie";

        // Colección de películas
        public ObservableCollection<Movie> Peliculas { get; set; }

        // Texto escrito en el buscador
        private string textoBusqueda = string.Empty;

        public string TextoBusqueda
        {
            get => textoBusqueda;
            set
            {
                textoBusqueda = value;
                OnPropertyChanged();
            }
        }

        // Controla el indicador de carga
        private bool estaBuscando;

        public bool EstaBuscando
        {
            get => estaBuscando;
            set
            {
                estaBuscando = value;
                OnPropertyChanged();
            }
        }

        // Película seleccionada en el CollectionView
        private Movie? peliculaSeleccionada;

        public Movie? PeliculaSeleccionada
        {
            get => peliculaSeleccionada;
            set
            {
                peliculaSeleccionada = value;
                OnPropertyChanged();

                if (value != null)
                {
                    MostrarDetalles(value);
                }
            }
        }

        // Comando del botón Buscar
        public ICommand BuscarCommand { get; set; }

        public PeliculasViewModel()
        {
            httpClient = new HttpClient();

            Peliculas = new ObservableCollection<Movie>();

            BuscarCommand = new RelayCommand(
                async () => await BuscarPeliculas());
        }

        private async Task BuscarPeliculas()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                await MostrarAlerta(
                    "Error",
                    "Ingresa el nombre de una película");

                return;
            }

            EstaBuscando = true;
            Peliculas.Clear();
            await Task.Delay(3000);

            try
            {
                string textoCodificado =
                    Uri.EscapeDataString(TextoBusqueda.Trim());

                string url =
                    $"{BASE_URL}?api_key={API_KEY}" +
                    $"&query={textoCodificado}" +
                    $"&language=es-ES";

                MovieSearchResponse? response =
                    await httpClient
                        .GetFromJsonAsync<MovieSearchResponse>(url);

                if (response?.Results != null &&
                    response.Results.Count > 0)
                {
                    foreach (Movie pelicula in response.Results)
                    {
                        Peliculas.Add(pelicula);
                    }
                }
                else
                {
                    await MostrarAlerta(
                        "Sin resultados",
                        "No se encontraron películas con ese nombre");
                }
            }
            catch (HttpRequestException ex)
            {
                await MostrarAlerta(
                    "Error de red",
                    $"No se pudo conectar a la API: {ex.Message}");
            }
            catch (Exception ex)
            {
                await MostrarAlerta(
                    "Error",
                    $"Ocurrió un error: {ex.Message}");
            }
            finally
            {
                EstaBuscando = false;
            }
        }

        private async void MostrarDetalles(Movie pelicula)
        {
            await MostrarAlerta(
                pelicula.Title,
                $"Fecha de estreno: {pelicula.ReleaseDate}\n" +
                $"Calificación: {pelicula.VoteAverage:F1}/10\n\n" +
                $"{pelicula.Overview}");

            // Permite volver a seleccionar la misma película.
            PeliculaSeleccionada = null;
        }

        private static async Task MostrarAlerta(
            string titulo,
            string mensaje)
        {
            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlert(
                    titulo,
                    mensaje,
                    "OK");
            }
        }

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}