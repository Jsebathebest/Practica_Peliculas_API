using System.Text.Json.Serialization;

namespace Parcial2_Peliculas.Models
{
    public class MovieSearchResponse
    {
        [JsonPropertyName("results")]
        public List<Movie> Results { get; set; } = new();
    }

    public class Movie
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("overview")]
        public string Overview { get; set; } = string.Empty;

        [JsonPropertyName("release_date")]
        public string ReleaseDate { get; set; } = string.Empty;

        [JsonPropertyName("vote_average")]
        public double VoteAverage { get; set; }

        [JsonPropertyName("poster_path")]
        public string? PosterPath { get; set; }

        public string PosterUrl =>
            string.IsNullOrEmpty(PosterPath)
                ? "https://via.placeholder.com/500x750?text=Sin+Imagen"
                : $"https://image.tmdb.org/t/p/w500{PosterPath}";
    }
}