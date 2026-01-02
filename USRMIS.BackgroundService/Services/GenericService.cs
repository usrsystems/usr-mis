namespace USRMIS.BackgroundService.Services
{
	public interface IGenericService
	{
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
	}

	public class GenericService : IGenericService
	{
		private readonly string? _connectionString;
		public GenericService(IConfiguration configuration)
		{
			_connectionString = configuration["ConnectionStrings:DefaultConnection"];
		}
		public StateViewModel<IEnumerable<T>> Query<T>(string sql, object param = null, int? commandTimeout = null, CommandType? commandType = CommandType.StoredProcedure)
		{
			StateViewModel<IEnumerable<T>> state = new StateViewModel<IEnumerable<T>>();
			try
			{
				IEnumerable<T> value;
				using (IDbConnection db = new SqlConnection(_connectionString))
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
			StateViewModel<T> state = new StateViewModel<T>();
			try
			{
				T value;
				using (IDbConnection db = new SqlConnection(_connectionString))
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
			StateViewModel<T> state = new StateViewModel<T>();
			try
			{
				T value;
				using (IDbConnection db = new SqlConnection(_connectionString))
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
			StateViewModel<T> state = new StateViewModel<T>();
			try
			{
				T value;
				using (IDbConnection db = new SqlConnection(_connectionString))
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
			StateViewModel<T> state = new StateViewModel<T>();
			try
			{
				T value;
				using (IDbConnection db = new SqlConnection(_connectionString))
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
			StateViewModel<SqlMapper.GridReader> state = new StateViewModel<SqlMapper.GridReader>();
			try
			{
				SqlMapper.GridReader value;
				using (IDbConnection db = new SqlConnection(_connectionString))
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
			StateViewModel<IEnumerable<T>> state = new StateViewModel<IEnumerable<T>>();
			try
			{
				IEnumerable<T> value;
				using (IDbConnection db = new SqlConnection(_connectionString))
				{
					value = await db.QueryAsync<T>(sql + "  ", param, commandType: commandType, commandTimeout: commandTimeout);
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
			StateViewModel<T> state = new StateViewModel<T>();
			try
			{
				T value;
				using (IDbConnection db = new SqlConnection(_connectionString))
				{
					value = await db.QueryFirstOrDefaultAsync<T>(sql + "  ", param: param, commandType: commandType, commandTimeout: commandTimeout);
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
			StateViewModel<T> state = new StateViewModel<T>();
			try
			{
				T value;
				using (IDbConnection db = new SqlConnection(_connectionString))
				{
					value = await db.QuerySingleOrDefaultAsync<T>(sql + "  ", param: param, commandType: commandType, commandTimeout: commandTimeout);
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
			StateViewModel<T> state = new StateViewModel<T>();
			try
			{
				T value;
				using (IDbConnection db = new SqlConnection(_connectionString))
				{
					value = await db.QuerySingleAsync<T>(sql + "  ", param: param, commandType: commandType, commandTimeout: commandTimeout);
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
			StateViewModel<T> state = new StateViewModel<T>();
			try
			{
				T value;
				using (IDbConnection db = new SqlConnection(_connectionString))
				{
					value = await db.QueryFirstAsync<T>(sql + "  ", param: param, commandType: commandType, commandTimeout: commandTimeout);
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
			StateViewModel<SqlMapper.GridReader> state = new StateViewModel<SqlMapper.GridReader>();
			try
			{
				SqlMapper.GridReader value;
				using (IDbConnection db = new SqlConnection(_connectionString))
				{
					value = await db.QueryMultipleAsync(sql + "  ", param: param, commandType: commandType, commandTimeout: commandTimeout);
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
	}
}