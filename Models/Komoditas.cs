namespace Millio.Models
{
    public class Komoditas
    {
        public int IdKomoditas { get; set; }
        public string NamaKomoditas { get; set; }
        public string Satuan { get; set; }
        public decimal HargaPerKg { get; set; }
        public decimal BiayaGilingPerKg { get; set; }
        public System.DateTime UpdatedAt { get; set; }
    }
}
