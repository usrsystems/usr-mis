using System.Data;
using System.Linq.Expressions;
using Dapper;
using Microsoft.Data.SqlClient;

namespace USR.Services
{
    public interface IGenericService
    {
        void AddRange<TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class;
        
        Task AddRangeAsync<TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class;

        int Add<TEntity>(TEntity entity)
            where TEntity : class;
        
        Task<int> AddAsync<TEntity>(TEntity entity)
            where TEntity : class;

        void Update<TEntity>(TEntity entity)
            where TEntity : class;
        
        Task UpdateAsync<TEntity>(TEntity entity)
            where TEntity : class;

        void Delete<TEntity>(object id)
            where TEntity : class;

        void Delete<TEntity>(TEntity entity)
            where TEntity : class;

        Task DeleteAsync<TEntity>(object id)
            where TEntity : class;


        Task DeleteAsync<TEntity>(TEntity entity)
            where TEntity : class;

        void DeleteRange<TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class;

        IEnumerable<TEntity> Get<TEntity>(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null,
            int? skip = null,
            int? take = null)
            where TEntity : class;

        IEnumerable<TEntity> GetAll<TEntity>(
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null,
            int? skip = null,
            int? take = null)
            where TEntity : class;

        Task<IEnumerable<TEntity>> GetAllAsync<TEntity>(
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null,
            int? skip = null,
            int? take = null)
            where TEntity : class;

        Task<IEnumerable<TEntity>> GetAsync<TEntity>(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null,
            int? skip = null,
            int? take = null)
            where TEntity : class;

        TEntity GetById<TEntity>(object id)
            where TEntity : class;

        Task<TEntity> GetByIdAsync<TEntity>(object id)
            where TEntity : class;

        int GetCount<TEntity>(Expression<Func<TEntity, bool>> filter = null)
            where TEntity : class;

        Task<int> GetCountAsync<TEntity>(Expression<Func<TEntity, bool>> filter = null)
            where TEntity : class;

        bool GetExists<TEntity>(Expression<Func<TEntity, bool>> filter = null)
            where TEntity : class;

        Task<bool> GetExistsAsync<TEntity>(Expression<Func<TEntity, bool>> filter = null)
            where TEntity : class;

        TEntity GetFirst<TEntity>(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null)
            where TEntity : class;

        Task<TEntity> GetFirstAsync<TEntity>(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null)
            where TEntity : class;

        //IEnumerable<TEntity> GetManyBySp<TEntity>(
        //    string procName,
        //    string parameterNames = null,
        //    List<ParameterEntity> parameterValues = null)
        //    where TEntity : class;

        TEntity GetOne<TEntity>(Expression<Func<TEntity, bool>> filter = null, string includeProperties = null)
            where TEntity : class;

        Task<IQueryable<TEntity>> GetSearchableQueryable<TEntity>(Expression<Func<TEntity, bool>> filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, string includeProperties = null,
            int? skip = null, int? take = null) where TEntity : class;

        Task<TEntity> GetOneAsync<TEntity>(
            Expression<Func<TEntity, bool>> filter = null,
            string includeProperties = null)
            where TEntity : class;

        //TEntity GetOneBySp<TEntity>(
        //    string procName,
        //    string parameterNames = null,
        //    List<ParameterEntity> parameterValues = null)
        //    where TEntity : class;

        void RemoveRange<TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class;

        void Save();

        Task SaveAsync();

     
        IQueryable<TResult> GetSet<TResult, TKey, TEntity>(
            Expression<Func<TEntity, TResult>> firstSelector,
            Expression<Func<TResult, TKey>> orderBy,
            Expression<Func<TEntity, bool>> filter = null,
            int? skip = null,
            int? take = null)
            where TEntity : class;

        IQueryable<TReturn> GetGroupedSet<TResult, TKey, TGroup, TReturn, TEntity>(
            Expression<Func<TEntity, bool>> filter, Expression<Func<TEntity, TResult>> firstSelector,
            Expression<Func<TResult, TKey>> orderSelector, Func<TResult, TGroup> groupSelector,
            Func<IGrouping<TGroup, TResult>, TReturn> selector, int? skip, int? take) where TEntity : class;

        IList<TReturn> GetGrouped<TResult, TKey, TGroup, TReturn, TEntity>(Expression<Func<TEntity, bool>> filter,
            Expression<Func<TEntity, TResult>> firstSelector, Expression<Func<TResult, TKey>> orderSelector, Func<TResult, TGroup> groupSelector, Func<IGrouping<TGroup, TResult>, TReturn> selector,
            int? skip = null,
            int? take = null) where TEntity : class;

