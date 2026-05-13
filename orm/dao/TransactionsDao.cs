using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using KrimIS.orm.dto;
using KrimIS.orm.dao;

namespace KrimIS.orm.dao
{
    public class TransactionsDao
    {

        public static int F_Update_Zlocin_sp(Database pDb, Zlocin z, List<int> novePidList)
        {
            Database db = Database.Connect(pDb);
            int v_ret = 0;

            SqlCommand command = db.CreateCommand("F_Update_Zlocin");
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@p_zid", z.zid);
            command.Parameters.AddWithValue("@p_nazev", z.nazev);
            command.Parameters.AddWithValue("@p_typ", z.typ);
            command.Parameters.AddWithValue("@p_zavaznost", z.zavaznost);
            command.Parameters.AddWithValue("@p_datum_zlocinu", z.datum_zlocinu);
            command.Parameters.AddWithValue("@p_popis", z.popis == null ? (object)DBNull.Value : z.popis);
            command.Parameters.AddWithValue("@p_trestni_stupen", z.trestni_stupen);
            command.Parameters.AddWithValue("@p_misto_zlocinu", z.misto_zlocinu);

            SqlParameter pRet = new SqlParameter("@p_ret", SqlDbType.Int);
            pRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(pRet);

            db.ExecuteNonQuery(command);

            v_ret = Convert.ToInt32(pRet.Value);

            Database.Close(pDb, db);
            return v_ret;
        }

        public static int F_Update_Pripad_sp(Database pDb, Pripad p,
            List<(int cid, int roid)> noveOsoby,
            List<int> noveZlociny,
            List<int> noveDukazy)
        {
            Database db = Database.Connect(pDb);
            int v_ret = 0;

            SqlCommand command = db.CreateCommand("F_Update_Pripad");
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@p_pid", p.pid);
            command.Parameters.AddWithValue("@p_cislo_pripadu", p.cislo_pripadu);
            command.Parameters.AddWithValue("@p_stav", p.stav);
            command.Parameters.AddWithValue("@p_priorita", p.priorita);
            command.Parameters.AddWithValue("@p_typ_pripadu", p.typ_pripadu);
            command.Parameters.AddWithValue("@p_popis", p.popis == null ? (object)DBNull.Value : p.popis);
            command.Parameters.AddWithValue("@p_vedouci_pripad", p.vedouci_pripad);
            command.Parameters.AddWithValue("@p_autor", p.autor_posledni_aktualizace);

            SqlParameter pRet = new SqlParameter("@p_ret", SqlDbType.Int);
            pRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(pRet);

            db.ExecuteNonQuery(command);

            v_ret = Convert.ToInt32(pRet.Value);

            Database.Close(pDb, db);
            return v_ret;
        }

        public static int F_Update_Osoba_sp(Database pDb, Clovek c,
            List<(int pid, int roid)> novePripady)
        {
            Database db = Database.Connect(pDb);
            int v_ret = 0;

            SqlCommand command = db.CreateCommand("F_Update_Osoba");
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@p_cid", c.cid);
            command.Parameters.AddWithValue("@p_jmeno", c.jmeno);
            command.Parameters.AddWithValue("@p_prijmeni", c.prijmeni);
            command.Parameters.AddWithValue("@p_adresa_trvala", c.adresa_trvala);
            command.Parameters.AddWithValue("@p_adresa_aktualni", c.adresa_aktualni);
            command.Parameters.AddWithValue("@p_vyska", c.vyska);
            command.Parameters.AddWithValue("@p_vaha", c.vaha);
            command.Parameters.AddWithValue("@p_barva_oci", c.barva_oci);
            command.Parameters.AddWithValue("@p_barva_vlasu", c.barva_vlasu == null ? (object)DBNull.Value : c.barva_vlasu);
            command.Parameters.AddWithValue("@p_zvlastni_znaky", c.zvlastni_znaky == null ? (object)DBNull.Value : c.zvlastni_znaky);
            command.Parameters.AddWithValue("@p_rizikovy_level", c.rizikovy_level);
            command.Parameters.AddWithValue("@p_autor", c.autor_posledni_aktualizace);
            command.Parameters.AddWithValue("@p_poznamky", c.poznamky == null ? (object)DBNull.Value : c.poznamky);

            SqlParameter pRet = new SqlParameter("@p_ret", SqlDbType.Int);
            pRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(pRet);

            db.ExecuteNonQuery(command);

            v_ret = Convert.ToInt32(pRet.Value);

            Database.Close(pDb, db);
            return v_ret;
        }

        public static int F_Update_Dukaz_sp(Database pDb, Dukaz d,
            List<int> novePidList)
        {
            Database db = Database.Connect(pDb);
            int v_ret = 0;

            SqlCommand command = db.CreateCommand("F_Update_Dukaz");
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@p_evid", d.evid);
            command.Parameters.AddWithValue("@p_typ", d.typ);
            command.Parameters.AddWithValue("@p_popis", d.popis);
            command.Parameters.AddWithValue("@p_datum_ziskani", d.datum_ziskani);
            command.Parameters.AddWithValue("@p_misto_ziskani", d.misto_ziskani);
            command.Parameters.AddWithValue("@p_zodpovedna_osoba", d.zodpovedna_osoba);
            command.Parameters.AddWithValue("@p_stav", d.stav);
            command.Parameters.AddWithValue("@p_autor", d.autor_posledni_aktualizace);
            command.Parameters.AddWithValue("@p_poznamky", d.poznamky == null ? (object)DBNull.Value : d.poznamky);

            SqlParameter pRet = new SqlParameter("@p_ret", SqlDbType.Int);
            pRet.Direction = ParameterDirection.Output;
            command.Parameters.Add(pRet);

            db.ExecuteNonQuery(command);

            v_ret = Convert.ToInt32(pRet.Value);

            Database.Close(pDb, db);
            return v_ret;
        }
    }
}