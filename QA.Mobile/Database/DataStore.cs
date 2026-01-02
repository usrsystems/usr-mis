using SQLite;
using System.Diagnostics;
using QA.Mobile.Extensions;
using QA.Mobile.Models;
using System.Runtime.InteropServices;

namespace QA.Mobile.Database
{
    public class DataStore
    {
        private readonly string nameSpace = "QA.Mobile.Database.";

        private SQLiteAsyncConnection _database;

        public DataStore()
        {
            if (_database is not null)
                return;

            _database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
            _database.CreateTableAsync<SystemCode>().Wait();
            _database.CreateTableAsync<SystemCodeDetail>().Wait();
            _database.CreateTableAsync<Location>().Wait();
            _database.CreateTableAsync<SubLocation>().Wait();
            _database.CreateTableAsync<Programme>().Wait();
            _database.CreateTableAsync<Enumerator>().Wait();
            _database.CreateTableAsync<District>().Wait();
            _database.CreateTableAsync<EnumerationAreaCommunity>().Wait();
            _database.CreateTableAsync<Devices>().Wait();
            _database.CreateTableAsync<EnumeratorDevice>().Wait();
            _database.CreateTableAsync<RegistrationMember>().Wait();
            _database.CreateTableAsync<Village>().Wait();
            _database.CreateTableAsync<Roles>().Wait();
            _database.CreateTableAsync<State>().Wait();
            _database.CreateTableAsync<RegistrationCentres>().Wait();
            _database.CreateTableAsync<RegistrationPeriod>().Wait();
            _database.CreateTableAsync<RegistrationPeriodCentres>().Wait();
            _database.CreateTableAsync<Registration>().Wait();
            _database.CreateTableAsync<HouseholdIncome>().Wait();
            _database.CreateTableAsync<HouseholdService>().Wait();
            _database.CreateTableAsync<HouseholdCharacteristics>().Wait();
            _database.CreateTableAsync<HouseholdAsset>().Wait();
            _database.CreateTableAsync<HouseholdMonthAway>().Wait();
            _database.CreateTableAsync<VerificationVisit>().Wait();
            _database.CreateTableAsync<Regions>().Wait();
            _database.CreateTableAsync<VerificationVisitHousehold>().Wait();
            _database.CreateTableAsync<Community>().Wait();
            _database.CreateTableAsync<SystemSettings>().Wait();
            _database.CreateTableAsync<RegistrationsConsent>().Wait();
            _database.CreateTableAsync<MemberAgricultureActivity>().Wait();
            _database.CreateTableAsync<HouseholdMemberFingerPrint>().Wait();
            _database.CreateTableAsync<LogEntry>().Wait();
            _database.CreateTableAsync<MasterName>().Wait();
            _database.CreateTableAsync<ProposedMasterName>().Wait();
            _database.CreateTableAsync<EnumeratorHouseholdsStatistic>().Wait();
            _database.CreateTableAsync<DevicePosition>().Wait();
            _database.CreateTableAsync<RegistrationMemberDisability>().Wait();
            _database.CreateTableAsync<SupervisorHouseholdsStatistic>().Wait();
            _database.CreateTableAsync<DeclinedRegistration>().Wait();
            _database.CreateTableAsync<EnumeratorFingerPrint>().Wait();
            _database.CreateTableAsync<MissingEnumeratorFingerPrint>().Wait();
            _database.CreateTableAsync<HouseholdMemberMissingFingerPrint>().Wait();
            _database.CreateTableAsync<RegistrationErrorLog>().Wait();
            _database.CreateTableAsync<HouseholdApprovalEntry>().Wait();
            _database.CreateTableAsync<CRFQuestion>().Wait();
            _database.CreateTableAsync<RandomSurveyResponse>().Wait();
            _database.CreateTableAsync<EnumeratorShadowingCheckList>().Wait();
            _database.CreateTableAsync<HouseholdFamilyTree>().Wait();
            _database.CreateTableAsync<EnumerationAreaClosure>().Wait();
            _database.CreateTableAsync<EnumeratorShadowingStatistic>().Wait();
            _database.CreateTableAsync<HouseholdRejectedQuestion>().Wait();

            _database.ExecuteAsync("CREATE INDEX IF NOT EXISTS idx_mastername_name ON MasterName(Name);").Wait();
            _database.ExecuteAsync("CREATE INDEX IF NOT EXISTS idx_mastername_genderid ON MasterName(GenderId);").Wait();

        }
        public async Task<int> DeleteAllSystemSettingsAsync()
        {
            var delSystemCode = await _database.DeleteAllAsync<SystemCode>();
            var delSystemCodeDetails = await _database.DeleteAllAsync<SystemCodeDetail>();
            var delEnumerators = await _database.DeleteAllAsync<Enumerator>();
            var delDevices = await _database.DeleteAllAsync<Devices>();
            var delEnumeratorDevice = await _database.DeleteAllAsync<EnumeratorDevice>();
            var delRegions = await _database.DeleteAllAsync<Regions>();
            var delVillage = await _database.DeleteAllAsync<Village>();
            var delCommunity = await _database.DeleteAllAsync<Community>();
            var delAreaCommunity = await _database.DeleteAllAsync<EnumerationAreaCommunity>();
            var delState = await _database.DeleteAllAsync<State>();
            var delDistrict = await _database.DeleteAllAsync<District>();
            var delSettings = await _database.DeleteAllAsync<SystemSettings>();
            var delmasternames = await _database.DeleteAllAsync<MasterName>();
            var delroles = await _database.DeleteAllAsync<Roles>();
            var biometric = await _database.DeleteAllAsync<EnumeratorFingerPrint>();
            var delstatistics = await _database.DeleteAllAsync<EnumeratorHouseholdsStatistic>();
            return (delSystemCode + delSystemCodeDetails + delmasternames + delEnumerators + delDevices + delEnumeratorDevice + delRegions + delVillage + delState);
        }

