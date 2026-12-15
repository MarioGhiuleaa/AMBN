
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AMBN
{
    class Actors : Entertainment
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public string Name { get; set; }
        public List<ActorRole> Roles { get; set; } = new List<ActorRole>();

        public new void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Roles: ");
            Console.WriteLine("-----------------------");

            foreach(var role in Roles)
            {
                Console.WriteLine($"Title: {role.EntertainmentTitle}");
                Console.WriteLine($"Character Played: {role.CharacterPlayed}");
                Console.WriteLine("-----------------------");
            }
        }


    }
}
