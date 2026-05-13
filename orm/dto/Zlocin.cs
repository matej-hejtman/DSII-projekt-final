using System;

namespace KrimIS.orm.dto
{
    public class Zlocin
    {
        public int zid { get; set; }
        public int zavaznost { get; set; }
        public string nazev { get; set; }
        public string typ { get; set; }
        public string? popis { get; set; }
        public DateTime datum_zlocinu { get; set; }
        public string misto_zlocinu { get; set; }
        public string trestni_stupen { get; set; }
        public DateTime posledni_aktualizace { get; set; }
        public string autor_posledni_aktualizace { get; set; }
    }
}