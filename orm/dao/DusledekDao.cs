using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using KrimIS.orm.dto;

namespace KrimIS.orm.dao
{
    public class DusledekDao
    {
        private static string SqlExistsDusledekPripad =
            "SELECT COUNT(*) FROM Dusledek_Pripad WHERE cid = @cid AND pid = @pid AND cons_id = @cons_id;";

        public static bool ExistsDusledekPripad(Database pDb, int cid, int pid, int consId)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlExistsDusledekPripad);
            command.Parameters.AddWithValue("@cid", cid);
            command.Parameters.AddWithValue("@pid", pid);
            command.Parameters.AddWithValue("@cons_id", consId);
            int count = db.ExecuteScalar(command);
            Database.Close(pDb, db);
            return count > 0;
        }

        private static string SqlInsertDusledekPripad =
            "INSERT INTO Dusledek_Pripad (cid, pid, cons_id) VALUES (@cid, @pid, @cons_id);";

        public static void InsertDusledekPripad(Database pDb, int cid, int pid, int consId)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlInsertDusledekPripad);
            command.Parameters.AddWithValue("@cid", cid);
            command.Parameters.AddWithValue("@pid", pid);
            command.Parameters.AddWithValue("@cons_id", consId);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlGetOsoby =
            "SELECT cid, pid FROM Dusledek_Pripad WHERE cons_id = @cons_id;";

        public static List<(int cid, int pid)> GetOsoby(Database pDb, int consId)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlGetOsoby);
            command.Parameters.AddWithValue("@cons_id", consId);

            List<(int cid, int pid)> osoby = new List<(int cid, int pid)>();
            using (SqlDataReader reader = db.Select(command))
            {
                while (reader.Read())
                {
                    osoby.Add((reader.GetInt32(0), reader.GetInt32(1)));
                }
            }

            Database.Close(pDb, db);
            return osoby;
        }

        private static string SqlDeleteDusledekPripad =
            "DELETE FROM Dusledek_Pripad WHERE cid = @cid AND pid = @pid AND cons_id = @cons_id;";

        public static void DeleteDusledekPripad(Database pDb, int cid, int pid, int consId)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlDeleteDusledekPripad);
            command.Parameters.AddWithValue("@cid", cid);
            command.Parameters.AddWithValue("@pid", pid);
            command.Parameters.AddWithValue("@cons_id", consId);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlUpdate =
            "UPDATE Dusledek SET nazev = @nazev, typ = @typ, delka = @delka, podminky = @podminky, " +
                "popis = @popis, autor_posledni_aktualizace = @autor, " +
                "poznamky = @poznamky WHERE cons_id = @cons_id;";

        public static void Update(Database pDb, Dusledek dus)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlUpdate);
            command.Parameters.AddWithValue("@cons_id", dus.cons_id);
            command.Parameters.AddWithValue("@nazev", dus.nazev);
            command.Parameters.AddWithValue("@typ", dus.typ);
            command.Parameters.AddWithValue("@delka", dus.delka == null ? (object)System.DBNull.Value : dus.delka);
            command.Parameters.AddWithValue("@podminky", dus.podminky == null ? (object)System.DBNull.Value : dus.podminky);
            command.Parameters.AddWithValue("@popis", dus.popis == null ? (object)System.DBNull.Value : dus.popis);
            command.Parameters.AddWithValue("@autor", dus.autor_posledni_aktualizace);
            command.Parameters.AddWithValue("@poznamky", dus.poznamky == null ? (object)System.DBNull.Value : dus.poznamky);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }
    }
}
