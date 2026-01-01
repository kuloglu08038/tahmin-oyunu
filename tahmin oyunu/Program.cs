namespace tahmin_oyunu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //• Program 0-100 arasında rastgele bir sayı tutacaktır.
            //• Kullanıcıdan 0-100 arası bir sayı tahmin etmesi istenecektir.  
            //• Kullanıcı tutulan sayıdan büyük sayı tahmin ederse “Daha KÜÇÜK bir sayı deneyiniz” ifadesini görecektir.
            //• Kullanıcı tutulan sayıdan küçük sayı tahmin ederse “Daha BÜYÜK bir sayı deneyiniz” ifadesini görecektir. 
            //• Bu döngü kullanıcının doğru sayıyı tahmin etmesine kadar devam edecektir. 
            //• Kullanıcı doğru sayı bulunduğunda Ekranda: "Tebrikler 10 defada bildiniz" gibi bir bilgilendirme görecektir.

            Random rnd = new Random();
            int sayı = rnd.Next(0, 101);
            int sayaç = 1;
           
                Console.Write("TAHMİNİZİ GİRİNİZ:");
            while (true)
            {
                int tahmin = Convert.ToInt32(Console.ReadLine());
                if (tahmin>sayı)
                {
                    Console.Write("Daha KÜÇÜK bir sayı deneyiniz:");
                    sayaç++;
                }
                else if (tahmin<sayı)
                {
                    Console.Write("Daha BÜYÜK bir sayı deneyiniz:");
                    sayaç++;
                }
                else
                {
                    Console.WriteLine("TEBRİKLER DOĞRU TAHMİN");
                    break;
                }
            }
            Console.WriteLine(sayaç+". denemede bildiniz!");
        }
    }
}
