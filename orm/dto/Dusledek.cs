using System;

namespace KrimIS.orm.dto
{
    public class Dusledek
    {
        public int cons_id { get; set; }
        public string nazev { get; set; }
        public string typ { get; set; }
        public int? delka { get; set; }
        public string? podminky { get; set; }
        public string? popis { get; set; }
        public DateTime posledni_aktualizace { get; set; }
        public string autor_posledni_aktualizace { get; set; }
        public string? poznamky { get; set; }
    }
}