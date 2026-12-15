Console.WriteLine("Welcome to AMBN");
Console.WriteLine("-----------------");
Console.WriteLine("Please select an option:");
Console.WriteLine("1. Movie");
Console.WriteLine("2. TV Show");
Console.WriteLine("3. Actors");
Console.WriteLine("4. Settings");

string usrInput = Console.ReadLine();

if (usrInput == "1")
{
    Console.WriteLine("You selected Movie.");
    Movies movie = new Movies("Inception", "Christopher Nolan", 2010, "Science Fiction", 148);
    movie.DisplayInfo();
}
else if (usrInput == "2")
{
    Console.WriteLine("You selected TV Show.");

}
else if (usrInput == "3")
{
    Console.WriteLine("You selected Actors.");

}
else if (usrInput == "4")
{
    Console.WriteLine("You selected Settings.");

}
else
{
    Console.WriteLine("Invalid option. Please try again.");
}   

class Movies
{
    public string Title { get; set; }
    public string Director { get; set; }
    public int ReleaseYear { get; set; }
    public string Genre { get; set; }
    public int Duration { get; set; }
    public Movies(string title, string director, int releaseYear, string genre, int duration)
    {
        Title = title;
        Director = director;
        ReleaseYear = releaseYear;
        Genre = genre;
        Duration = duration;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Director: {Director}");
        Console.WriteLine($"Release Year: {ReleaseYear}");
        Console.WriteLine($"Genre: {Genre}");
        Console.WriteLine($"Duration: {Duration} minutes");
    }
}