
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

namespace GameDealApp.Main_Features.Models
{
    public class AppDetails
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("short_description")] public string? ShortDescription { get; set; }
        [JsonPropertyName("header_image")] public string? HeaderImage { get; set; }
        [JsonPropertyName("required_age")] public int? RequiredAge { get; set; }
        [JsonPropertyName("genres")] public List<Genre>? Genres { get; set; }
        [JsonPropertyName("categories")] public List<Category>? Categories { get; set; }
        [JsonPropertyName("movies")] public List<Movies> GameMovies { get; set; }
        [JsonPropertyName("release_date")] public ReleaseDate? ReleaseDate { get; set; }
        [JsonPropertyName("ratings")] public AgeRating? Ratings { get; set; }

        [JsonIgnore] public string? GetGenreText { get { return Genres.Count == 0 || Genres == null ? null : string.Join(", ", Genres.Select(g => g.Description)); } }
        [JsonIgnore] public string? GetCategoriesText { get { return Categories.Count == 0 || Categories == null ? null : string.Join(", ", Categories.Select(c => c.Description)); } }

        [JsonIgnore] public Movies? Trailer => GameMovies?.FirstOrDefault(m => m.Highlight) ?? GameMovies?.FirstOrDefault();

        [JsonIgnore] public bool HasTrailer => !string.IsNullOrEmpty(Trailer?.HlsH264);
        [JsonIgnore] public string? GetESRB { get {
                if (GetRatingValue is null) return null;
                if(string.IsNullOrEmpty(GetRatingValue)) return null;
                return GetRatingValue.ToUpper();
            } }

        [JsonIgnore] private string? GetRatingValue { get {
                var ratings = Ratings?.EntertainmentSoftwareRatingBoard?.Rating;
                if(ratings is null) return null;
                if(string.IsNullOrEmpty(ratings)) return null;
                return ratings; 
            } }

    }

    public class Genre
    {
        [JsonPropertyName("id")] public string Id { get; set; } = "";
        [JsonPropertyName("description")] public string Description { get; set; } = "";
    }

    public class Category
    {
        [JsonPropertyName("description")] public string? Description { get; set; }
    }

    public class Movies()
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("thumbnail")] public string? Thumbnail { get; set; }
        [JsonPropertyName("hls_h264")] public string? HlsH264 { get; set; }
        [JsonPropertyName("highlight")] public bool Highlight { get; set; }


    }

    public class AgeRating
    {
        [JsonPropertyName("esrb")] public ESRB? EntertainmentSoftwareRatingBoard { get; set; }
    }

    public class ESRB
    {
        [JsonPropertyName("rating")] public string? Rating { get; set; }
        [JsonPropertyName("descriptors")] public string? Descriptors { get; set; }
    }

    public class ReleaseDate
    {
        [JsonPropertyName("date")] public string? Date { get; set; } = "";
    }
}
