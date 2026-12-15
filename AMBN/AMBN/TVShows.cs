
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AMBN
{
    class TVShows : Entertainment
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public int Seasons { get; set; }
        public int Episodes { get; set; }

        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Seasons: {Seasons}");
            Console.WriteLine($"Episodes: {Episodes}");
        }
    }
}
