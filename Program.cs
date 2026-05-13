using System;
using System.Collections.Generic;
using KrimIS.orm;
using KrimIS.orm.dao;
using KrimIS.orm.dto;
using Microsoft.Data.SqlClient;
using System.Configuration;

internal class Program
{
    static void Main(string[] args)
    {
        Database db = new Database();
        db.Connect();

        string cs = ConfigurationManager.ConnectionStrings["ConnectionStringMsSql"].ConnectionString;
        string addr = GetFirst<string>(cs, "SELECT TOP 1 adresa FROM Adresa ORDER BY adresa");
        int    cid  = GetFirst<int>   (cs, "SELECT TOP 1 cid  FROM Clovek  ORDER BY cid");
        int    pid  = GetFirst<int>   (cs, "SELECT TOP 1 pid  FROM Pripad  ORDER BY pid");
        int    zid  = GetFirst<int>   (cs, "SELECT TOP 1 zid  FROM Zlocin  ORDER BY zid");
        int    evid = GetFirst<int>   (cs, "SELECT TOP 1 evid FROM Dukaz   ORDER BY evid");

        Console.WriteLine($"Adresa: {addr}, cid={cid}, pid={pid}, zid={zid}, evid={evid}\n");

        var osoba = new Clovek { cid=cid, jmeno="Jan", prijmeni="Novák", adresa_trvala=addr, adresa_aktualni=addr, vyska=180, vaha=75, barva_oci="modré", rizikovy_level=1, autor_posledni_aktualizace="admin" };
        Console.WriteLine("F_Update_Osoba_sp:  ret=" + TransactionsDao.F_Update_Osoba_sp(db, osoba, new List<(int pid, int roid)>()));

        var pripad = new Pripad { pid=pid, cislo_pripadu="P2024001", datum_zahajeni=DateTime.Now, stav="Otevřený", priorita=2, typ_pripadu="Krádež", popis="Test", vedouci_pripad="admin", autor_posledni_aktualizace="admin" };
        Console.WriteLine("F_Update_Pripad_sp: ret=" + TransactionsDao.F_Update_Pripad_sp(db, pripad, new List<(int cid, int roid)>(), new List<int>(), new List<int>()));

        var zlocin = new Zlocin { zid=zid, nazev="Loupež", typ="Majetkový", zavaznost=5, datum_zlocinu=DateTime.Now, popis="Test", trestni_stupen="Přečin", misto_zlocinu=addr, autor_posledni_aktualizace="admin" };
        Console.WriteLine("F_Update_Zlocin_sp: ret=" + TransactionsDao.F_Update_Zlocin_sp(db, zlocin, new List<int>()));

        var dukaz = new Dukaz { evid=evid, typ="Fyzický", popis="Nůž", datum_ziskani=DateTime.Now, misto_ziskani=addr, zodpovedna_osoba=cid, stav="Aktivní", autor_posledni_aktualizace="admin" };
        Console.WriteLine("F_Update_Dukaz_sp:  ret=" + TransactionsDao.F_Update_Dukaz_sp(db, dukaz, new List<int>()));

        db.Close();
    }

    static T GetFirst<T>(string cs, string sql)
    {
        using var con = new SqlConnection(cs); con.Open();
        var v = new SqlCommand(sql, con).ExecuteScalar();
        return v == null || v == DBNull.Value ? default! : (T)Convert.ChangeType(v, typeof(T));
    }
}