        StateViewModel<IEnumerable<T>> Query<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);

        StateViewModel<T> QueryFirstOrDefault<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);

        StateViewModel<T> QuerySingleOrDefault<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);

        StateViewModel<T> QuerySingle<T>(Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);

        StateViewModel<T> QueryFirst<T>(Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);

        StateViewModel<SqlMapper.GridReader> QueryMultiple(string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);

        Task<StateViewModel<IEnumerable<T>>> QueryAsync<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);


        Task<StateViewModel<T>> QueryFirstOrDefaultAsync<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);

        Task<StateViewModel<T>> QuerySingleOrDefaultAsync<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);

        Task<StateViewModel<T>> QuerySingleAsync<T>(Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);

        Task<StateViewModel<T>> QueryFirstAsync<T>(Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);

        Task<StateViewModel<SqlMapper.GridReader>> QueryMultipleAsync(string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure);
        Task<T> QueryMultipleAsync<T>(string storedProcedure,  Func<SqlMapper.GridReader, Task<T>> mapFunc, object param = null, int? commandTimeout = null);

        void Dispose();

        DataTable IntListToDataTable(List<int> list);
    }

    public class GenericService : IGenericService
    {
        protected readonly IGenericRepository GenericRepository;
        private readonly IDBService _dbService;
        private readonly string _connectionString;
        public GenericService(IGenericRepository iRepository, IDBService dbService,IConfiguration configuration)
        {
            GenericRepository = iRepository;
            _dbService = dbService;
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void AddRange<TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class
        {
            GenericRepository.AddRange(entities);
            GenericRepository.Save();
        }

        public async Task AddRangeAsync<TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class
        {
            GenericRepository.AddRange(entities);
            await GenericRepository.SaveAsync();
        }

        public int Add<TEntity>(TEntity entity)
            where TEntity : class
        {
            GenericRepository.Add(entity);
           var record= JsonConvert.SerializeObject(entity, Formatting.Indented,
                new JsonSerializerSettings
                {
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects
                });
          
             var auditTrail = new AuditTrail
            {
                ChangeType = "Create",
                Description = $"{JsonConvert.SerializeObject("Created")}",
                TableName = entity.GetType().Name,
                NewValue = record
            };
            _dbService.AuditTrail(auditTrail);
            return GenericRepository.Save();
        }

        public async Task<int> AddAsync<TEntity>(TEntity entity)
            where TEntity : class
        {
            GenericRepository.Add(entity);
           var record= JsonConvert.SerializeObject(entity, Formatting.Indented,
                new JsonSerializerSettings
                {
                    PreserveReferencesHandling = PreserveReferencesHandling.Objects
                });
          
             var auditTrail = new AuditTrail
            {
                ChangeType = "Create",
                Description = $"{JsonConvert.SerializeObject("Created")}",
                TableName = entity.GetType().Name,
                NewValue = record
            };
            await _dbService.AuditTrailAsync(auditTrail);
            return await GenericRepository.SaveAsync();
        }

        public void Update<TEntity>(TEntity entity)
            where TEntity : class
        {
            var dbEntry = GenericRepository.GetContext().Entry(entity);
            var id = "";
            try
            {
                id = dbEntry.Property("Id").CurrentValue.ToString();
            }
            catch
            {
                
            }

            //var originalValues = _dbSet.Find(id);
            var changes = new List<string>();
            foreach (var property in dbEntry.OriginalValues.Properties)
            {
                try
                {
                    var originalValue = dbEntry.GetDatabaseValues().GetValue<object>(property.Name);
                    var currentValue = dbEntry.Property(property.Name).CurrentValue;

                    if (!Equals(originalValue, currentValue))
                    {
                        changes.Add(property.Name + ": " + originalValue + " -> " + currentValue);
                    }
                }
                catch
                {
                }
            }


            var auditTrail = new AuditTrail
            {
                ChangeType = "Update",
                Description = $"{JsonConvert.SerializeObject(changes)}",
                TableName = entity.GetType().Name,
                RecordId = id, 
               // NewValue = JsonConvert.SerializeObject((entity)),
            };
            GenericRepository.Update(entity);
            _dbService.AuditTrail(auditTrail);
            GenericRepository.Save();
        }
        public async Task UpdateAsync<TEntity>(TEntity entity)
            where TEntity : class
        {
            var dbEntry = GenericRepository.GetContext().Entry(entity);
            var id = "";
            try
            {
                id = dbEntry.Property("Id").CurrentValue.ToString();
            }
            catch
            {
                
            }

            //var originalValues = _dbSet.Find(id);
            var changes = new List<string>();
            foreach (var property in dbEntry.OriginalValues.Properties)
            {
                try
                {
                    var originalValue = (await dbEntry.GetDatabaseValuesAsync()).GetValue<object>(property.Name);
                    var currentValue = dbEntry.Property(property.Name).CurrentValue;

                    if (!Equals(originalValue, currentValue))
                    {
                        changes.Add(property.Name + ": " + originalValue + " -> " + currentValue);
                    }
                }
                catch
                {
                }
            }


            var auditTrail = new AuditTrail
            {
                ChangeType = "Update",
                Description = $"{JsonConvert.SerializeObject(changes)}",
                TableName = entity.GetType().Name,
                RecordId = id, 
               // NewValue = JsonConvert.SerializeObject((entity)),
            };
            GenericRepository.Update(entity);
            await _dbService.AuditTrailAsync(auditTrail);
            await GenericRepository.SaveAsync();
        }

        public void Delete<TEntity>(object id)
            where TEntity : class
        {
            GenericRepository.Delete<TEntity>(id);
            GenericRepository.Save();
        }

        public void Delete<TEntity>(TEntity entity)
            where TEntity : class
        {
            GenericRepository.Delete(entity);
            GenericRepository.Save();
        }

        public async Task DeleteAsync<TEntity>(object id)
            where TEntity : class
        {
            GenericRepository.Delete<TEntity>(id);
            await GenericRepository.SaveAsync();
        }

        public async Task DeleteAsync<TEntity>(TEntity entity)
            where TEntity : class
        {
            GenericRepository.Delete(entity);
            await GenericRepository.SaveAsync();
        }

        public void DeleteRange<TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class
        {
            foreach (var entity in entities)
            {
                GenericRepository.Delete(entity);
            }

            GenericRepository.Save();
        }

        public async Task DeleteRangeAsync<TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class
        {
            foreach (var entity in entities)
            {
                GenericRepository.Delete(entity);
            }

            await GenericRepository.SaveAsync();
        }

        public IEnumerable<TEntity> Get<TEntity>(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null,
            int? skip = null,
            int? take = null)
            where TEntity : class
        {
            return GenericRepository.Get(filter, orderBy, includeProperties, skip, take);
        }

        public IEnumerable<TEntity> GetAll<TEntity>(
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null,
            int? skip = null,
            int? take = null)
            where TEntity : class
        {
            return GenericRepository.GetAll(orderBy, includeProperties, skip, take);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync<TEntity>(
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null,
            int? skip = null,
            int? take = null)
            where TEntity : class
        {
            return await GenericRepository.GetAllAsync(orderBy, includeProperties, skip, take);
        }

        public async Task<IEnumerable<TEntity>> GetAsync<TEntity>(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null,
            int? skip = null,
            int? take = null)
            where TEntity : class
        {
            return await GenericRepository.GetAsync(filter, orderBy, includeProperties, skip, take);
        }

        public TEntity GetById<TEntity>(object id)
            where TEntity : class
        {
            return GenericRepository.GetById<TEntity>(id);
        }

        public async Task<TEntity> GetByIdAsync<TEntity>(object id)
            where TEntity : class
        {
            return await GenericRepository.GetByIdAsync<TEntity>(id);
        }

        public int GetCount<TEntity>(Expression<Func<TEntity, bool>> filter = null)
            where TEntity : class
        {
            return GenericRepository.GetCount(filter);
        }

        public async Task<int> GetCountAsync<TEntity>(Expression<Func<TEntity, bool>> filter = null)
            where TEntity : class
        {
            return await GenericRepository.GetCountAsync(filter);
        }

        public bool GetExists<TEntity>(Expression<Func<TEntity, bool>> filter = null)
            where TEntity : class
        {
            return GenericRepository.GetExists(filter);
        }

        public async Task<bool> GetExistsAsync<TEntity>(Expression<Func<TEntity, bool>> filter = null)
            where TEntity : class
        {
            return await GenericRepository.GetExistsAsync(filter);
        }

        public TEntity GetFirst<TEntity>(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null)
            where TEntity : class
        {
            return GenericRepository.GetFirst(filter, orderBy, includeProperties);
        }

        public async Task<TEntity> GetFirstAsync<TEntity>(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null,
            string includeProperties = null)
            where TEntity : class
        {
            return await GenericRepository.GetFirstAsync(filter, orderBy, includeProperties);
        }

        public IEnumerable<TEntity> GetManyBySp<TEntity>(
            string procName,
            string parameterNames = null,
            List<ParameterEntity> parameterValues = null)
            where TEntity : class
        {
            return GenericRepository.GetManyBySp<TEntity>(procName, parameterNames, parameterValues);
        }

        //public List<IEnumerable> GetMultipleResultSet<TResult>(
        //    string procName,
        //    string parameterNames = null,
        //    List<ParameterEntity> parameterValues = null,
        //    Func<DbDataReader, TResult> mapEntities = null)
        //    where TResult : class
        //{
        //    return GenericRepository.GetMultipleResultSet(
        //        procName,
        //        parameterNames,
        //        parameterValues,
        //        mapEntities);
        //}

        public TEntity GetOne<TEntity>(Expression<Func<TEntity, bool>> filter = null, string includeProperties = null)
            where TEntity : class
        {
            return GenericRepository.GetOne(filter, includeProperties);
        }

        public Task<IQueryable<TEntity>> GetSearchableQueryable<TEntity>(Expression<Func<TEntity, bool>> filter = null, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null, string includeProperties = null,
            int? skip = null, int? take = null) where TEntity : class
        {
            return GenericRepository.GetSearchableQueryable(filter, orderBy, includeProperties, skip, take);
        }

        public async Task<TEntity> GetOneAsync<TEntity>(
            Expression<Func<TEntity, bool>> filter = null,
            string includeProperties = null)
            where TEntity : class
        {
            return await GenericRepository.GetOneAsync(filter, includeProperties);
        }

        //public TEntity GetOneBySp<TEntity>(
        //    string procName,
        //    string parameterNames = null,
        //    List<ParameterEntity> parameterValues = null)
        //    where TEntity : class
        //{
        //    return GenericRepository.GetOneBySp<TEntity>(procName, parameterNames, parameterValues);
        //}

        public void RemoveRange<TEntity>(IEnumerable<TEntity> entities)
            where TEntity : class
        {
            GenericRepository.RemoveRange(entities);
            GenericRepository.Save();
        }

        public void Save()
        {
            GenericRepository.Save();
        }

        public async Task SaveAsync()
        {
            await GenericRepository.SaveAsync();
        }

       

        public IQueryable<TResult> GetSet<TResult, TKey, TEntity>(
            Expression<Func<TEntity, TResult>> firstSelector,
            Expression<Func<TResult, TKey>> orderBy,
            Expression<Func<TEntity, bool>> filter = null,
            int? skip = null,
            int? take = null)
             where TEntity : class
        {
            return GenericRepository.GetSet(firstSelector, orderBy, filter, skip, take);
        }

        public IQueryable<TReturn> GetGroupedSet<TResult, TKey, TGroup, TReturn, TEntity>(
            Expression<Func<TEntity, bool>> filter, Expression<Func<TEntity, TResult>> firstSelector,
            Expression<Func<TResult, TKey>> orderSelector, Func<TResult, TGroup> groupSelector,
            Func<IGrouping<TGroup, TResult>, TReturn> selector, int? skip, int? take) where TEntity : class
        {
            return GenericRepository.GetGroupedSet(filter, firstSelector, orderSelector, groupSelector, selector, skip,
                take);
        }

        public IList<TReturn> GetGrouped<TResult, TKey, TGroup, TReturn, TEntity>(Expression<Func<TEntity, bool>> filter,
            Expression<Func<TEntity, TResult>> firstSelector, Expression<Func<TResult, TKey>> orderSelector, Func<TResult, TGroup> groupSelector, Func<IGrouping<TGroup, TResult>, TReturn> selector,
            int? skip = null,
            int? take = null) where TEntity : class
        {
            return GenericRepository.GetGrouped(filter,
                firstSelector, orderSelector, groupSelector, selector, skip, take);
        }

        /*Dapper function wrappers*/

        public StateViewModel<IEnumerable<T>> Query<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<IEnumerable<T>> state = new ();
            try
            {
                IEnumerable<T> value;
                using (IDbConnection db = new  SqlConnection(_dbService.DBConnection()))
                {
                    value = db.Query<T>(sql + "  ", param, commandType: commandType, commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public StateViewModel<T> QueryFirstOrDefault<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<T> state = new ();
            try
            {
                T value;
                using (IDbConnection db = new SqlConnection(_dbService.DBConnection()))
                {
                    value = db.QueryFirstOrDefault<T>(sql + "  ", param: param, commandType: commandType, commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public StateViewModel<T> QuerySingleOrDefault<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<T> state = new ();
            try
            {
                T value;
                using (IDbConnection db = new SqlConnection(_dbService.DBConnection()))
                {
                    value = db.QuerySingleOrDefault<T>(sql + "  ", param: param, commandType: commandType, commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;
                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;
                state.Msg = msg.Message;
            }

            return state;
        }

        public StateViewModel<T> QuerySingle<T>(Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<T> state = new ();
            try
            {
                T value;
                using (IDbConnection db = new SqlConnection(_dbService.DBConnection()))
                {
                    value = db.QuerySingle<T>(sql + "  ", param: param, commandType: commandType, commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public StateViewModel<T> QueryFirst<T>(Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<T> state = new ();
            try
            {
                T value;
                using (IDbConnection db = new SqlConnection(_dbService.DBConnection()))
                {
                    value = db.QueryFirst<T>(sql + "  ", param: param, commandType: commandType, commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public StateViewModel<SqlMapper.GridReader> QueryMultiple(string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<SqlMapper.GridReader> state = new ();
            try
            {
                SqlMapper.GridReader value;
                using (IDbConnection db = new SqlConnection(_dbService.DBConnection()))
                {
                    value = db.QueryMultiple(sql + "  ", param: param, commandType: commandType, commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public async Task<StateViewModel<IEnumerable<T>>> QueryAsync<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<IEnumerable<T>> state = new ();
            try
            {
                IEnumerable<T> value;
                using (IDbConnection db = new SqlConnection(_dbService.DBConnection()))
                {
                    value = await db.QueryAsync<T>(sql + "  ", param, commandType: commandType,commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public async Task<StateViewModel<T>> QueryFirstOrDefaultAsync<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<T> state = new ();
            try
            {
                T value;
                using (IDbConnection db = new SqlConnection(_dbService.DBConnection()))
                {
                    value = await db.QueryFirstOrDefaultAsync<T>(sql + "  ", param: param, commandType: commandType,commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public async Task<StateViewModel<T>> QuerySingleOrDefaultAsync<T>(string sql, object param = null, int? commandTimeout = null,
            CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<T> state = new ();
            try
            {
                T value;
                using (IDbConnection db = new SqlConnection(_dbService.DBConnection()))
                {
                    value = await db.QuerySingleOrDefaultAsync<T>(sql + "  ", param: param, commandType: commandType,commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public async Task<StateViewModel<T>> QuerySingleAsync<T>(Type type, string sql, object param = null, IDbTransaction transaction = null,
            int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<T> state = new ();
            try
            {
                T value;
                using (IDbConnection db = new  SqlConnection(_dbService.DBConnection()))
                {
                    value = await db.QuerySingleAsync<T>(sql + "  ", param: param, commandType: commandType,commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public async Task<StateViewModel<T>> QueryFirstAsync<T>(Type type, string sql, object param = null, IDbTransaction transaction = null,
            int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<T> state = new ();
            try
            {
                T value;
                using (IDbConnection db = new SqlConnection(_dbService.DBConnection()))
                {
                    value = await db.QueryFirstAsync<T>(sql + "  ", param: param, commandType: commandType,commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public async Task<StateViewModel<SqlMapper.GridReader>> QueryMultipleAsync(string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null,
            CommandType? commandType = CommandType.StoredProcedure)
        {
            StateViewModel<SqlMapper.GridReader> state = new ();
            try
            {
                SqlMapper.GridReader value;
                using (IDbConnection db = new SqlConnection(_dbService.DBConnection()))
                {
                    value = await db.QueryMultipleAsync(sql + "  ", param: param, commandType: commandType,commandTimeout: commandTimeout);
                }
                if (value != null)
                {
                    state.Code = 200;

                    state.Msg = "Success";

                    state.Data = value;
                }
                else
                {
                    state.Code = 300;

                    state.Msg = "No Record Found";
                }
            }
            catch (Exception msg)
            {
                state.Code = 500;

                state.Msg = msg.Message;
            }

            return state;
        }

        public async Task<T> QueryMultipleAsync<T>( string storedProcedure, Func<SqlMapper.GridReader, Task<T>> mapFunc,  object param = null, int? commandTimeout = null)
        {
            using (var db = new SqlConnection(_connectionString))
            {
                await db.OpenAsync();

                using (var multi = await db.QueryMultipleAsync(
                    storedProcedure,
                    param,
                    commandType: CommandType.StoredProcedure,
                    commandTimeout: commandTimeout))
                {
                    // mapFunc consumes the reader *before* it is disposed
                    return await mapFunc(multi);
                }
            }
        }


        public void Dispose()
        {
            GenericRepository.Dispose();
        }

        public DataTable IntListToDataTable(List<int> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Value", typeof(int));
            if (list != null) {
                foreach(var item in list)
                {
                    dt.Rows.Add(item);
                }
            }

            return dt;
        }
    }
}