        public async Task<int> DeleteAllHouseholdsDataAsync()
        {
            var delRegistration = await _database.DeleteAllAsync<Registration>();
            var delRegistrationConsent = await _database.DeleteAllAsync<RegistrationsConsent>();
            var delIncome = await _database.DeleteAllAsync<HouseholdIncome>();
            var delmonthsaway = await _database.DeleteAllAsync<HouseholdMonthAway>();
            var delService = await _database.DeleteAllAsync<HouseholdService>();
            var delXctics = await _database.DeleteAllAsync<HouseholdCharacteristics>();
            var delAssets = await _database.DeleteAllAsync<HouseholdAsset>();
            var delMembers = await _database.DeleteAllAsync<RegistrationMember>();
            var delMemberdisabilities = await _database.DeleteAllAsync<RegistrationMemberDisability>();
            var delMemberAgriculture = await _database.DeleteAllAsync<MemberAgricultureActivity>();
            var delVerificationVisits = await _database.DeleteAllAsync<VerificationVisit>();
            var delHouseholdVerificationVisits = await _database.DeleteAllAsync<VerificationVisitHousehold>();
            var fingerprints = await _database.DeleteAllAsync<HouseholdMemberFingerPrint>();
            var deldisabilities = await _database.DeleteAllAsync<RegistrationMemberDisability>();
            var deldeclined = await _database.DeleteAllAsync<DeclinedRegistration>();

            return (delRegistration + delMemberdisabilities + deldeclined + fingerprints + delRegistrationConsent + delmonthsaway + delIncome + delService + delXctics + delAssets + delMembers + delMemberAgriculture + delVerificationVisits + delVerificationVisits + delHouseholdVerificationVisits);
        }
        public virtual async Task AddOrUpdateProposedName(string name, int enumeratorid)
        {
            var genders = App.Database.SystemCodeDetailsGetByCode("MasterNamesSex");
            var both = genders.Where(x => x.Code == "BothGender").FirstOrDefault();

            //Proposed Names
            var proposedname = new ProposedMasterName
            {
                Name = name,
                CreatedOn = DateTime.Now,
                CreatedById = enumeratorid
            };
            await _database.InsertAsync(proposedname);

            //Master Names
            var newname = new MasterName
            {
                Name = name,
                IsActive = true,
                GenderId = both.Id
            };
            await _database.InsertAsync(newname);

        }


        public virtual void AddOrUpdate<TEntity>(TEntity entity) where TEntity : class
        {
            _database.InsertOrReplaceAsync(entity);
        }
        public virtual async Task<List<TEntity>> GetAll<TEntity>() where TEntity : class, new()
        {
            return await _database.Table<TEntity>().ToListAsync();
        }

