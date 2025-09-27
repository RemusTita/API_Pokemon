using MongoDB.Driver;

namespace FrontEnd.DataAccess;
public class MongoDbDataAccess<T> : IMongoDbDataAccess<T> where T : class
{
    private readonly IMongoDatabase _db;
    private readonly IMongoCollection<T> _mongoCollection;

    public MongoDbDataAccess(string dbName, string config, string tableName)
    {
        var client = new MongoClient(config);
        _db = client.GetDatabase(dbName);
        _mongoCollection = _db.GetCollection<T>(tableName);
    }

    public async Task<List<T>> LoadAsync()
    {
        return await _mongoCollection.Find(_ => true).ToListAsync();
    }
    public async Task<T> LoadByIdAsync(int id)
    {
        //var guid = new Guid(id);
        var filter = Builders<T>.Filter.Eq("Id", id);

        return await _mongoCollection.Find(filter).FirstAsync();
    }
    public async Task InsertAsync(T record)
    {
        await _mongoCollection.InsertOneAsync(record);
    }
    public async Task UpdateAsync(string id, T newRecord)
    {
        await _mongoCollection.ReplaceOneAsync(id, newRecord);
    }
    public async Task DeleteAsync(int id)
    {
        var filter = Builders<T>.Filter.Eq("id", id);

        await _mongoCollection.DeleteOneAsync(filter);
    }

    /*    [Obsolete]
    public async Task<bool> UpsertAsync(string tableName, Guid id, T record)
	{
        var filter = Builders<T>.Filter.Eq("_id", id);
        try
		{
			await _mongoCollection.ReplaceOneAsync(filter, record, new UpdateOptions { IsUpsert = true });
		}
		catch
		{
			return false;
		}
		return true;
	}*/
}
