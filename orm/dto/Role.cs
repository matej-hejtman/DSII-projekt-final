using System;

namespace KrimIS.orm.dto
{
    public class Role
    {
        public int roid { get; set; }
        public string nazev { get; set; }
        public string? popis { get; set; }
        public bool aktivni { get; set; }
        public DateTime posledni_aktualizace { get; set; }
        public string? autor_posledni_aktualizace { get; set; }
        public string? poznamky { get; set; }
    }
}