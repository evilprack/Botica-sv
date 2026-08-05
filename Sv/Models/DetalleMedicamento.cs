using System;

namespace wbds.Models
{
    public class DetalleMedicamento
    {
        public long ID { get; set; }
        public string CODM { get; set; }
        public string CODP { get; set; }
        public string CODL { get; set; }
        public string CodU { get; set; }
        public int Cant { get; set; }
        public decimal PCompra { get; set; }
        public decimal PVenta { get; set; }
        public bool Estado { get; set; }
    }
}