        public virtual void Create<TEntity>(TEntity entity) where TEntity : class
        {
            _database.InsertAsync(entity);
        }
        public virtual async Task CreateAsync<TEntity>(TEntity entity) where TEntity : class
        {
            await _database.InsertAsync(entity);
        }
        public virtual async Task AddOrUpdateAsync<TEntity>(TEntity entity) where TEntity : class
        {
            await _database.InsertOrReplaceAsync(entity);
        }
        public virtual async Task UpdateAsync<TEntity>(TEntity entity) where TEntity : class
        {
            await _database.UpdateAsync(entity);
        }
        public virtual void Delete<TEntity>(TEntity entity) where TEntity : class
        {
            _database.DeleteAsync(entity);
        }
        public virtual async Task DeleteAsync<TEntity>(TEntity entity) where TEntity : class
        {
            await _database.DeleteAsync(entity);
        }
        public virtual void Delete<TEntity>(int primarykey) where TEntity : class
        {
            _database.DeleteAsync<TEntity>(primarykey);
        }

        public async Task<Enumerator> GetDefaultUser()
        {
            var user = await _database.Table<Enumerator>().Where(u => u.IsActive == true).FirstOrDefaultAsync();
            return user;
        }

        public void LogoutDefaultUser()
        {
            var sql = "UPDATE User SET IsLoggedIn='0'";
            var result = _database.ExecuteAsync(sql).Result;
            return;
        }


        public async Task<List<T>> GetIDPCampsNamesMatchingAsync<T>(
      string tableName, string code, string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return new List<T>();

            // Resolve type mapping
            var type = Type.GetType(nameSpace + tableName);
            if (type == null)
                throw new InvalidOperationException($"Type {nameSpace + tableName} could not be resolved.");

            TableMapping map = new TableMapping(type);

            // Get the SystemCode record
            var systemCode = await _database.FindWithQueryAsync<SystemCode>("SELECT * FROM [SystemCode] WHERE Code = ? LIMIT 1", code);

            if (systemCode == null)
                return new List<T>();

            string query = $@" SELECT t.* 
                FROM {tableName} t
                INNER JOIN [SystemCodeDetail] d ON t.Description = d.Description
                WHERE d.SystemCodeId = ?
                  AND d.Description LIKE ?
                ORDER BY d.OrderNo ASC
                LIMIT 20";

            var result = await _database.QueryAsync(
                map,
                query,
                systemCode.Id,
                $"%{searchText}%"
            );

            return result.Cast<T>().ToList();
        }
        public List<Location> LocationsGetByEnumerator(int id)
        {
            var q = _database.QueryAsync<Location>("SELECT L.Id,L.Name FROM [Location] L inner JOIN [EnumeratorLocation] EL on L.Id = EL.LocationId and EL.IsActive=1 where EL.EnumeratorId = ?", id).Result.ToList();
            return q.Select(x => new Location { Id = x.Id, Name = x.Name }).ToList();
        }
        public async Task<List<SubLocation>> SubLocationGetById(int id)
        {
            var location = _database.QueryAsync<SubLocation>($"SELECT * FROM [SubLocation] WHERE [Id] = {id}").Result;
            return location;
        }

        public async Task<List<SubLocation>> SubLocationGetByLocationId(int id)
        {
            var subLocation = _database.QueryAsync<SubLocation>($"SELECT * FROM [SubLocation] WHERE [LocationId] = {id}").Result;
            return subLocation;
        }

        public virtual void Update<TEntity>(TEntity entity) where TEntity : class
        {
            _database.UpdateAsync(entity);
        }
        public async Task<List<MasterName>> GetAllMasterNames()
        {
            var masterNames =  _database.QueryAsync<MasterName>("SELECT * FROM [MasterName]").Result;
            return masterNames;
        }
        public virtual void DeleteMember(string memberId)
        {
            var member = App.Database.GetTableRow<RegistrationMember>("RegistrationMember", "Id", memberId);
            App.Database.DeleteAsync(member);
        }

