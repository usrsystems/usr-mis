using SQLite;

namespace BaxMIS.Mobile.Interface
{
    public interface ISQLite
    {
        SQLiteConnection GetConnection();
    }
}