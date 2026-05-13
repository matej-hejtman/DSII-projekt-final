using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using KrimIS.orm.dto;

namespace KrimIS.orm.dao
{
    public class ClovekDao
    {
        private static string SqlExists =
            "SELECT COUNT(*) FROM Clovek WHERE cid = @cid;";

        public static bool Exists(Database pDb, int cid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlExists);
            command.Parameters.AddWithValue("@cid", cid);
            int count = db.ExecuteScalar(command);
            Database.Close(pDb, db);
            return count > 0;
        }

        private static string SqlExistsRC =
            "SELECT COUNT(*) FROM Clovek WHERE rodne_cislo = @rodne_cislo;";

        public static bool ExistsRodneCislo(Database pDb, string rodne_cislo)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlExistsRC);
            command.Parameters.AddWithValue("@rodne_cislo", rodne_cislo);
            int count = db.ExecuteScalar(command);
            Database.Close(pDb, db);
            return count > 0;
        }

        private static string SqlInsert =
            "INSERT INTO Clovek (rodne_cislo, jmeno, prijmeni, datum_narozeni, misto_narozeni, " +
                "pohlavi, statni_obcanstvi, adresa_trvala, adresa_aktualni, vyska, vaha, " +
                "barva_oci, barva_vlasu, zvlastni_znaky, rizikovy_level, pocet_pripadu, " +
                "pocet_odsouzeni, datum_registrace, autor_posledni_aktualizace, poznamky) " +
            "OUTPUT Inserted.cid " +
            "VALUES (@rodne_cislo, @jmeno, @prijmeni, @datum_narozeni, @misto_narozeni, " +
                "@pohlavi, @statni_obcanstvi, @adresa_trvala, @adresa_aktualni, @vyska, @vaha, " +
                "@barva_oci, @barva_vlasu, @zvlastni_znaky, @rizikovy_level, 0, " +
                "0, GETDATE(), @autor, @poznamky);";

        public static void Insert(Database pDb, Clovek c)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlInsert);

            command.Parameters.AddWithValue("@rodne_cislo", c.rodne_cislo);
            command.Parameters.AddWithValue("@jmeno", c.jmeno);
            command.Parameters.AddWithValue("@prijmeni", c.prijmeni);
            command.Parameters.AddWithValue("@datum_narozeni", c.datum_narozeni);
            command.Parameters.AddWithValue("@misto_narozeni", c.misto_narozeni);
            command.Parameters.AddWithValue("@pohlavi", c.pohlavi.ToString());
            command.Parameters.AddWithValue("@statni_obcanstvi", c.statni_obcanstvi);
            command.Parameters.AddWithValue("@adresa_trvala", c.adresa_trvala);
            command.Parameters.AddWithValue("@adresa_aktualni", c.adresa_aktualni);
            command.Parameters.AddWithValue("@vyska", c.vyska);
            command.Parameters.AddWithValue("@vaha", c.vaha);
            command.Parameters.AddWithValue("@barva_oci", c.barva_oci);
            command.Parameters.AddWithValue("@barva_vlasu", c.barva_vlasu == null ? (object)System.DBNull.Value : c.barva_vlasu);
            command.Parameters.AddWithValue("@zvlastni_znaky", c.zvlastni_znaky == null ? (object)System.DBNull.Value : c.zvlastni_znaky);
            command.Parameters.AddWithValue("@rizikovy_level", c.rizikovy_level);
            command.Parameters.AddWithValue("@autor", c.autor_posledni_aktualizace);
            command.Parameters.AddWithValue("@poznamky", c.poznamky == null ? (object)System.DBNull.Value : c.poznamky);

            c.cid = db.ExecuteScalar(command);

            Database.Close(pDb, db);
        }

        private static string SqlUpdatePocetPripadu =
            "UPDATE Clovek SET pocet_pripadu = @pocet WHERE cid = @cid;";

        public static void UpdatePocetPripadu(Database pDb, int cid, int pocet)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlUpdatePocetPripadu);
            command.Parameters.AddWithValue("@pocet", pocet);
            command.Parameters.AddWithValue("@cid", cid);
            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }

        private static string SqlGetPripady =
            "SELECT pid FROM Clovek_Pripad WHERE cid = @cid;";

        public static List<int> GetPripady(Database pDb, int cid)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlGetPripady);
            command.Parameters.AddWithValue("@cid", cid);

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
            "UPDATE Clovek SET jmeno = @jmeno, prijmeni = @prijmeni, adresa_trvala = @adresa_trvala, " +
                "adresa_aktualni = @adresa_aktualni, vyska = @vyska, vaha = @vaha, barva_oci = @barva_oci, " +
                "barva_vlasu = @barva_vlasu, zvlastni_znaky = @zvlastni_znaky, rizikovy_level = @rizikovy_level, " +
                "pocet_pripadu = @pocet_pripadu, autor_posledni_aktualizace = @autor, poznamky = @poznamky WHERE cid = @cid;";

        public static void Update(Database pDb, Clovek c)
        {
            Database db = Database.Connect(pDb);
            SqlCommand command = db.CreateCommand(SqlUpdate);

            command.Parameters.AddWithValue("@cid", c.cid);
            command.Parameters.AddWithValue("@jmeno", c.jmeno);
            command.Parameters.AddWithValue("@prijmeni", c.prijmeni);
            command.Parameters.AddWithValue("@adresa_trvala", c.adresa_trvala);
            command.Parameters.AddWithValue("@adresa_aktualni", c.adresa_aktualni);
            command.Parameters.AddWithValue("@vyska", c.vyska);
            command.Parameters.AddWithValue("@vaha", c.vaha);
            command.Parameters.AddWithValue("@barva_oci", c.barva_oci);
            command.Parameters.AddWithValue("@barva_vlasu", c.barva_vlasu == null ? (object)System.DBNull.Value : c.barva_vlasu);
            command.Parameters.AddWithValue("@zvlastni_znaky", c.zvlastni_znaky == null ? (object)System.DBNull.Value : c.zvlastni_znaky);
            command.Parameters.AddWithValue("@rizikovy_level", c.rizikovy_level);
            command.Parameters.AddWithValue("@pocet_pripadu", c.pocet_pripadu);
            command.Parameters.AddWithValue("@autor", c.autor_posledni_aktualizace);
            command.Parameters.AddWithValue("@poznamky", c.poznamky == null ? (object)System.DBNull.Value : c.poznamky);

            db.ExecuteNonQuery(command);
            Database.Close(pDb, db);
        }
    }
}
