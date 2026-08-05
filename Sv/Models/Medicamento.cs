using System;

namespace wbds.Models
{
    public class Medicamento
    {
        public string CODM { get; set; }
        public string DESM { get; set; }
        public DateTime? FECHA { get; set; }
        public bool Estado { get; set; }
    }
}
