using AMBN;
using MongoDB.Driver;

Database db = new Database();
var Accounts = db.GetAccountCollection();
bool isAdmin = false;
bool loggedin = false;
string username = "";
while (!loggedin)
{

    Console.WriteLine("Welcome to AMBN");
    Console.WriteLine("-----------------");
    Console.WriteLine("1. Login");
    Console.WriteLine("2. Create Account");
    Console.WriteLine("0. Exit");
    string choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.Clear();
        Console.WriteLine("Enter Username:");
        username = Console.ReadLine().ToUpper();
        Console.WriteLine("Enter Password:");
        string password = Console.ReadLine();
        var account = Accounts.Find(a => a.Username == username).FirstOrDefault();
        if (account != null && BCrypt.Net.BCrypt.Verify(password, account.PasswordHash))
        {
            Console.WriteLine("Login successful!");
            if (account.Role == "Admin")
            {
                isAdmin = true;
            }
            else
            {
                isAdmin = false;
            }
            loggedin = true;
            Console.Clear();

        }
        else
        {

            Console.WriteLine("Invalid username or password. Please try again.");
            Console.Clear();
        }

    }
    else if (choice == "2") {
        Console.Clear();
        Console.WriteLine("Create Account");
        Console.WriteLine("-------------------");
        Console.WriteLine("1. User Account");
        Console.WriteLine("2. Admin Account");
        string accountType = Console.ReadLine();
        string role = "";
        if (accountType == "1")
        {
            role = "User";
        }
        else if (accountType == "2")
        {
            Console.WriteLine("Enter Admin Password:");
            string adminPassword = Console.ReadLine();
            if (adminPassword == "admin123")
            {
                role = "Admin";
            }
            else
            {
                Console.WriteLine("Invalid Admin Password. Account creation failed.");
                continue;
            }
        
        }
        else
        {
            Console.WriteLine("Invalid option. Please try again.");
            continue;
        }
        Console.WriteLine("Enter Username:");
         username = Console.ReadLine().ToUpper();
        var existingAccount = Accounts.Find(a => a.Username == username).FirstOrDefault();
        if (existingAccount != null)
        {
            Console.WriteLine("Username already exists. Please choose a different username.");
            continue;
        }
        Console.WriteLine("Enter Password:");
        string password = Console.ReadLine();

        Account newAccount = new Account
        {
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = role
        };
        Accounts.InsertOne(newAccount);
        Console.WriteLine("Account created successfully!");
    }
    else if (choice == "0")
    {
        return;
    }
    else
    {
        Console.WriteLine("Invalid option. Please try again.");
    }
}
while (true) {
    Console.Clear();
    Console.WriteLine("Please select an option:");
    Console.WriteLine("1. Movie");
    Console.WriteLine("2. TV Show");
    Console.WriteLine("3. Actors");
    Console.WriteLine("4. Favorites");
    Console.WriteLine("5. Settings");
    Console.WriteLine("6. People");
    Console.WriteLine("0. Exit");

    string usrInput = Console.ReadLine();

    if (usrInput == "1")
    {
        Console.Clear();
        var movies = db.GetMoviesCollection().Find(_ => true).ToList();
        Console.WriteLine("Movies");
        Console.WriteLine("-----------------");

        for (int i = 0; i < movies.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {movies[i].Title}");
        }
        Console.WriteLine("0. Back to options");
        Console.WriteLine("Select a movie: ");
        string tvshowChoice = Console.ReadLine();
        if (tvshowChoice == "0")
        {
            Console.Clear();
            continue;
        }
        if (int.TryParse(tvshowChoice, out int movieNumber) && movieNumber >= 1 && movieNumber <= movies.Count)
        {
            var selectedMovie = movies[movieNumber - 1];
            Console.Clear();
            selectedMovie.DisplayInfo();
            Console.WriteLine($"Director: {selectedMovie.Director}");
            Console.WriteLine($"Duration: {selectedMovie.Duration} minutes");

            Console.WriteLine("------------");
            Console.WriteLine("1. Like Movie");
            Console.WriteLine("2. See Actors");
            Console.WriteLine("0. Back");
            string likeChoice = Console.ReadLine();

            if (likeChoice == "1")
            {
                var currentAccount = Accounts.Find(a => a.Username == username).FirstOrDefault();
                if (!currentAccount.LikedMovies.Contains(selectedMovie.Title))
                {
                    currentAccount.LikedMovies.Add(selectedMovie.Title);
                    Accounts.ReplaceOne(a => a.Id == currentAccount.Id, currentAccount);
                    Console.WriteLine("Movie Added to your liked movies!");
                    Console.Clear();
                }
                else
                {
                    Console.WriteLine("You have already liked this movie.");
                    Console.Clear();
                }

            }
            else if (likeChoice == "2")
            {
                Console.Clear();
                var actors = db.GetActorsCollection().Find(a => a.Roles.Any(r => r.EntertainmentTitle == selectedMovie.Title)).ToList();
                Console.WriteLine($"Actors in {selectedMovie.Title}:");
                Console.WriteLine("-----------------");
                if (actors.Count == 0)
                {
                    Console.WriteLine("No actors found for this movie.");
                }
                else
                {
                    for (int i = 0; i < actors.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {actors[i].Name}");
                    }
                }
                Console.WriteLine("0. Back to options");
                Console.WriteLine("Select an Actor: ");
                string actorChoice = Console.ReadLine();
                if (int.TryParse(actorChoice, out int actorNumber) && actorNumber >= 1 && actorNumber <= actors.Count)
                {
                    var selectedActor = actors[actorNumber - 1];
                    Console.Clear();
                    selectedActor.DisplayInfo();

                    Console.WriteLine("--------");
                    Console.WriteLine("1. Like Actor");
                    Console.WriteLine("0. Back");

                    string actorLikeChoice = Console.ReadLine();

                    if (actorLikeChoice == "1")
                    {
                        var currentAccount = Accounts.Find(a => a.Username == username).FirstOrDefault();
                        if (!currentAccount.LikedActors.Contains(selectedActor.Name))
                        {
                            currentAccount.LikedActors.Add(selectedActor.Name);
                            Accounts.ReplaceOne(a => a.Id == currentAccount.Id, currentAccount);
                            Console.WriteLine("Actor Added to your liked actors!");
                            Console.Clear();
                        }
                        else
                        {
                            Console.WriteLine("You have already liked this actor.");
                            Console.Clear();
                        }
                    }
                    else
                    {
                        Console.Clear();
                        continue;
                    }
                }
            }
        }
    }
    else if (usrInput == "2")
    {
        Console.Clear();
        var tvshows = db.GetTVShowsCollection().Find(_ => true).ToList();
        Console.WriteLine("TV Shows");
        Console.WriteLine("-------------");

        for (int i = 0; i < tvshows.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tvshows[i].Title}");
        }

        Console.WriteLine("0. Back to options");
        Console.WriteLine("Select a TV Show: ");
        string tvshowchoice = Console.ReadLine();
        if (int.TryParse(tvshowchoice, out int tvshowNumber) && tvshowNumber >= 1 && tvshowNumber <= tvshows.Count)
        {
            var selectedTVshow = tvshows[tvshowNumber - 1];
            Console.Clear();
            selectedTVshow.DisplayInfo();

            Console.WriteLine("--------");
            Console.WriteLine("1. Like TV Show");
            Console.WriteLine("2. See Actors");
            Console.WriteLine("0. Back");

            string LikeChoice = Console.ReadLine();

            if (LikeChoice == "1")
            {
                var currentAccount = Accounts.Find(a => a.Username == username).FirstOrDefault();

                if (!currentAccount.LikedTVshows.Contains(selectedTVshow.Title))
                {
                    currentAccount.LikedTVshows.Add(selectedTVshow.Title);
                    Accounts.ReplaceOne(a => a.Id == currentAccount.Id, currentAccount);

                    Console.WriteLine("TV Show Added to your Favorites!");
                    Console.Clear();
                }
                else
                {
                    Console.WriteLine("You have already liked this TV Show.");
                    Console.Clear();
                }
            }
            else if (LikeChoice == "2")
            {
                Console.Clear();
                var actors = db.GetActorsCollection().Find(a => a.Roles.Any(r => r.EntertainmentTitle == selectedTVshow.Title)).ToList();
                Console.WriteLine($"Actors in {selectedTVshow.Title}:");
                Console.WriteLine("-----------------");
                if (actors.Count == 0)
                {
                    Console.WriteLine("No actors found for this TV Show.");
                }
                else
                {
                    for (int i = 0; i < actors.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {actors[i].Name}");
                    }
                }
                Console.WriteLine("0. Back to options");
                Console.WriteLine("Select an Actor: ");
                string actorChoice = Console.ReadLine();
                if (int.TryParse(actorChoice, out int actorNumber) && actorNumber >= 1 && actorNumber <= actors.Count)
                {
                    var selectedActor = actors[actorNumber - 1];
                    Console.Clear();
                    selectedActor.DisplayInfo();
                    Console.WriteLine("--------");
                    Console.WriteLine("1. Like Actor");
                    Console.WriteLine("0. Back");
                    string actorLikeChoice = Console.ReadLine();
                    if (actorLikeChoice == "1")
                    {
                        var currentAccount = Accounts.Find(a => a.Username == username).FirstOrDefault();
                        if (!currentAccount.LikedActors.Contains(selectedActor.Name))
                        {
                            currentAccount.LikedActors.Add(selectedActor.Name);
                            Accounts.ReplaceOne(a => a.Id == currentAccount.Id, currentAccount);
                            Console.WriteLine("Actor Added to your liked actors!");
                            Console.Clear();
                        }
                        else
                        {
                            Console.WriteLine("You have already liked this actor.");
                            Console.Clear();
                        }
                    }
                    else
                    {
                        Console.Clear();
                        continue;
                    }
                }
            }
            else
            {
                Console.Clear();
                continue;
            }
        }
    }
    else if (usrInput == "3")
    {
        Console.Clear();
        var actors = db.GetActorsCollection().Find(_ => true).ToList();
        Console.WriteLine("Actors");
        Console.WriteLine("--------------");
        for (int i = 0; i < actors.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {actors[i].Name}");
        }
        Console.WriteLine("0. Back to options");
        Console.WriteLine("Select an Actor: ");

        string LikedChoice = Console.ReadLine();

        if (int.TryParse(LikedChoice, out int actorNumber) && actorNumber >= 1 && actorNumber <= actors.Count)
        {
            var selectedActor = actors[actorNumber - 1];
            Console.Clear();
            selectedActor.DisplayInfo();
            Console.WriteLine("------------");
            Console.WriteLine("1. Like Actor");
            Console.WriteLine("0. Back");
            string likechoice = Console.ReadLine();
            if (likechoice == "0")
            {
                Console.Clear();
                continue;
            }

            if (likechoice == "1")
            {
                var currentAccount = Accounts.Find(a => a.Username == username).FirstOrDefault();
                if (!currentAccount.LikedActors.Contains(selectedActor.Name))
                {
                    currentAccount.LikedActors.Add(selectedActor.Name);
                    Accounts.ReplaceOne(a => a.Id == currentAccount.Id, currentAccount);
                    Console.WriteLine("Actor Added to your liked actors!");
                    Console.Clear();
                }
                else
                {
                    Console.WriteLine("You have already liked this actor.");
                    Console.Clear();
                }
            }

        }
        else if (LikedChoice == "0")
        {
            Console.Clear();
            continue;
        }



    }
    else if (usrInput == "4")
    {
        Console.Clear();
        var currentAccount = Accounts.Find(a => a.Username == username).FirstOrDefault();
        Console.WriteLine("Your Liked Movies:");
        Console.WriteLine("-----------------");
        foreach (string likedMovie in currentAccount.LikedMovies)
        {
            Console.WriteLine(likedMovie);
        }

        Console.WriteLine("-----------------");
        Console.WriteLine("Your Liked TV Shows:");
        foreach (string LikedTVshows in currentAccount.LikedTVshows)
        {
            Console.WriteLine(LikedTVshows);
        }
        Console.WriteLine("-----------------");
        Console.WriteLine("Your Liked Actors:");
        foreach (string likedActor in currentAccount.LikedActors)
        {
            Console.WriteLine(likedActor);
        }
        Console.WriteLine("-----------------");
        Console.WriteLine("Press 0 to go back to the options.");

        string back = "";

        while (back != "0")
        {
            back = Console.ReadLine();
            if (back == "0")
            {
                Console.Clear();
            }
        }


    }
    else if (usrInput == "5")
    {
        if (!isAdmin)
        {
            Console.WriteLine("Access Denied. You do not have permission to access Settings.");
            Console.ReadKey();
            continue;
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Admin Settings");
            Console.WriteLine("--------------------");
            Console.WriteLine("1. Manage Movies");
            Console.WriteLine("2. Manage Tv Shows");
            Console.WriteLine("3. Manage Actors");
            Console.WriteLine("0. Back");

            string adminchoice = Console.ReadLine();

            if (adminchoice == "1")
            {
                string tvshowChoice = "";
                while (tvshowChoice != "0")
                {
                    Console.WriteLine("Manage Movies");
                    Console.WriteLine("--------------------");
                    Console.WriteLine("1. Create Movie");
                    Console.WriteLine("2. View Movies");
                    Console.WriteLine("3. Edit Movie");
                    Console.WriteLine("4. Delete Movie");
                    Console.WriteLine("0. Back");
                    tvshowChoice = Console.ReadLine();

                    if (tvshowChoice == "1")
                    {
                        try
                        {
                            Console.Clear();
                            Movies newTVShow = new Movies();

                            Console.WriteLine("Enter Movie Title");
                            newTVShow.Title = Console.ReadLine();

                            Console.WriteLine("Enter Release Year: ");
                            newTVShow.ReleaseYear = int.Parse(Console.ReadLine());

                            Console.WriteLine("Enter Genre: ");
                            newTVShow.Genre = Console.ReadLine();

                            Console.WriteLine("Enter Director: ");
                            newTVShow.Director = Console.ReadLine();

                            Console.WriteLine("Enter Duration: ");
                            newTVShow.Duration = int.Parse(Console.ReadLine());

                            db.GetMoviesCollection().InsertOne(newTVShow);
                            Console.WriteLine("Movie Created Succesfully");
                        }
                        catch (Exception ex) { Console.WriteLine("Error Creating movie:" + ex.Message); }
                        Console.ReadKey();

                    }
                    else if (tvshowChoice == "2")
                    {
                        try
                        {
                            Console.Clear();

                            var movies = db.GetMoviesCollection().Find(_ => true).ToList();
                            Console.WriteLine("All Movies");
                            Console.WriteLine("---------------");

                            if (movies.Count == 0)
                            {
                                Console.WriteLine("No movies found.");
                            }
                            else
                            {
                                for (int i = 0; i < movies.Count; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {movies[i].Title}");
                                    Console.WriteLine($"   Release Year: {movies[i].ReleaseYear}");
                                    Console.WriteLine($"   Genre: {movies[i].Genre}");
                                    Console.WriteLine($"   Director: {movies[i].Director}");
                                    Console.WriteLine($"   Duration: {movies[i].Duration} minutes");
                                    Console.WriteLine("----------------");
                                }
                            }


                        }
                        catch (Exception ex) { Console.WriteLine("Error viewing movies: " + ex.Message); }
                        Console.WriteLine("Press any key to continue");
                        Console.ReadKey();
                    }
                    else if (tvshowChoice == "3")
                    {
                        try
                        {
                            Console.Clear();
                            var movies = db.GetMoviesCollection().Find(_ => true).ToList();

                            Console.WriteLine("Edit Movie");
                            Console.WriteLine("----------------");

                            for (int i = 0; i < movies.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {movies[i].Title}");
                            }
                            Console.WriteLine("0. Back");
                            Console.WriteLine("Select a movie:");

                            string choice = Console.ReadLine();

                            if (int.TryParse(choice, out int movieNumber) && movieNumber >= 1 && movieNumber <= movies.Count)
                            {
                                var selectedMovie = movies[movieNumber - 1];

                                Console.WriteLine("Enter New Title: ");
                                selectedMovie.Title = Console.ReadLine();

                                Console.WriteLine("Enter new Release Year: ");
                                selectedMovie.ReleaseYear = int.Parse(Console.ReadLine());

                                Console.WriteLine("Enter new Genre: ");
                                selectedMovie.Genre = Console.ReadLine();

                                Console.WriteLine("Enter new Director: ");
                                selectedMovie.Director = Console.ReadLine();

                                Console.WriteLine("Enter new Duration: ");
                                selectedMovie.Duration = int.Parse(Console.ReadLine());

                                db.GetMoviesCollection().ReplaceOne(m => m.Id == selectedMovie.Id, selectedMovie);

                                Console.WriteLine("Movie updated sucessfully!");
                            }
                            else if (choice != "0")
                            {
                                Console.WriteLine("Invalid movie selection");
                            }
                        }
                        catch (Exception ex) { Console.WriteLine("Error editing movie: " + ex.Message); }
                        Console.ReadKey();
                    }
                    else if (tvshowChoice == "4")
                    {
                        try
                        {
                            Console.Clear();

                            var movies = db.GetMoviesCollection().Find(_ => true).ToList();

                            Console.WriteLine("Delete Movie");
                            Console.WriteLine("----------------");

                            for (int i = 0; i < movies.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {movies[i].Title}");
                            }
                            Console.WriteLine("0. Back");
                            Console.WriteLine("Select a movie to delete:");

                            string choice = Console.ReadLine();

                            if (int.TryParse(choice, out int movieNumber) && movieNumber >= 1 && movieNumber <= movies.Count)
                            {
                                var selectedMovie = movies[movieNumber - 1];

                                Console.WriteLine($"Sre you sure you want to delete {selectedMovie.Title}?");
                                Console.WriteLine("1. Yes");
                                Console.WriteLine("2. No");

                                string confirm = Console.ReadLine();

                                if (confirm == "1")
                                {


                                    db.GetMoviesCollection().DeleteOne(m => m.Id == selectedMovie.Id);
                                    Console.WriteLine("Movie deleted successfully!");
                                }
                                else
                                {
                                    Console.WriteLine("Deletion cancelled.");
                                }
                            }
                            else if (choice != "0")
                            {
                                Console.WriteLine("Invalid movie selection");
                            }
                        }
                        catch (Exception ex) { Console.WriteLine("Erro deleting movie: " + ex.Message); }
                        Console.ReadKey();
                    }
                }
            }
            else if (adminchoice == "3")
            {
                string actorChoice = "";

                while (actorChoice != "0")
                {
                    Console.WriteLine("Manage Actors");
                    Console.WriteLine("--------------------");
                    Console.WriteLine("1. Create Actor");
                    Console.WriteLine("2. View Actors");
                    Console.WriteLine("3. Edit Actor");
                    Console.WriteLine("4. Delete Actor");
                    Console.WriteLine("0. Back");

                    actorChoice = Console.ReadLine();

                    if (actorChoice == "1")
                    {
                        try
                        {
                            Console.Clear();

                            Actors newActor = new Actors();

                            Console.WriteLine("Enter Acotrs Name: ");
                            newActor.Name = Console.ReadLine();

                            string roleChoice = "";

                            while (roleChoice != "0")
                            {
                                Console.WriteLine("Assign Actor to");
                                Console.WriteLine("1. Movie");
                                Console.WriteLine("2. Tv Show");
                                Console.WriteLine("0. Finish");

                                roleChoice = Console.ReadLine();

                                if (roleChoice == "1")
                                {
                                    var movies = db.GetMoviesCollection().Find(_ => true).ToList();

                                    for (int i = 0; i < movies.Count; i++)
                                    {
                                        Console.WriteLine($"{i + 1}. {movies[i].Title}");
                                    }
                                    Console.WriteLine("Select a movie:");
                                    string tvshowChoice = Console.ReadLine();

                                    if (int.TryParse(tvshowChoice, out int movieNumber) && movieNumber >= 1 && movieNumber <= movies.Count)
                                    {
                                        Console.WriteLine("Enter Character Played: ");
                                        string character = Console.ReadLine();

                                        newActor.Roles.Add(new ActorRole { EntertainmentTitle = movies[movieNumber - 1].Title, CharacterPlayed = character });
                                        Console.WriteLine("Movie role added!");
                                    }

                                }
                                else if (roleChoice == "2")
                                {
                                    var tvshows = db.GetTVShowsCollection().Find(_ => true).ToList();

                                    for (int i = 0; i < tvshows.Count; i++)
                                    {
                                        Console.WriteLine($"{i + 1}. {tvshows[i].Title}");
                                    }
                                    Console.WriteLine("Select a TV Show:");
                                    string tvChoice = Console.ReadLine();

                                    if (int.TryParse(tvChoice, out int tvNumber) && tvNumber >= 1 && tvNumber <= tvshows.Count)
                                    {
                                        Console.WriteLine("Enter Character Played: ");
                                        string character = Console.ReadLine();

                                        newActor.Roles.Add(new ActorRole { EntertainmentTitle = tvshows[tvNumber - 1].Title, CharacterPlayed = character });
                                        Console.WriteLine("TV Show role added!");
                                    }
                                }
                            }
                            if (newActor.Roles.Count > 0)
                            {
                                db.GetActorsCollection().InsertOne(newActor);
                                Console.WriteLine("Actor created successfully");
                            }
                            else
                            {
                                Console.WriteLine("Actor was not saved because no roles were added.");
                            }
                        }
                        catch (Exception ex) { Console.WriteLine("Error creating actor: " + ex.Message); }
                        Console.ReadKey();
                    }
                    else if (actorChoice == "2")
                    {
                        try
                        {
                            Console.Clear();

                            var actors = db.GetActorsCollection().Find(_ => true).ToList();
                            Console.WriteLine("All Actors");
                            Console.WriteLine("---------------");

                            if (actors.Count == 0)
                            {
                                Console.WriteLine("No actors found.");
                            }
                            else
                            {
                                for (int i = 0; i < actors.Count; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {actors[i].Name}");

                                    foreach (var role in actors[i].Roles)
                                    {
                                        Console.WriteLine($" Title: {role.EntertainmentTitle}");
                                        Console.WriteLine($" Character Played: {role.CharacterPlayed}");
                                    }
                                    Console.WriteLine("----------------------");
                                }
                            }
                        }
                        catch (Exception ex) { Console.WriteLine("Error viewing actors: " + ex.Message); }
                        Console.WriteLine("Press any key to continue.");
                        Console.ReadKey();
                    }
                    else if (actorChoice == "3")
                    {
                        try
                        {
                            Console.Clear();

                            var actors = db.GetActorsCollection().Find(_ => true).ToList();

                            Console.WriteLine("Edit Actor");
                            Console.WriteLine("----------------------");
                            for (int i = 0; i < actors.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {actors[i].Name}");

                            }
                            Console.WriteLine("0. Back");
                            Console.WriteLine("Select an actor: ");

                            string choice = Console.ReadLine();

                            if (int.TryParse(choice, out int actorNumber) && actorNumber >= 1 && actorNumber <= actors.Count)
                            {
                                var selectedActor = actors[actorNumber - 1];

                                Console.WriteLine("1. Edit Name");
                                Console.WriteLine("2. Add Movie Role");
                                Console.WriteLine("3. Add TV Show Role");
                                Console.WriteLine("4. Remove Role");

                                string editChoice = Console.ReadLine();

                                if (editChoice == "1")
                                {
                                    Console.WriteLine("Enter New Actor Name:");
                                    selectedActor.Name = Console.ReadLine();
                                }
                                else if (editChoice == "2")
                                {
                                    var movies = db.GetMoviesCollection().Find(_ => true).ToList();

                                    for (int i = 0; i < movies.Count; i++)
                                    {
                                        Console.WriteLine($"{i + 1}. {movies[i].Title}");
                                    }

                                    Console.WriteLine("Select a movie:");
                                    string tvshowChoice = Console.ReadLine();

                                    if (int.TryParse(tvshowChoice, out int movieNumber) && movieNumber >= 1 && movieNumber <= movies.Count)
                                    {
                                        Console.WriteLine("Enter Character Played:");
                                        string character = Console.ReadLine();

                                        selectedActor.Roles.Add(new ActorRole
                                        {
                                            EntertainmentTitle = movies[movieNumber - 1].Title,
                                            CharacterPlayed = character
                                        });
                                    }
                                }
                                else if (editChoice == "3")
                                {
                                    var tvshows = db.GetTVShowsCollection().Find(_ => true).ToList();

                                    for (int i = 0; i < tvshows.Count; i++)
                                    {
                                        Console.WriteLine($"{i + 1}. {tvshows[i].Title}");
                                    }

                                    Console.WriteLine("Select a TV Show:");
                                    string tvChoice = Console.ReadLine();

                                    if (int.TryParse(tvChoice, out int tvNumber) && tvNumber >= 1 && tvNumber <= tvshows.Count)
                                    {
                                        Console.WriteLine("Enter Character Played:");
                                        string character = Console.ReadLine();

                                        selectedActor.Roles.Add(new ActorRole
                                        {
                                            EntertainmentTitle = tvshows[tvNumber - 1].Title,
                                            CharacterPlayed = character
                                        });
                                    }
                                }
                                else if (editChoice == "4")
                                {
                                    for (int i = 0; i < selectedActor.Roles.Count; i++)
                                    {
                                        Console.WriteLine($"{i + 1}. {selectedActor.Roles[i].EntertainmentTitle} - {selectedActor.Roles[i].CharacterPlayed}");
                                    }

                                    Console.WriteLine("Select a role to remove:");
                                    string roleChoice = Console.ReadLine();

                                    if (int.TryParse(roleChoice, out int roleNumber) && roleNumber >= 1 && roleNumber <= selectedActor.Roles.Count)
                                    {
                                        selectedActor.Roles.RemoveAt(roleNumber - 1);
                                    }
                                }

                                db.GetActorsCollection().ReplaceOne(a => a.Id == selectedActor.Id, selectedActor);

                                Console.WriteLine("Actor updated successfully!");
                            }
                            else if (choice != "0")
                            {
                                Console.WriteLine("Invalid actor selection.");
                            }
                        }
                        catch (Exception ex) { Console.WriteLine("Error editing actor"+ex.Message); }
                        Console.WriteLine("Press any key to continue");
                        Console.ReadKey();
                    }
                }
            }
            if (adminchoice == "2")
            {
                string tvshowChoice = "";
                while (tvshowChoice != "0")
                {
                    Console.WriteLine("Manage TV Show");
                    Console.WriteLine("--------------------");
                    Console.WriteLine("1. Create TV Show");
                    Console.WriteLine("2. View TV Show");
                    Console.WriteLine("3. Edit TV Show");
                    Console.WriteLine("4. Delete TV Show");
                    Console.WriteLine("0. Back");
                    tvshowChoice = Console.ReadLine();

                    if (tvshowChoice == "1")
                    {
                        try
                        {
                            Console.Clear();
                            TVShows newTVShow = new TVShows();

                            Console.WriteLine("Enter TV Show Title");
                            newTVShow.Title = Console.ReadLine();

                            Console.WriteLine("Enter Release Year: ");
                            newTVShow.ReleaseYear = int.Parse(Console.ReadLine());

                            Console.WriteLine("Enter Genre: ");
                            newTVShow.Genre = Console.ReadLine();

                            Console.WriteLine("Enter Number of Seasons: ");
                            newTVShow.Seasons = int.Parse(Console.ReadLine());

                            Console.WriteLine("Enter Duration: ");
                            newTVShow.Episodes = int.Parse(Console.ReadLine());

                            db.GetTVShowsCollection().InsertOne(newTVShow);
                            Console.WriteLine("TV Show Created Succesfully");
                        }
                        catch (Exception ex) { Console.WriteLine("Error Creating tv show:" + ex.Message); }
                        Console.ReadKey();

                    }
                    else if (tvshowChoice == "2")
                    {
                        try
                        {
                            Console.Clear();

                            var tvshows = db.GetTVShowsCollection().Find(_ => true).ToList();
                            Console.WriteLine("All TV Show");
                            Console.WriteLine("---------------");

                            if (tvshows.Count == 0)
                            {
                                Console.WriteLine("No tv shows found.");
                            }
                            else
                            {
                                for (int i = 0; i < tvshows.Count; i++)
                                {
                                    Console.WriteLine($"{i + 1}. {tvshows[i].Title}");
                                    Console.WriteLine($"   Release Year: {tvshows[i].ReleaseYear}");
                                    Console.WriteLine($"   Genre: {tvshows[i].Genre}");
                                    Console.WriteLine($"   Seasons: {tvshows[i].Seasons}");
                                    Console.WriteLine($"   Episodes: {tvshows[i].Episodes}");
                                    Console.WriteLine("----------------");
                                }
                            }


                        }
                        catch (Exception ex) { Console.WriteLine("Error viewing tv shows: " + ex.Message); }
                        Console.WriteLine("Press any key to continue");
                        Console.ReadKey();
                    }
                    else if (tvshowChoice == "3")
                    {
                        try
                        {
                            Console.Clear();
                            var tvshows = db.GetTVShowsCollection().Find(_ => true).ToList();

                            Console.WriteLine("Edit TV Show");
                            Console.WriteLine("----------------");

                            for (int i = 0; i < tvshows.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {tvshows[i].Title}");
                            }
                            Console.WriteLine("0. Back");
                            Console.WriteLine("Select a movie:");

                            string choice = Console.ReadLine();

                            if (int.TryParse(choice, out int tvNumber) && tvNumber >= 1 && tvNumber <= tvshows.Count)
                            {
                                var selectedTVShow = tvshows[tvNumber - 1];

                                Console.WriteLine("1. Edit Title");
                                Console.WriteLine("2. Edit Release Year");
                                Console.WriteLine("3. Edit Genre");
                                Console.WriteLine("4. Edit Seasons");
                                Console.WriteLine("5. Edit Episodes");

                                string editChoice = Console.ReadLine();

                                if (editChoice == "1")
                                {
                                    Console.WriteLine("Enter New Title:");
                                    selectedTVShow.Title = Console.ReadLine();
                                }
                                else if (editChoice == "2")
                                {
                                    Console.WriteLine("Enter New Release Year:");
                                    selectedTVShow.ReleaseYear = int.Parse(Console.ReadLine());
                                }
                                else if (editChoice == "3")
                                {
                                    Console.WriteLine("Enter New Genre:");
                                    selectedTVShow.Genre = Console.ReadLine();
                                }
                                else if (editChoice == "4")
                                {
                                    Console.WriteLine("Enter New Number of Seasons:");
                                    selectedTVShow.Seasons = int.Parse(Console.ReadLine());
                                }
                                else if (editChoice == "5")
                                {
                                    Console.WriteLine("Enter New Number of Episodes:");
                                    selectedTVShow.Episodes = int.Parse(Console.ReadLine());
                                }
                                else
                                {
                                    Console.WriteLine("Invalid option.");
                                }

                            }
                            else if (choice != "0")
                            {
                                Console.WriteLine("Invalid tvshow selection");
                            }
                        }
                        catch (Exception ex) { Console.WriteLine("Error editing tvshow: " + ex.Message); }
                        Console.ReadKey();
                    }
                    else if (tvshowChoice == "4")
                    {
                        try
                        {
                            Console.Clear();

                            var tvshows = db.GetTVShowsCollection().Find(_ => true).ToList();

                            Console.WriteLine("Delete TV Shows");
                            Console.WriteLine("----------------");

                            for (int i = 0; i < tvshows.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {tvshows[i].Title}");
                            }
                            Console.WriteLine("0. Back");
                            Console.WriteLine("Select a movie to delete:");

                            string choice = Console.ReadLine();

                            if (int.TryParse(choice, out int tvNumber) && tvNumber >= 1 && tvNumber <= tvshows.Count)
                            {
                                var selectedTVShow = tvshows[tvNumber - 1];

                                Console.WriteLine($"Sre you sure you want to delete {selectedTVShow.Title}?");
                                Console.WriteLine("1. Yes");
                                Console.WriteLine("2. No");

                                string confirm = Console.ReadLine();

                                if (confirm == "1")
                                {


                                    db.GetMoviesCollection().DeleteOne(m => m.Id == selectedTVShow.Id);
                                    Console.WriteLine("Movie deleted successfully!");
                                }
                                else
                                {
                                    Console.WriteLine("Deletion cancelled.");
                                }
                            }
                            else if (choice != "0")
                            {
                                Console.WriteLine("Invalid movie selection");
                            }
                        }
                        catch (Exception ex) { Console.WriteLine("Error deleting movie: " + ex.Message); }
                        Console.ReadKey();
                    }
                }
            }
        }
    }
    else if (usrInput == "6")
    {
        try
        {
            Console.Clear();
            var allAccounts = Accounts.Find(_ => true).ToList();
            Console.WriteLine("People");
            Console.WriteLine("--------------");
            for (int i = 0; i < allAccounts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {allAccounts[i].Username}");
            }
            Console.WriteLine("0.back to options");
            Console.WriteLine("Select a person: ");
            string personchoice = Console.ReadLine();

            if (int.TryParse(personchoice, out int personNumber) && personNumber >= 1 && personNumber <= allAccounts.Count)
            {
                var selectedPerson = allAccounts[personNumber - 1];
                Console.Clear();

                Console.WriteLine($"Username: {selectedPerson.Username}");
                Console.WriteLine("----------------------");

                Console.WriteLine("Liked Movies");
                foreach (string movie in selectedPerson.LikedMovies)
                {
                    Console.WriteLine(movie);
                }
                Console.WriteLine("----------------------");
                Console.WriteLine("Liked TV Shows: ");
                foreach (string tvshow in selectedPerson.LikedTVshows)
                {
                    Console.WriteLine(tvshow);
                }

                Console.WriteLine("----------------------");
                Console.WriteLine("Liked Actors:");
                foreach (string actor in selectedPerson.LikedActors)
                {
                    Console.WriteLine(actor);
                }

                Console.WriteLine("----------------------");
                Console.WriteLine("1. Liked Person");
                Console.WriteLine("0. Back");

                string likePersonChoice = Console.ReadLine();

                if (likePersonChoice == "1")
                {
                    var currentAccount = Accounts.Find(a => a.Username == username).FirstOrDefault();
                    if (currentAccount.Username == selectedPerson.Username)
                    {
                        Console.WriteLine("You cannot like yourself");
                    }
                    else if (!currentAccount.LikedPeople.Contains(selectedPerson.Username))
                    {
                        currentAccount.LikedPeople.Add(selectedPerson.Username);
                        Accounts.ReplaceOne(a => a.Id == currentAccount.Id, currentAccount);
                        Console.WriteLine("You liked this person!");
                    }
                    else
                    {
                        Console.WriteLine("You have already liked this person.");
                    }
                }
                Console.WriteLine("Press any key to continue");
                Console.ReadKey();
                Console.Clear();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("an error occured while loading people:" + ex.Message);
        }

    }
    else if (usrInput == "0")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid option. Please try again.");
    }
}
