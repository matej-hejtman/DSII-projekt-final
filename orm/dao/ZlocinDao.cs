using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using KrimIS.orm.dto;

namespace KrimIS.orm.dao
{
    public class ZlocinDao
    {
        private static string SqlExists =
            "SELECT COUNT(*) FROM Zlocin WHERE zid = @zid;";

        public static bool Exists(Database pDb, int zid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlExists);
            command.Parameters.AddWithValue("@zid", zid);
            int count = db.ExecuteScalar(command);
            Database.Close(pDb, db);
            return count > 0;
        }

        private static string SqlInsert =
            "INSERT INTO Zlocin (nazev, typ, zavaznost, datum_zlocinu, popis, " +
                "misto_zlocinu, trestni_stupen, autor_posledni_aktualizace) " +
                    "OUTPUT Inserted.zid " +
            "VALUES (@nazev, @typ, @zavaznost, @datum_zlocinu, @popis, " +
                "@misto_zlocinu, @trestni_stupen, @autor);";

        public static void Insert(Database pDb, Zlocin z)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlInsert);
            command.Parameters.AddWithValue("@nazev", z.nazev);
            command.Parameters.AddWithValue("@typ", z.typ);
            command.Parameters.AddWithValue("@zavaznost", z.zavaznost);
            command.Parameters.AddWithValue("@datum_zlocinu", z.datum_zlocinu);
            command.Parameters.AddWithValue("@popis", z.popis == null ? (object)System.DBNull.Value : z.popis);
            command.Parameters.AddWithValue("@misto_zlocinu", z.misto_zlocinu);
            command.Parameters.AddWithValue("@trestni_stupen", z.trestni_stupen);
            command.Parameters.AddWithValue("@autor", z.autor_posledni_aktualizace);

            z.zid = db.ExecuteScalar(command);
            Database.Close(pDb, db);
        }

        private static string SqlGetPripady =
            "SELECT pid FROM Pripad_Zlocin WHERE zid = @zid;";

        public static List<int> GetPripady(Database pDb, int zid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlGetPripady);
            command.Parameters.AddWithValue("@zid", zid);

            List<int> pripady = new List<int>();
            using (SqlDataReader reader = db.Select(command))
            {
                while (reader.Read())
                {
                    pripady.Add(reader.GetInt32(0));
                }
            }

            Database.Close(pDb, db);
            return pripady;
        }

        private static string SqlDeletePripadZlocin =
            "DELETE FROM Pripad_Zlocin WHERE pid = @pid AND zid = @zid;";

        public static void DeletePripadZlocin(Database pDb, int pid, int zid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlDeletePripadZlocin);
            command.Parameters.AddWithValue("@pid", pid);
            command.Parameters.AddWithValue("@zid", zid);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlUpdate =
            "UPDATE Zlocin SET zavaznost = @zavaznost, nazev = @nazev, typ = @typ, popis = @popis, " +
                "datum_zlocinu = @datum_zlocinu, misto_zlocinu = @misto_zlocinu, trestni_stupen = @trestni_stupen, " +
                "autor_posledni_aktualizace = @autor WHERE zid = @zid;";

        public static void Update(Database pDb, Zlocin z)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlUpdate);
            command.Parameters.AddWithValue("@zid", z.zid);
            command.Parameters.AddWithValue("@zavaznost", z.zavaznost);
            command.Parameters.AddWithValue("@nazev", z.nazev);
            command.Parameters.AddWithValue("@typ", z.typ);
            command.Parameters.AddWithValue("@popis", z.popis == null ? (object)System.DBNull.Value : z.popis);
            command.Parameters.AddWithValue("@datum_zlocinu", z.datum_zlocinu);
            command.Parameters.AddWithValue("@misto_zlocinu", z.misto_zlocinu);
            command.Parameters.AddWithValue("@trestni_stupen", z.trestni_stupen);
            command.Parameters.AddWithValue("@autor", z.autor_posledni_aktualizace);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlUpdateMisto =
            "UPDATE Zlocin SET misto_zlocinu = @misto_zlocinu WHERE zid = @zid;";

        public static void UpdateMisto(Database pDb, int zid, string mistoZlocinu)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlUpdateMisto);
            command.Parameters.AddWithValue("@zid", zid);
            command.Parameters.AddWithValue("@misto_zlocinu", mistoZlocinu);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }
    }
}
