using AMBN;
using MongoDB.Driver;
class Database
{
    private MongoClient client;
    private IMongoDatabase database;
    public Database()
    {
        client = new MongoClient("mongodb://localhost:27017");
        database = client.GetDatabase("AMBN");
    }
    public IMongoCollection<Movies> GetMoviesCollection()
    {
        return database.GetCollection<Movies>("Movies");
    }
    public IMongoCollection<TVShows> GetTVShowsCollection()
    {
        return database.GetCollection<TVShows>("TVShows");
    }
    public IMongoCollection<Account> GetAccountCollection()
    {
        return database.GetCollection<Account>("Accounts");
    }
    public IMongoCollection<Actors> GetActorsCollection()
    {
        return database.GetCollection<Actors>("Actors");
    }
}