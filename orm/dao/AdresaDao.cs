using Microsoft.Data.SqlClient;
using KrimIS.orm.dto;

namespace KrimIS.orm.dao
{
    public class AdresaDao
    {
        private static string SqlExists = "SELECT COUNT(*) FROM Adresa WHERE adresa = @adresa;";

        public static bool Exists(Database pDb, string adresa)
        {
            Database db = Database.Connect(pDb);

            SqlCommand command = db.CreateCommand(SqlExists);
            command.Parameters.AddWithValue("@adresa", adresa);

            int count = db.ExecuteScalar(command);

            Database.Close(pDb, db);

            return count > 0;
        }

        private static string SqlInsert = 
            
            "INSERT INTO Adresa (adresa, ulice, cislo_popisne, mesto, psc, stat) " +
                "VALUES (@adresa, @ulice, @cislo_popisne, @mesto, @psc, @stat);";

        public static void Insert(Database pDb, Adresa a)
        {
            Database db = Database.Connect(pDb);

            SqlCommand command = db.CreateCommand(SqlInsert);
            command.Parameters.AddWithValue("@adresa", a.adresa);
            command.Parameters.AddWithValue("@ulice", a.ulice);
            command.Parameters.AddWithValue("@cislo_popisne", a.cislo_popisne);
            command.Parameters.AddWithValue("@mesto", a.mesto);
            command.Parameters.AddWithValue("@psc", a.psc);
            command.Parameters.AddWithValue("@stat", a.stat);

            db.ExecuteNonQuery(command);

            Database.Close(pDb, db);
        }

        private static string SqlUpdate =
            "UPDATE Adresa SET ulice = @ulice, cislo_popisne = @cislo_popisne, mesto = @mesto, " +
                "psc = @psc, stat = @stat WHERE adresa = @adresa;";

        public static void Update(Database pDb, Adresa a)
        {
            Database db = Database.Connect(pDb);

            SqlCommand command = db.CreateCommand(SqlUpdate);
            command.Parameters.AddWithValue("@adresa", a.adresa);
            command.Parameters.AddWithValue("@ulice", a.ulice);
            command.Parameters.AddWithValue("@cislo_popisne", a.cislo_popisne);
            command.Parameters.AddWithValue("@mesto", a.mesto);
            command.Parameters.AddWithValue("@psc", a.psc);
            command.Parameters.AddWithValue("@stat", a.stat);

            db.ExecuteNonQuery(command);

            Database.Close(pDb, db);
        }
    }
}