        public async Task<List<SystemCodeDetail>> SystemCodeDetailGetAll()
        {
            var systemcodes = _database.QueryAsync<SystemCodeDetail>("SELECT * FROM [SystemCodeDetail] ORDER BY OrderNo ASC").Result;
            return systemcodes;
        }
        public async Task<List<District>> DistrictsDetailGetAll()
        {
            var districts = _database.QueryAsync<District>("SELECT * FROM [District]").Result;
            return districts;
        }
        public async Task<List<Registration>> GetRegisteredHouseholDetails()
        {
            var reg = _database.QueryAsync<Registration>("SELECT * FROM [Registration]").Result;
            return reg;
        }
        public async Task<Registration> GetRegisteredHouseholDetailsById(string srn)
        {
            var reg = await _database.Table<Registration>().Where(u => u.Srn == srn).FirstOrDefaultAsync();
            return reg;
        }
        public async Task<List<Enumerator>> EnumeratorsGetAll(int id)
        {
            var enumerators = _database.QueryAsync<Enumerator>($"SELECT * FROM [Enumerator] WHERE [SupervisorId] = {id}").Result.ToList();
            return enumerators;
        }

        public SystemCodeDetail SystemCodeDetailGetByCode(string parentCode, string childCode)
        {
            var sql1 = $"SELECT * FROM [SystemCode]  WHERE [Code] = '{parentCode}'";
            Debug.WriteLine(sql1);
            var systemCode = _database.QueryAsync<SystemCode>(sql1).Result.FirstOrDefault();
            if (systemCode != null)
            {
                var sql2 = $"SELECT * FROM [SystemCodeDetail] WHERE [Code] = '{childCode}' AND [SystemCodeId] ={systemCode.Id}  ORDER BY OrderNo ASC";
                Debug.WriteLine(sql2);
                return _database.QueryAsync<SystemCodeDetail>(sql2).Result.FirstOrDefault();
            }
            else
            {
                return null;

            }
        }
        public async Task<SystemCodeDetail?> SystemCodeDetailGetByCodeAsync(string parentCode, string childCode)
        {
            var sql1 = "SELECT * FROM [SystemCode] WHERE [Code] = ?";
            Debug.WriteLine(sql1);

            var systemCodes = await _database.QueryAsync<SystemCode>(sql1, parentCode);
            var systemCode = systemCodes.FirstOrDefault();

            if (systemCode == null)
                return null;

            var sql2 = "SELECT * FROM [SystemCodeDetail] WHERE [Code] = ? AND [SystemCodeId] = ? ORDER BY OrderNo ASC";
            Debug.WriteLine(sql2);

            var systemCodeDetails = await _database.QueryAsync<SystemCodeDetail>(sql2, childCode, systemCode.Id);
            return systemCodeDetails.FirstOrDefault();
        }

        public List<SystemCodeDetail> SystemCodeDetailsGetByCodeId (int id)
        {
            var systemCode = _database.QueryAsync<SystemCode>($"SELECT * FROM SystemCode WHERE Id = '{id}'").Result.FirstOrDefault();

            var systemcodetails = _database.QueryAsync<SystemCodeDetail>($"SELECT * FROM [SystemCodeDetail] WHERE SystemCodeId ={systemCode.Id} ORDER BY OrderNo ASC").Result.OrderBy(x => x.OrderNo).ToList();
            return systemcodetails;
        }

        public async Task<List<SystemCodeDetail>> SystemCodeDetailsGetByCodeIdAsync(int id)
        {
            var systemCode = await _database.QueryAsync<SystemCode>($"SELECT * FROM SystemCode WHERE Id = {id}");

            var systemCodeEntity = systemCode.FirstOrDefault();
            if (systemCodeEntity == null)
                return new List<SystemCodeDetail>(); 

            var systemCodeDetails = await _database.QueryAsync<SystemCodeDetail>($"SELECT * FROM [SystemCodeDetail] WHERE SystemCodeId = {systemCodeEntity.Id} ORDER BY OrderNo ASC");

            return systemCodeDetails.OrderBy(x => x.OrderNo).ToList();
        }


        public SystemCodeDetail SystemCodeDetailGetById(int id)
        {
            var detailcodes = _database.QueryAsync<SystemCodeDetail>($"SELECT * FROM [SystemCodeDetail] WHERE [Id] = {id} ORDER BY OrderNo ASC").Result.FirstOrDefault();
            return detailcodes;
        }
        public async Task<SystemCodeDetail?> SystemCodeDetailGetByIdAsync(int id)
        {
            var detailcodes = await _database.QueryAsync<SystemCodeDetail>( $"SELECT * FROM [SystemCodeDetail] WHERE [Id] = ? ORDER BY OrderNo ASC", id);
            return detailcodes.FirstOrDefault();
        }


        public SystemCodeDetail SystemCodeDetailGetByCode(string code)
        {
            return _database.QueryAsync<SystemCodeDetail>($"SELECT * FROM  SystemCodeDetail WHERE Code = '{code}' ORDER BY OrderNo ASC").Result.FirstOrDefault();
        }

