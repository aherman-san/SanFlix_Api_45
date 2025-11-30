namespace SanflixApi.Dto
{
    public class MovieDto : SimpleMovieDto
    {
        public string? Description { get; set; }
        public int LenghtInMinutes { get; set; }
        public int ReleaseYear { get; set; }
        public List<string>? Cast { get; set; }
        public string? PosterUrl { get; set; }
        public string? TrailerUrl { get; set; }
    }
}
