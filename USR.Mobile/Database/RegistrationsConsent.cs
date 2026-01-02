using System;
using SQLite;

namespace USR.Mobile.Database
{
    public class RegistrationsConsent
    {
        [PrimaryKey, Unique, AutoIncrement]
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string FamilyName { get; set; }
        public int ConsentNoteId { get; set; }
        public string UniqueIdentifier { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}

