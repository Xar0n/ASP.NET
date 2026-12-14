using MongoDB.Driver;

namespace Pcf.Administration.DataAccess
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IMongoDatabase database)
        {
            MongoDbSerialization.Configure();
            _database = database;
        }

        public IMongoCollection<T> GetCollection<T>()
        {
            return _database.GetCollection<T>(typeof(T).Name);
        }

        public void DropCollection<T>()
        {
            _database.DropCollection(typeof(T).Name);
        }
    }
}
