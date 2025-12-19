namespace EsimeneProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int palk = 2345;
            //int kulud = 1122;

            //Console.WriteLine("Kas see kuu kulusid või väljaminekuid oli? (jah/ei)");
            //string kasutajaVastus = "";
            //kasutajaVastus = Console.ReadLine();
            //if (kasutajaVastus == "jah")
            //{
            //    Console.WriteLine("Sisesta kõik kulutused ühe arvuna");
            //    kulud = int.Parse(Console.ReadLine());
            //}

            //int kontojääk = palk - kulud;
            //console.writeline(kontojääk + " puulehte on alles."); // print(kontojääk + " puuehte on alles")
            //console.writeline("palun sisesta oma hästi tehtud töö boonus: ");
            //int boonus = int.parse(console.readline()); // boonus = int(input("palun sisesta oma hästi tehtud töö boonus: "))
            //kontojääk = kontojääk + boonus; // same python
            //console.writeline("sinu lõppväljavõte on: " + kontojääk + " puulehte");

            /*
             * programm küsib kasutajalt tema vanust
             * kui ta on noorem kui 18 öeldakse kasutajale "alaealisi sisse ei lasta"
             * kui on vanem kui 18, pakutakse mojitot
             * 
             */

            int kasutajaVanus = 0;
            Console.WriteLine("Kui vana sa oled?");
            kasutajaVanus = int.Parse(Console.ReadLine());
            if (kasutajaVanus > 18)
            {
                Console.WriteLine("Tere, siin on sinu mojito 🍋‍");
            }
            else
            {
                Console.WriteLine("Alaealisi sisse ei lasta, mine vembutembumaale. ");
            }

            //    /* -= L I H T A N D M E T Ü Ü B I D =- */
            //    string tekst = "mingisugune inimloetav tekstike"; //tekst
            //    char täht = 'A';
            //    int arv = 1; //täisarv
            //    float komakohagaarv = 1.5f; //32bit
            //    double suuremkomakohagaarv = 1.5d; //64bit
            //    decimal kümnendsüsteemiskomakohagaarv = 1.5M;
            //    var x = 123; //Umbmäärase andmetüübiga ajutine muutuja
            //    var y = "ABC";
            //    bool jahvõiei = false; //kas true või false.

            //    /**/
            //    //string sõne = "abc"; //is bäd
            //    string sõne = "abc"; //is gud
            //}
        }
    }
}
