using System.Data;
using MySqlConnector;
using SqlKata.Compilers;
using SqlKata.Execution;

namespace VorderingenPortaal;

public static class DbHelper
{
    private static IDbConnection GetConnection()
    {
        return new MySqlConnection("Server=localhost;Database=Vordering;Uid=root;Pwd=Test@1234!;");
    }

    public static QueryFactory CreateQueryFactory()
    {
        var compiler = new MySqlCompiler();
        var db = new QueryFactory(DbHelper.GetConnection(), compiler);
        db.Logger = Console.WriteLine;
        
        return db;
    }
}