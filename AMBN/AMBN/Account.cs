using System;
using System.Collections.Generic;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AMBN
{
     class Account
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public List<string> LikedMovies { get; set; } = new List<string>();
        public List<string> LikedTVshows { get; set; } = new List<string>();
        public List<string> LikedActors { get; set; } = new List<string>();
        public List<string> LikedPeople { get; set; } = new List<string>();
    }
}
