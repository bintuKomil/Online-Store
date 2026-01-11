namespace MiniKitobDoKon.Models
{
    public class Kitob
    {
        public string Id { get; set; }
        public string Nomi { get; set; }
        public string Muallif { get; set; }
        public decimal Narxi { get; set; }

        public Kitob(string id,  string nomi, string muallif, decimal narxi)
        {
            Id = id;
            Nomi = nomi;
            Muallif = muallif;
            Narxi = narxi;
        }
    }
}