        public async Task<SystemCodeDetail> SystemCodeDetailGetByCodeAsync(string code)
        {
            var results = await _database.QueryAsync<SystemCodeDetail>($"SELECT * FROM SystemCodeDetail WHERE Code = ? ORDER BY OrderNo ASC", code);
            return results.FirstOrDefault();
        }


        public List<SystemCodeDetail> SystemCodeDetailsGetByCode(string code)
        {
            var systemCode = _database.QueryAsync<SystemCode>($"SELECT * FROM SystemCode WHERE Code = '{code}'").Result.FirstOrDefault();

            var systemcodetails = _database.QueryAsync<SystemCodeDetail>($"SELECT * FROM [SystemCodeDetail] WHERE SystemCodeId ={systemCode.Id} ORDER BY OrderNo ASC").Result.OrderBy(x => x.OrderNo).ToList();
            return systemcodetails;
        }
        public async Task<List<SystemCodeDetail>> SystemCodeDetailsGetByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return new List<SystemCodeDetail>();

            var systemCode = await _database.FindWithQueryAsync<SystemCode>(  "SELECT * FROM SystemCode WHERE Code = ? LIMIT 1", code);

            if (systemCode == null)
                return new List<SystemCodeDetail>();

            // Parameterized query with ORDER BY
            var systemCodeDetails = await _database.QueryAsync<SystemCodeDetail>("SELECT * FROM [SystemCodeDetail] WHERE SystemCodeId = ? ORDER BY OrderNo ASC", systemCode.Id);

            return systemCodeDetails;
        }

