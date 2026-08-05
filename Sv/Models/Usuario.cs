using System;

namespace wbds.Models
{
    public class Usuario
    {
        public string CodU { get; set; }
        public string NomU { get; set; }
        public string PassU { get; set; }
        public int IdRol { get; set; }
        public bool Estado { get; set; }
        public string NombreRol { get; set; }
    }
}
