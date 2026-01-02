using System;
using System.Collections.Generic;
using Android.Content;
using Android.Database.Sqlite;
using Android.Util;


namespace FacePassAndroid
{
   public class DatabaseHelper : SQLiteOpenHelper
{
    private const string DatabaseName = "facepass.db";
    private const int DatabaseVersion = 2; // Increment for schema change

    public DatabaseHelper(Context context) : base(context, DatabaseName, null, DatabaseVersion) { }

    public override void OnCreate(SQLiteDatabase db)
    {
        db.ExecSQL(@"CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                FaceToken TEXT UNIQUE NOT NULL,
                GroupName TEXT NOT NULL DEFAULT 'default-group',
                CreatedAt INTEGER DEFAULT (strftime('%s', 'now'))
             );");
    }

    public override void OnUpgrade(SQLiteDatabase db, int oldVersion, int newVersion)
    {
        db.ExecSQL("DROP TABLE IF EXISTS Users");
        db.ExecSQL("DROP TABLE IF EXISTS Faces");
        db.ExecSQL("DROP TABLE IF EXISTS Groups");
        OnCreate(db);
    }
    
    public long InsertUser(string name, string faceToken, string groupName = "default-group")
    {
        Log.Debug("FacePass", $"💾 Inserting: {name}, token: {faceToken?.Length} chars");
        
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(faceToken))
            return -1;

        using var db = WritableDatabase;
        
        var values = new ContentValues();
        values.Put("Name", name.Trim());
        values.Put("FaceToken", faceToken);
        values.Put("GroupName", groupName);
        values.Put("CreatedAt", Java.Lang.JavaSystem.CurrentTimeMillis() / 1000);

        try
        {
            long result = db.Insert("Users", null, values);
            Log.Debug("FacePass", $"📊 Insert result: {result}");
            return result;
        }
        catch (Exception ex)
        {
            Log.Error("FacePass", $"❌ Insert failed: {ex.Message}");
            return -1;
        }
    }

    public UserInfo GetUserByFaceToken(string faceToken)
    {
        using var db = ReadableDatabase;
        using var cursor = db.Query("Users", null, "FaceToken = ?", new[] { faceToken }, null, null, null);
        
        if (cursor.MoveToFirst())
        {
            return new UserInfo
            {
                Id = cursor.GetLong(cursor.GetColumnIndex("Id")),
                Name = cursor.GetString(cursor.GetColumnIndex("Name")),
                FaceToken = cursor.GetString(cursor.GetColumnIndex("FaceToken")),
                GroupName = cursor.GetString(cursor.GetColumnIndex("GroupName")),
                CreatedAt = cursor.GetLong(cursor.GetColumnIndex("CreatedAt"))
            };
        }
        return null;
    }

    public List<UserInfo> GetAllUsers()
    {
        var users = new List<UserInfo>();
        using var db = ReadableDatabase;
        using var cursor = db.Query("Users", null, null, null, null, null, "CreatedAt DESC");
    
        while (cursor.MoveToNext())
        {
            users.Add(new UserInfo
            {
                Id = cursor.GetLong(cursor.GetColumnIndex("Id")),
                Name = cursor.GetString(cursor.GetColumnIndex("Name")),
                FaceToken = cursor.GetString(cursor.GetColumnIndex("FaceToken")),
                GroupName = cursor.GetString(cursor.GetColumnIndex("GroupName")),
                CreatedAt = cursor.GetLong(cursor.GetColumnIndex("CreatedAt"))
            });
        }
        return users;
    }

    public bool DeleteUserByFaceToken(string faceToken)
    {
        using var db = WritableDatabase;
        return db.Delete("Users", "FaceToken = ?", new[] { faceToken }) > 0;
    }
    
    public int GetUserCount()
    {
        using var db = ReadableDatabase;
        using var cursor = db.RawQuery("SELECT COUNT(*) FROM Users", null);
        cursor.MoveToFirst();
        return cursor.GetInt(0);
    }
}
}