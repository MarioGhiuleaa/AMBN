using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
class Movies: Entertainment
{
    [BsonId]
    public ObjectId Id { get; set; }
    public string Director { get; set; }
    public int Duration { get; set; }
}