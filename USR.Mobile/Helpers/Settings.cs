using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace USR.Mobile.Helpers
{
    public class Settings
    {
        private const string AccessTokenExpirationDateKey = "token_expiry_key";

        private const string AccessTokenIssuedDateKey = "token_issued_key";

        private const string AccessTokenTypeKey = "token_type_key";

        private const string AccessTokenKey = "token_key";

        private const string EnumeratorIdKey = "enumerator_id_key";

        private const string AttemptedPushKey = "attempted_push";

        private const string DatabaseIdKey = "azure_database";

        private const string EmailKey = "email_key";

        private const string UserNameKey = "username_key";

        private const string DeviceSerialNumberKey = "DeviceSerialNumber_Key";

        private const string FavoriteModeKey = "favorites_only";

        private const string FirstNameKey = "firstname_key";

        private const string FirstRunKey = "first_run";

        private const string GooglePlayCheckedKey = "play_checked";

        private const string HasSetReminderKey = "set_a_reminder";

        private const bool HasSyncedDataDefault = false;

        private const string HasSyncedDataKey = "has_synced_down";

        private const string HasSyncedDataUpwardsKey = "has_synced_upwards";

        private const string HasSyncedDataDownwardsKey = "has_synced_downwards";

        private const string LastFavoriteTimeKey = "last_favorite_time";

        private const string LastNameKey = "lastname_key";

        private const string SupervisorKey = "supervisorKey_key";

        private const string IsEnumeratorKey = "IsEnumerator_Key";

        private const string IsSuperVisorKey = "IsSuperVisor_Key";

        private const string LastSyncKey = "last_sync";

        private const string LastDownloadKey = "download_sync";

        private const string UserLoginTimeKey = "lastlogin_sync";

        private const string LastSyncDownKey = "last_sync_down";

        private const string LastSyncUpKey = "last_sync_up";

        private const string LoggedInKey = "logged_in";

        private const int LoginAttemptsDefault = 0;

        private const string RegistrationPlanIdKey = "RegistrationPlanId_Key";

        private const string EnumerationAreaKey = "EnumerationArea_Key";

        private const string LoginAttemptsKey = "login_attempts";

        private const bool NeedsSyncDefault = true;

        private const string NeedsSyncKey = "needs_sync";

        private const string PasswordKey = "password_key";

        private const string DistrictKey = "district_key";

        private const string PositionKey = "position_key";

        private const string PushNotificationsEnabledKey = "push_enabled";

        private const string PushRegisteredKey = "push_registered";

        private static readonly bool AttemptedPushDefault = false;

        private static readonly int DatabaseIdDefault = 0;

        private static readonly int EnumeratorIdDefault = 0;

        private static readonly int EnumerationAreaIdDefault = 0;

        private static readonly int LogginDuration = 0;

        private static readonly string EnumerationAreaNameDefaultKey = "EnumerationAreaName_Key";

        private static readonly string EnumerationAreaNameDefault = string.Empty;

        private static readonly bool FirstRunDefault = true;

        private static readonly bool GooglePlayCheckedDefault = false;

        private static readonly bool HasSetReminderDefault = false;

        private static readonly DateTime LastSyncDefault = DateTime.Now;

        private static readonly DateTime LastDownloadfault = DateTime.Now;

        private static readonly DateTime UserLoginTimedDefault = DateTime.Now;

        private static readonly bool LoggedInDefault = false;

        private static readonly bool PushNotificationsEnabledDefault = false;

        private static readonly bool PushRegisteredDefault = false;

        private static Settings settings;

        private readonly string emailDefault = "admin@test.com";

        private readonly string passwordDefault = "@Admin890";

        private readonly string supervisorDefault = string.Empty;

        private readonly string firstNameDefault = string.Empty;

        private readonly string UserNameDefault = string.Empty;

        private readonly string DeviceSerialNumberDefault = string.Empty;

        private readonly string lastNameDefault = string.Empty;

        private readonly string positionDefault = string.Empty;

        private readonly string districtDefault = string.Empty;

        private readonly string tokenDefault = string.Empty;

        private readonly string RegistrationCentreDefault = string.Empty;

        private static readonly bool IsEnumeratorDefault = false;

        private static readonly bool IsSuperVisorDefault = false;


        private bool isConnected;

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Gets or sets the current settings. This should always be used
        /// </summary>
        /// <value>The current.</value>
        public static Settings Current
        {
            get
            {
                return settings ?? (settings = new Settings());
            }
        }
        public static void Reset()
        {
            settings = new();
        }
        public static string ServerAppVersion
        {
            get
            {
                return Preferences.Default.Get("ServerAppVersion", AppInfo.VersionString);
            }
            set
            {
                Preferences.Default.Set("ServerAppVersion", value);
            }
        }
        public static int DatabaseId
        {
            get
            {
                return Preferences.Default.Get(DatabaseIdKey, DatabaseIdDefault);
            }

            set
            {
                Preferences.Default.Set(DatabaseIdKey, value);
            }
        }

        public int EnumeratorId
        {
            get
            {
                return Preferences.Default.Get(EnumeratorIdKey, EnumeratorIdDefault);
            }

            set
            {
                Preferences.Default.Set(EnumeratorIdKey, value);
            }
        }

        public int EnumerationAreaId
        {
            get
            {
                return Preferences.Default.Get(EnumerationAreaKey, EnumerationAreaIdDefault);
            }

            set
            {
                Preferences.Default.Set(EnumerationAreaKey, value);
            }
        }
        public int RegistrationPlanId
        {
            get
            {
                return Preferences.Default.Get(RegistrationPlanIdKey, 0);
            }

            set
            {
                Preferences.Default.Set(RegistrationPlanIdKey, value);
            }
        }

        public DateTime UserLoginTime
        {
            get
            {
                return Preferences.Default.Get(UserLoginTimeKey, UserLoginTimedDefault);
            }

            set
            {
                Preferences.Default.Set(UserLoginTimeKey, value);
            }
        }



        public string EnumerationAreaName
        {
            get
            {
                return Preferences.Default.Get(EnumerationAreaNameDefaultKey, EnumerationAreaNameDefault);
            }

            set
            {
                Preferences.Default.Set(EnumerationAreaNameDefaultKey, value);
            }
        }
        public string UserName
        {
            get
            {
                return Preferences.Default.Get(UserNameKey, UserNameDefault);
            }

            set
            {
                Preferences.Default.Set(UserNameKey, value);
            }
        }
     
        public string DeviceSerialNumber
        {
            get
            {
                return Preferences.Default.Get(DeviceSerialNumberKey, this.DeviceSerialNumberDefault);
            }

            set
            {
                Preferences.Default.Set(DeviceSerialNumberKey, value);
            }
        }
        public string Supervisor
        {
            get
            {
                return Preferences.Default.Get(SupervisorKey, supervisorDefault);
            }

            set
            {
                Preferences.Default.Set(SupervisorKey, value);
            }
        }
        public string District
        {
            get
            {
                return Preferences.Default.Get(DistrictKey, districtDefault);
            }

            set
            {
                Preferences.Default.Set(DistrictKey, value);
            }
        }
        public bool IsEnumerator
        {
            get
            {
                return Preferences.Default.Get(IsEnumeratorKey, IsEnumeratorDefault);
            }

            set
            {
                Preferences.Default.Set(IsEnumeratorKey, value);
            }
        }

        public bool IsSuperVisor
        {
            get
            {
                return Preferences.Default.Get(IsSuperVisorKey, IsSuperVisorDefault);
            }

            set
            {
                Preferences.Default.Set(IsSuperVisorKey, value);
            }
        }
        public DateTime AccessTokenIssuedDate
        {
            get => Preferences.Default.Get(AccessTokenIssuedDateKey, DateTime.Now);
            set
            {
                Preferences.Default.Set(AccessTokenIssuedDateKey, value);
            }
        }

        public DateTime AccessTokenExpirationDate
        {
            get => Preferences.Default.Get(AccessTokenExpirationDateKey, DateTime.Now);
            set
            {
                 Preferences.Default.Set(AccessTokenExpirationDateKey, value);
            }
        }

        public string AccessToken
        {
            get => Preferences.Default.Get(AccessTokenKey, this.tokenDefault);

            set
            {
                Preferences.Default.Set(AccessTokenKey, value);
            }
        }

        public string AccessTokenType
        {
            get => Preferences.Default.Get(AccessTokenTypeKey, this.tokenDefault);

            set
            {
                Preferences.Default.Set(AccessTokenTypeKey, value);
            }
        }

        public bool AttemptedPush
        {
            get
            {
                return Preferences.Default.Get(AttemptedPushKey, AttemptedPushDefault);
            }

            set
            {
                Preferences.Default.Set(AttemptedPushKey, value);
            }
        }

        public string Email
        {
            get
            {
                return Preferences.Default.Get(EmailKey, this.emailDefault);
            }

            set
            {
                Preferences.Default.Set(EmailKey, this.emailDefault);
            }
        }

        public string FirstName
        {
            get
            {
                return Preferences.Default.Get(FirstNameKey, this.firstNameDefault);
            }

            set
            {
                Preferences.Default.Set(FirstNameKey, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the user wants to see favorites only.
        /// </summary>
        /// <value><c>true</c> if favorites only; otherwise, <c>false</c>.</value>
        public bool FirstRun
        {
            get
            {
                return Preferences.Default.Get(FirstRunKey, FirstRunDefault);
            }

            set
            {
                Preferences.Default.Set(FirstRunKey, value);
            }
        }

        public bool GooglePlayChecked
        {
            get
            {
                return Preferences.Default.Get(GooglePlayCheckedKey, GooglePlayCheckedDefault);
            }

            set
            {
                Preferences.Default.Set(GooglePlayCheckedKey, value);
            }
        }

        public bool HasSetReminder
        {
            get
            {
                return Preferences.Default.Get(HasSetReminderKey, HasSetReminderDefault);
            }

            set
            {
                Preferences.Default.Set(HasSetReminderKey, value);
            }
        }

        public bool HasSyncedDataDownwards
        {
            get
            {
                return Preferences.Default.Get(HasSyncedDataDownwardsKey, HasSyncedDataDefault);
            }

            set
            {
                Preferences.Default.Set(HasSyncedDataDownwardsKey, value);
            }
        }

        public bool HasSyncedDataUpwards
        {
            get
            {
                return Preferences.Default.Get(HasSyncedDataUpwardsKey, HasSyncedDataDefault);
            }

            set
            {
                Preferences.Default.Set(HasSyncedDataUpwardsKey, value);
            }
        }

        public bool IsConnected
        {
            get
            {
                return isConnected;
            }

            set
            {
                if (isConnected == value)
                    return;
                isConnected = value;
            }
        }

        public string LastName
        {
            get
            {
                return Preferences.Default.Get(LastNameKey, this.lastNameDefault);
            }

            set
            {
                Preferences.Default.Set(LastNameKey, value);
            }
        }

        public DateTime LastSyncDown
        {
            get
            {
                return Preferences.Default.Get(LastSyncDownKey, LastDownloadfault);
            }

            set
            {
                Preferences.Default.Set(LastSyncDownKey, value);
            }
        }

        public DateTime LastSync
        {
            get
            {
                return Preferences.Default.Get(LastSyncKey, LastSyncDefault);
            }

            set
            {
                Preferences.Default.Set(LastSyncKey, value);
            }
        }


        public DateTime LastDownloadOn
        {
            get
            {
                return Preferences.Default.Get(LastDownloadKey, LastSyncDefault);
            }

            set
            {
                Preferences.Default.Set(LastDownloadKey, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the user wants to see favorites only.
        /// </summary>
        /// <value><c>true</c> if favorites only; otherwise, <c>false</c>.</value>
        public bool LoggedIn
        {
            get
            {
                return Preferences.Default.Get(LoggedInKey, LoggedInDefault);
            }

            set
            {
                Preferences.Default.Set(LoggedInKey, value);
            }
        }

        public int LoginAttempts
        {
            get
            {
                return Preferences.Default.Get(LoginAttemptsKey, LoginAttemptsDefault);
            }

            set
            {
                Preferences.Default.Set(LoginAttemptsKey, value);
            }
        }

        public bool NeedsSync
        {
            get
            {
                return Preferences.Default.Get(NeedsSyncKey, NeedsSyncDefault)
                       || LastSync < DateTime.Now.AddDays(-1);
            }

            set
            {
                Preferences.Default.Set(NeedsSyncKey, value);
            }
        }

        public string Password
        {
            get
            {
                return Preferences.Default.Get(PasswordKey, this.passwordDefault);
            }

            set
            {
                Preferences.Default.Get(PasswordKey, value);
            }
        }

        public string Position
        {
            get
            {
                return Preferences.Default.Get(PositionKey, this.positionDefault);
            }

            set
            {
                Preferences.Default.Set(PositionKey, value);
            }
        }

        public bool PushNotificationsEnabled
        {
            get
            {
                return Preferences.Default.Get(PushNotificationsEnabledKey, PushNotificationsEnabledDefault);
            }

            set
            {
                Preferences.Default.Set(PushNotificationsEnabledKey, value);
            }
        }

        public bool PushRegistered
        {
            get
            {
                return Preferences.Default.Get(PushRegisteredKey, PushRegisteredDefault);
            }

            set
            {
                Preferences.Default.Set(PushRegisteredKey, value);
            }
        }
        public bool IsLoggedIn => !string.IsNullOrWhiteSpace(Email);

        public string UserDisplayName => IsLoggedIn ? $"{FirstName} {LastName}" : "Sign In";


        public static Settings AppSettings
        {
            get
            {
                return settings ?? (settings = new Settings());
            }
        }

        public static object Secure { get; set; }

        public static int UpdateDatabaseId()
        {
            return DatabaseId++;
        }


    }
}