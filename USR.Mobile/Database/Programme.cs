using SQLite;

namespace USR.Mobile.Database
{
    public class Programme
    {
        [PrimaryKey, Unique]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }
}