        public List<object> GetTable(string tableName)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM [" + tableName + "]";
            return _database.QueryAsync(map, query, obj).Result.ToList();
        }

        public T GetTableRow<T>(string tableName, string column, string value)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column + " = '" + value + "'";
            return _database.QueryAsync(map, query, obj).Result.Cast<T>().SingleOrDefault();
        }
        public async Task<T> GetTableRowAsync<T>(string tableName, string column, string value)
        {
            object[] obj = Array.Empty<object>();
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = $"SELECT * FROM {tableName} WHERE {column} = '{value}'";

            var result = await _database.QueryAsync(map, query, obj);
            return result.Cast<T>().FirstOrDefault();
        }

        public async Task<List<T>> GetTableRowsPagedAsync<T>(string tableName, string column, string value, int offset, int pageSize)
        {
            var map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = $"SELECT * FROM {tableName} WHERE {column} = ? LIMIT {pageSize} OFFSET {offset}";
            var result = await _database.QueryAsync(map, query, value);
            return result.Cast<T>().ToList();
        }
        public async Task<List<T>> GetMasterNamesMatchingAsync<T>(string tableName, string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return new List<T>();

            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));

            // Use LIKE only for SQLite
            string query = $@"SELECT * FROM {tableName} WHERE Name LIKE ? LIMIT 20";

            object[] parameters = new object[]
            {
             $"%{searchText}%"
            };

            var result = await _database.QueryAsync(map, query, parameters);
            return result.Cast<T>().ToList();
        }



        public T GetTableRow<T>(string tableName, string column1, string value1, string column2, string value2, string column3, string value3)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column1 + " = '" + value1 + "' AND " + column2 + " = '" + value2 + "' AND " + column3 + " = '" + value3 + "' LIMIT 1";
            return _database.QueryAsync(map, query, obj).Result.Cast<T>().SingleOrDefault();
        }

        public object GetTableRow(string tableName, string column, string value)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column + " = '" + value + "'";
            return _database.QueryAsync(map, query, obj).Result.FirstOrDefault();
        }
        public object GetSingleTableRow(string tableName, string column, string value)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column + " = '" + value + "'";
            return _database.QueryAsync(map, query, obj).Result.FirstOrDefault();
        }



        public object GetTableRow(string tableName, string column1, string value1, string column2, string value2)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column1 + " = '" + value1 + "' AND " + column2 + " = '" + value2 + "' LIMIT 1";
            return _database.QueryAsync(map, query, obj).Result.Single();
        }
        public T GetTableRow<T>(string tableName, string column1, string value1, string column2, string value2)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column1 + " = '" + value1 + "' AND " + column2 + " = '" + value2 + "' LIMIT 1";
            return _database.QueryAsync(map, query, obj).Result.Cast<T>().SingleOrDefault();
        }
        public async Task<List<T>> GetTableRowsAsync<T>(string tableName, string column, string value)
        {
            var map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = $"SELECT * FROM {tableName} WHERE {column} = ?";
            var result = await _database.QueryAsync(map, query, value);
            return result.Cast<T>().ToList();
        }

        public async Task<List<T>> GetTableRowsAsync<T>(string tableName, string column, object[] values)
        {
            if (values == null || values.Length == 0)
                return new List<T>();

            var map = new TableMapping(Type.GetType(nameSpace + tableName));

            var placeholders = string.Join(",", values.Select((_, i) => "?"));
            string query = $"SELECT * FROM {tableName} WHERE {column} IN ({placeholders})";

            var result = await _database.QueryAsync(map, query, values);
            return result.Cast<T>().ToList();
        }

        public List<T> GetTableRows<T>(string tableName, string column1, string value1, string column2, string value2)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column1 + " = '" + value1 + "' AND " + column2 + " = '" + value2;
            return _database.QueryAsync(map, query, obj).Result.Cast<T>().ToList();
        }
        public List<object> GetTableRows(string tableName, string column1, string value1, string column2, string value2)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column1 + " = '" + value1 + "' AND " + column2 + " = '" + value2;
            return _database.QueryAsync(map, query, obj).Result.ToList();
        }

        public List<object> GetTableRows(string tableName, string column, string value)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column + " = '" + value + "'";
            return _database.QueryAsync(map, query, obj).Result.ToList();
        }

        public List<T> GetTableRows<T>(string tableName, string column, string value)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column + " = '" + value + "'";
            return _database.QueryAsync(map, query, obj).Result.Cast<T>().ToList();
        }
        public List<T> GetAllTableRows<T>(string tableName, string column, string value1, string value2)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName + " WHERE " + column + " = '" + value1 + "' OR " + column + " = '" + value2 + "'";

            return _database.QueryAsync(map, query, obj).Result.Cast<T>().ToList();
        }
        public List<T> GetTableRows<T>(string tableName)
        {
            object[] obj = new object[] { };
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName;
            return _database.QueryAsync(map, query, obj).Result.Cast<T>().ToList();
        }

        public async Task<List<T>> GetTableRowsAsync<T>(string tableName)
        {
            object[] obj = Array.Empty<object>();
            TableMapping map = new TableMapping(Type.GetType(nameSpace + tableName));
            string query = "SELECT * FROM " + tableName;

            var result = await _database.QueryAsync(map, query, obj);
            return result.Cast<T>().ToList();
        }

        public async Task<List<RegistrationGpsRecord>> GetMapHouseholds ()
        {
            var systemCode = await _database.FindWithQueryAsync<IdRecord>("SELECT Id FROM SystemCode WHERE Code = ? LIMIT 1", new object [] { "HRS" });
            var systemCodeDetails = (await _database.QueryAsync<IdRecord>("SELECT Id FROM [SystemCodeDetail] WHERE SystemCodeId = ? AND Code IN (?, ?, ?)", new object[] {
                systemCode.Id,
                "Pending",
                "INCH",
                "INCP"
            })).Select(i => i.Id).ToArray();
            var statusPlaceholders = string.Join(", ", systemCodeDetails.Select(i => "?"));
            var households = await _database.QueryAsync<RegistrationGpsRecord>(@$"SELECT
                Id,
                Address,
                PhoneNumber,
                FirstName,
                MiddleName,
                LastName,
                CAST(COALESCE(GpsLatitude, '0') AS REAL) AS GpsLatitude,
                CAST(COALESCE(GpsLongitude, '0') AS REAL) AS GpsLongitude,
                CAST(COALESCE(GpsAltitude, '0') AS REAL) AS GpsAltitude,
                CONCAT(FirstName, ' ', MiddleName, ' ', LastName) AS FullName
                FROM [Registration] WHERE StatusId IN ({statusPlaceholders})", systemCodeDetails.Cast<object>().ToArray());
            return households;
        }
    }

    public class IdRecord
    {
       public int Id { get; set; }
    }

    public class RegistrationGpsRecord
    {
        public int Id { get; set; }
        public double? GpsLatitude { get; set; }
        public double? GpsLongitude { get; set; }
        public double? GpsAltitude { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string FullName { get; set; } = "";
    }
}