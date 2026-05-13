using System;

namespace KrimIS.orm.dto
{
    public class Dukaz
    {
        public int evid { get; set; }
        public string typ { get; set; } 
        public string popis { get; set; } 
        public DateTime datum_ziskani { get; set; }
        public string misto_ziskani { get; set; }
        public int zodpovedna_osoba { get; set; }
        public string stav { get; set; }
        public DateTime datum_registrace { get; set; }
        public DateTime posledni_aktualizace { get; set; }
        public string autor_posledni_aktualizace { get; set; }
        public string? poznamky { get; set; }
    }
}