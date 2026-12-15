class Entertainment
{
    public string Title { get; set; }
    public int ReleaseYear { get; set; }
    public string Genre { get; set; }


    public void DisplayInfo()
    {
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Release Year: {ReleaseYear}");
        Console.WriteLine($"Genre: {Genre}");
    }
}
