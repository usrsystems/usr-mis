using System;
using SQLite;

namespace USR.Mobile.Database
{
    public class LogEntry
    {
        //[PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public DateTime Timestamp { get; set; }

        //public string FormattedTimestamp => Timestamp.ToString("yyyy-MM-dd HH:mm:ss"); 

        public string StackTrace { get; set; }
        public string Message { get; set; }
    }
}

