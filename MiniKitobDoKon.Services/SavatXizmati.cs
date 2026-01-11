using MiniKitobDoKon.Models; 

namespace MiniKitobDoKon.Services
{
    public class SavatXizmati
    {
        private List<Kitob> items = new List<Kitob>(); 

        public void SavatgaQosh(Kitob kitob)
        {
            items.Add(kitob);
            Console.WriteLine($"\"{kitob.Nomi}\" xaridingiz savatga qo'shildi!");
        }

        public void SavatniChopEt()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Savat bo'sh.");
                return;
            }

            decimal jami = 0;
            Console.WriteLine("=== Savatdagi kitoblar ===");
            foreach (var item in items)
            {
                Console.WriteLine($"{item.Id} {item.Nomi} ({item.Muallif}) - ${item.Narxi}");
                jami += item.Narxi;
            }
            Console.WriteLine($"Szdan Jami: {jami} $ bo`ldi");
        }
    }
}
