namespace FrontEnd.DataAccess;

public interface IMongoDbDataAccess<T>
{
    Task DeleteAsync(int id);
    Task InsertAsync(T record);
    Task<List<T>> LoadAsync();
    Task<T> LoadByIdAsync(int id);
    Task UpdateAsync(string id, T newRecord);
}