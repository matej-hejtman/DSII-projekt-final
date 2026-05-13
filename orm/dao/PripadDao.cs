using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using KrimIS.orm.dto;

namespace KrimIS.orm.dao
{
    public class PripadDao
    {
        private static string SqlExists =
            "SELECT COUNT(*) FROM Pripad WHERE pid = @pid;";

        public static bool Exists(Database pDb, int pid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlExists);
            command.Parameters.AddWithValue("@pid", pid);
            int count = db.ExecuteScalar(command);
            Database.Close(pDb, db);
            return count > 0;
        }

        private static string SqlExistsCislo =
            "SELECT COUNT(*) FROM Pripad WHERE cislo_pripadu = @cislo;";

        public static bool ExistsCisloPripadu(Database pDb, string cislo)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlExistsCislo);
            command.Parameters.AddWithValue("@cislo", cislo);
            int count = db.ExecuteScalar(command);
            Database.Close(pDb, db);
            return count > 0;
        }

        private static string SqlInsert =
            "INSERT INTO Pripad (cislo_pripadu, datum_zahajeni, stav, priorita, " +
                "typ_pripadu, popis, vedouci_pripad, autor_posledni_aktualizace) " +
                    "OUTPUT Inserted.pid " +
                "VALUES (@cislo_pripadu, @datum_zahajeni, @stav, @priorita, " +
                    "@typ_pripadu, @popis, @vedouci_pripad, @autor);";

        public static void Insert(Database pDb, Pripad p)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlInsert);
            command.Parameters.AddWithValue("@cislo_pripadu", p.cislo_pripadu);
            command.Parameters.AddWithValue("@datum_zahajeni", p.datum_zahajeni);
            command.Parameters.AddWithValue("@stav", p.stav);
            command.Parameters.AddWithValue("@priorita", p.priorita);
            command.Parameters.AddWithValue("@typ_pripadu", p.typ_pripadu);
            command.Parameters.AddWithValue("@popis", p.popis == null ? (object)System.DBNull.Value : p.popis);
            command.Parameters.AddWithValue("@vedouci_pripad", p.vedouci_pripad);
            command.Parameters.AddWithValue("@autor", p.autor_posledni_aktualizace);

            p.pid = db.ExecuteScalar(command);
            Database.Close(pDb, db);
        }

        private static string SqlInsertClovekPripad =
            "INSERT INTO Clovek_Pripad (cid, pid, roid) VALUES (@cid, @pid, @roid);";

        public static void InsertClovekPripad(Database pDb, int cid, int pid, int roid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlInsertClovekPripad);
            command.Parameters.AddWithValue("@cid", cid);
            command.Parameters.AddWithValue("@pid", pid);
            command.Parameters.AddWithValue("@roid", roid);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlExistsPripadZlocin =
            "SELECT COUNT(*) FROM Pripad_Zlocin WHERE pid = @pid AND zid = @zid;";

        public static bool ExistsPripadZlocin(Database pDb, int pid, int zid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlExistsPripadZlocin);
            command.Parameters.AddWithValue("@pid", pid);
            command.Parameters.AddWithValue("@zid", zid);
            int count = db.ExecuteScalar(command);
            Database.Close(pDb, db);
            return count > 0;
        }

        private static string SqlInsertPripadZlocin =
            "INSERT INTO Pripad_Zlocin (pid, zid) VALUES (@pid, @zid);";

        public static void InsertPripadZlocin(Database pDb, int pid, int zid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlInsertPripadZlocin);
            command.Parameters.AddWithValue("@pid", pid);
            command.Parameters.AddWithValue("@zid", zid);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlInsertPripadDukaz =
            "INSERT INTO Pripad_Dukaz (pid, evid) VALUES (@pid, @evid);";

        public static void InsertPripadDukaz(Database pDb, int pid, int evid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlInsertPripadDukaz);
            command.Parameters.AddWithValue("@pid", pid);
            command.Parameters.AddWithValue("@evid", evid);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlUpdateClovekPripadRole =
            "UPDATE Clovek_Pripad SET roid = @roid WHERE cid = @cid AND pid = @pid;";

        public static void UpdateClovekPripadRole(Database pDb, int cid, int pid, int roid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlUpdateClovekPripadRole);
            command.Parameters.AddWithValue("@cid", cid);
            command.Parameters.AddWithValue("@pid", pid);
            command.Parameters.AddWithValue("@roid", roid);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlGetOsoby =
            "SELECT cid FROM Clovek_Pripad WHERE pid = @pid;";

        public static List<int> GetOsoby(Database pDb, int pid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlGetOsoby);
            command.Parameters.AddWithValue("@pid", pid);

            List<int> osoby = new List<int>();
            using (SqlDataReader reader = db.Select(command))
            {
                while (reader.Read())
                {
                    osoby.Add(reader.GetInt32(0));
                }
            }

            Database.Close(pDb, db);
            return osoby;
        }

        private static string SqlDeleteClovekPripad =
            "DELETE FROM Clovek_Pripad WHERE cid = @cid AND pid = @pid;";

        public static void DeleteClovekPripad(Database pDb, int cid, int pid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlDeleteClovekPripad);
            command.Parameters.AddWithValue("@cid", cid);
            command.Parameters.AddWithValue("@pid", pid);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlGetZlociny =
            "SELECT zid FROM Pripad_Zlocin WHERE pid = @pid;";

        public static List<int> GetZlociny(Database pDb, int pid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlGetZlociny);
            command.Parameters.AddWithValue("@pid", pid);

            List<int> zlociny = new List<int>();
            using (SqlDataReader reader = db.Select(command))
            {
                while (reader.Read())
                {
                    zlociny.Add(reader.GetInt32(0));
                }
            }

            Database.Close(pDb, db);
            return zlociny;
        }

        private static string SqlGetDukazy =
            "SELECT evid FROM Pripad_Dukaz WHERE pid = @pid;";

        public static List<int> GetDukazy(Database pDb, int pid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlGetDukazy);
            command.Parameters.AddWithValue("@pid", pid);

            List<int> dukazy = new List<int>();
            using (SqlDataReader reader = db.Select(command))
            {
                while (reader.Read())
                {
                    dukazy.Add(reader.GetInt32(0));
                }
            }

            Database.Close(pDb, db);
            return dukazy;
        }

        private static string SqlDeletePripadDukaz =
            "DELETE FROM Pripad_Dukaz WHERE pid = @pid AND evid = @evid;";

        public static void DeletePripadDukaz(Database pDb, int pid, int evid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlDeletePripadDukaz);
            command.Parameters.AddWithValue("@pid", pid);
            command.Parameters.AddWithValue("@evid", evid);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlUpdate =
            "UPDATE Pripad SET cislo_pripadu = @cislo_pripadu, datum_ukonceni = @datum_ukonceni, " +
                "stav = @stav, priorita = @priorita, typ_pripadu = @typ_pripadu, popis = @popis, " +
                "poznamky = @poznamky, vedouci_pripad = @vedouci_pripad, posledni_aktualizace = GETDATE(), " +
                "autor_posledni_aktualizace = @autor WHERE pid = @pid;";

        public static void Update(Database pDb, Pripad p)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlUpdate);
            command.Parameters.AddWithValue("@pid", p.pid);
            command.Parameters.AddWithValue("@cislo_pripadu", p.cislo_pripadu);
            command.Parameters.AddWithValue("@datum_ukonceni",
                p.datum_ukonceni == null ? (object)DBNull.Value : p.datum_ukonceni);
            command.Parameters.AddWithValue("@stav", p.stav);
            command.Parameters.AddWithValue("@priorita", p.priorita);
            command.Parameters.AddWithValue("@typ_pripadu", p.typ_pripadu);
            command.Parameters.AddWithValue("@popis",
                p.popis == null ? (object)DBNull.Value : p.popis);
            command.Parameters.AddWithValue("@poznamky",
                p.poznamky == null ? (object)DBNull.Value : p.poznamky);
            command.Parameters.AddWithValue("@vedouci_pripad", p.vedouci_pripad);
            command.Parameters.AddWithValue("@autor", p.autor_posledni_aktualizace);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }
    }
}
