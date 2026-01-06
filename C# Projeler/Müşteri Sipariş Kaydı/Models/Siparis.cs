namespace MusteriSiparisKaydi.Models
{
    public class Siparis
    {
        public int Id { get; set; }
        public string MusteriAdi { get; set; } = string.Empty;
        public DateTime SiparisTarihi { get; set; }
        public decimal SiparisTutari { get; set; }
    }
}



