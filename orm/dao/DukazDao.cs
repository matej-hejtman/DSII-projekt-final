using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using KrimIS.orm.dto;

namespace KrimIS.orm.dao
{
    public class DukazDao
    {
        private static string SqlExists =
            "SELECT COUNT(*) FROM Dukaz WHERE evid = @evid;";

        public static bool Exists(Database pDb, int evid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlExists);
            command.Parameters.AddWithValue("@evid", evid);
            int count = db.ExecuteScalar(command);
            Database.Close(pDb, db);
            return count > 0;
        }

        private static string SqlInsert =
            "INSERT INTO Dukaz (typ, popis, datum_ziskani, misto_ziskani, zodpovedna_osoba, " +
                "stav, datum_registrace, autor_posledni_aktualizace, poznamky) " +
                    "OUTPUT Inserted.evid " +
                    "VALUES (@typ, @popis, @datum_ziskani, @misto_ziskani, @zodpovedna_osoba, " +
                        "@stav, GETDATE(), @autor, @poznamky);";

        public static void Insert(Database pDb, Dukaz d)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlInsert);
            command.Parameters.AddWithValue("@typ", d.typ);
            command.Parameters.AddWithValue("@popis", d.popis);
            command.Parameters.AddWithValue("@datum_ziskani", d.datum_ziskani);
            command.Parameters.AddWithValue("@misto_ziskani", d.misto_ziskani);
            command.Parameters.AddWithValue("@zodpovedna_osoba", d.zodpovedna_osoba);
            command.Parameters.AddWithValue("@stav", d.stav);
            command.Parameters.AddWithValue("@autor", d.autor_posledni_aktualizace);
            command.Parameters.AddWithValue("@poznamky", d.poznamky == null ? (object)System.DBNull.Value : d.poznamky);

            d.evid = db.ExecuteScalar(command);
            Database.Close(pDb, db);
        }

        private static string SqlGetPripady =
            "SELECT pid FROM Pripad_Dukaz WHERE evid = @evid;";

        public static List<int> GetPripady(Database pDb, int evid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlGetPripady);
            command.Parameters.AddWithValue("@evid", evid);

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

        private static string SqlUpdate =
            "UPDATE Dukaz SET typ = @typ, popis = @popis, datum_ziskani = @datum_ziskani, " +
                "misto_ziskani = @misto_ziskani, zodpovedna_osoba = @zodpovedna_osoba, stav = @stav, " +
                "autor_posledni_aktualizace = @autor, poznamky = @poznamky " +
                    "WHERE evid = @evid;";

        public static void Update(Database pDb, Dukaz d)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlUpdate);
            command.Parameters.AddWithValue("@evid", d.evid);
            command.Parameters.AddWithValue("@typ", d.typ);
            command.Parameters.AddWithValue("@popis", d.popis);
            command.Parameters.AddWithValue("@datum_ziskani", d.datum_ziskani);
            command.Parameters.AddWithValue("@misto_ziskani", d.misto_ziskani);
            command.Parameters.AddWithValue("@zodpovedna_osoba", d.zodpovedna_osoba);
            command.Parameters.AddWithValue("@stav", d.stav);
            command.Parameters.AddWithValue("@autor", d.autor_posledni_aktualizace);
            command.Parameters.AddWithValue("@poznamky", d.poznamky == null ? (object)System.DBNull.Value : d.poznamky);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlUpdateMisto =
            "UPDATE Dukaz SET misto_ziskani = @misto_ziskani WHERE evid = @evid;";

        public static void UpdateMisto(Database pDb, int evid, string mistoZiskani)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlUpdateMisto);
            command.Parameters.AddWithValue("@evid", evid);
            command.Parameters.AddWithValue("@misto_ziskani", mistoZiskani);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }
    }
}
