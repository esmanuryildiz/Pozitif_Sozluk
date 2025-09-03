using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PozitifSozluk.DataAccess.Abstract;
using PozitifSozluk.Models;
using PozitifSozluk.Models.Configurations;

namespace PozitifSozluk.DataAccess.Concrete
{
    public class  Repository <T> : IRepository<T> where T : MongoEntity
    {
        private readonly IMongoCollection<T> _collection;
        public Repository(IOptions<DatabaseAyarlari> databaseAyarlari)
        {
            var mongoClient = new MongoClient(databaseAyarlari.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(databaseAyarlari.Value.DatabaseName);
            _collection = mongoDatabase.GetCollection<T>(typeof(T).Name);
            //_collection = mongoDatabase.GetCollection<T>("oha");
        }
        public async Task AddAsync(T entity)
        {
            await _collection.InsertOneAsync(entity);
        }

        public async Task DeleteAsync(string id)
        {
            await _collection.DeleteOneAsync(u => u.Id == id);
        }

        public async Task<T?> FindOneAsync(System.Linq.Expressions.Expression<Func<T, bool>> filterExpression)
        {
            return await _collection.Find(filterExpression).FirstOrDefaultAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        public async Task<T?> GetIdAsync(string id)
        {
            return await _collection.Find(u => u.Id == id).FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(string id, T entity)
        {
            await _collection.ReplaceOneAsync(u => u.Id == id, entity);
        }
        public async Task<List<T>> FilterAsync(Expression<Func<T, bool>> predicate)
        {
            return await _collection.Find(predicate)?.ToListAsync();
        }
    }
}
