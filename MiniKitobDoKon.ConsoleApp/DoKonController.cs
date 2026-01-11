
using MiniKitobDoKon.Models;    
using MiniKitobDoKon.Services;  

namespace MiniKitobDoKon.ConsoleApp
{
    public class DoKonController
    {
        private List<Kitob> kitoblar;   
        private SavatXizmati savat;    

        public DoKonController()
        {
            kitoblar = new List<Kitob>
            {
                new Kitob("1", "Adabiyot", "Alisher Navoiy", 13),
                new Kitob("2", "Sariq Devni minib", "Abdulla Qodiriy", 12),
                new Kitob("3", "O'tkan kunlar", "Sadriddin Ayni", 15),
                new Kitob("4", "Mexrobdan Chayon", "Abdulla Qodiry", 25)
            };

            savat = new SavatXizmati();
        }

        public void Ishlat()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Kitob Do'koni ===");
                Console.WriteLine("1. Kitoblarni ko'rish");
                Console.WriteLine("2. Savatni ko'rish");
                Console.WriteLine("3. Chiqish");
                Console.Write("Tanlovingiz: ");
                string tanlov = Console.ReadLine();
                Console.Clear();

                switch (tanlov)
                {
                    case "1":
                        KitoblarniKorsat();
                        break;
                    case "2":
                        savat.SavatniChopEt();
                        break;
                    case "3":
                        exit = true;
                        Console.WriteLine("Dasturdan chiqildi.");
                        break;
                    default:
                        Console.WriteLine("Noto'g'ri tanlov.");
                        break;
                }
            }
        }

        private void KitoblarniKorsat()
        {
            Console.WriteLine("=== Kitoblar ===");
            for (int i = 0; i<kitoblar.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {kitoblar[i].Nomi} ({kitoblar[i].Muallif}) - ${kitoblar[i].Narxi}");
            }

    Console.Write("Savatga qo'shish uchun kitob raqamini kiriting (orqaga qaytish 0): ");
            if (int.TryParse(Console.ReadLine(), out int index))
            {
                if (index == 0) return;
                if (index > 0 && index <= kitoblar.Count)
                {
                    savat.SavatgaQosh(kitoblar[index - 1]);
                }
                else
{
    Console.WriteLine("Noto'g'ri raqam.");
}
            }
        }
    }
}
