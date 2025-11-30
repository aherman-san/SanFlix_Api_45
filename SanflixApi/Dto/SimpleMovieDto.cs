namespace SanflixApi.Dto;

public class SimpleMovieDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string? Title { get; set; }
    public int Rating { get; set; }
    public string? CategoryName { get; set; }
}

