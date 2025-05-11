using MongoDB.Bson;
using MongoDB.Driver;
using Pcf.Administration.Core.Abstractions.Repositories;
using Pcf.Administration.Core.Domain;
using Pcf.Administration.Core.Domain.Administration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Pcf.Administration.DataAccess.Repositories
{

    public class MongoRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly IMongoCollection<T> _collection;
        public MongoRepository(IMongoDatabase db)
        {
            var collectionName = typeof(T).Name;
            _collection = db.GetCollection<T>($"Administration.{collectionName}s");
        }

        public async Task AddAsync(T entity)
        {
            await _collection.InsertOneAsync(entity);
        }

        public async Task DeleteAsync(T entity)
        {
            await _collection.DeleteOneAsync(x => x.Id == entity.Id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var result = await _collection.Find("{}").ToListAsync();

            return result;
        }

        public async Task<T> GetByIdAsync(Guid id)
        {
            var result = await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();

            return result;
        }

        public async Task<T> GetFirstWhere(Expression<Func<T, bool>> predicate)
        {
            var result = await _collection.Find(predicate).FirstOrDefaultAsync();

            return result;
        }

        public async Task<IEnumerable<T>> GetRangeByIdsAsync(List<Guid> ids)
        {
            var result = await _collection.Find(x => ids.Contains(x.Id)).ToListAsync();

            return result;
        }

        public async Task<IEnumerable<T>> GetWhere(Expression<Func<T, bool>> predicate)
        {
            var result = await _collection.Find(predicate).ToListAsync();

            return result;
        }

        public async Task UpdateAsync(T entity)
        {
            await _collection.ReplaceOneAsync(x => x.Id == entity.Id, entity);
        }
    }
}
