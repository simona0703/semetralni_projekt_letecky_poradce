using System.Security.Cryptography;

string again = "a";
while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("=======================================");
    Console.WriteLine("=============Simona Veselá=============");
    Console.WriteLine("=======================================");
    Console.WriteLine("===========Semestrální práce===========");
    Console.WriteLine("=======================================");
    Console.WriteLine("============Letecký poradce============");
    Console.WriteLine("=======================================");
    Console.WriteLine();
//stejný index v každém poli -> stejné město
//Města, ze kterých si uživatel může vybrat.
    string[] města = { "Řím", "Paříž", "Londýn", "Barcelona", "Reykjavík", "Atény", "Lisabon", "Dubaj", "Bali", "Vídeň" };
//Orientační ceny pro jednu osobu, v Kč (stejné pořadí jako města), letenky jsou z Prahy tam i zpět.
    int[] cenyletenek = { 3000, 3500, 3200, 3800, 8500, 4200, 4500, 11000, 19000, 2500 };
//denní náklady cca (stejné pořadí jako města).
    int[] dennínáklady = { 2200, 2900, 3100, 2300, 3800, 1800, 1900, 3000, 1300, 2400 };
//Výlety a vstupné celkem.
    int[] výlety = { 1500, 2000, 2200, 1500, 4000, 1500, 1200, 3000, 2500, 1500 };

//Aktivity pro kažjé město (ve stejném pořadí jak jsou města vypsaná).  
    string[] příroda = 
    {
        "Procházka v parku Villa Borghese, výlet k jezeru Bracciano.",
        "Lucemburské zahrady, Boulogneský lesík.",
        "Hyde Park, pozorování jelenů v Richmond Parku.",
        "Túra na horu Montserrat, park Güell.",
        "Gejríry,vodopád Gullfoss, národní park thingvellir.",
        "Výstup na vrch Lykabettus, výlet lodí na ostrov Hydra.",
        "Výlet do hor v Sintře, ústesy u mysu Cabo da Roca",
        "Safari v poušti, jízda na velbloudech.",
        "rýžová pole, výstup na sopku Batur, vodopády.",
        "Vídeňský les, plavba po dunaji.",
    };

    string[] kultura = 
    {
        "Koloseum, Vatikánská muzea, Pantheon",
        "Muzeumm Louvre, Eiffelova věž, katedrála Notre-Dame",
        "Britské muzeum, Tower of London",
        "Sagrada Familia, Gotická čtvrť",
        "Národní muzeum, kostel Hallagrímskirkja",
        "Akropolis, Archeologické muzeum",
        "čtvrť Belém, hrad svatého Jiří",
        "Stará čtvrť Al Fahidi, muzeum budousnosti",
        "chrámy v Ubudu, tradiční balijský tanec",
        "zámek Schönbrunn, Státní opera",
    };

    string[] zážitky =
    {
        "kurz vaření těstovin, projížďka na skútru",
        "Plavba po Seině, kabaret Moulin Rouge",
        "muzikál na West Endu, vyhlídkové kolo London Eye",
        "stadion Camp Nou, večer s flamencem",
        "pozorování velryb, lov polární zárě (v zimě)",
        "ochutnávka řeckých jídel, západ slunce na mysu Sounion",
        "jízda tramvají č. 28, večer s hudbou fado",
        "vyhlídka Burdž Chalífa, sjíždění písečných dun",
        "surfování, šnorchlování, houpačka nad džunglí",
        "zábavní park Prátr, koncert klasické hudby",    
    };

    string[] pohoda = 
    {
        "zmrzlina u fontány di Trevi, posezení na náměstí",
        "kavárny na Montmartru, nákupy",
        "odpolední čaj, procházka po trzích",
        "pláž Barceloneta, tapas bary",
        "termální lázně Blue Lagoon",
        "pláže athénské riviéry, tavérny ve čtvrti Plaka",
        "pláže v Cascais, kavárny s koláčky pastel de nata",
        "pláž jumeirah, hotelové bazény",
        "masáže, lázně a pláže",
        "Vídeňské kavárny, Sachrův dort", 
    };

//výběr města
    Console.WriteLine("===========================================================");
    Console.WriteLine("Vyberte si město kam chcete letět:");
    Console.WriteLine("===========================================================");
    Console.WriteLine();
    for (int i = 0; i < města.Length; i++)
    {
        Console.WriteLine("===========================================================");
        Console.Write("{0} - ", i + 1);
        Console.ForegroundColor = ConsoleColor.Green; //zelené písmo měst
        Console.Write(města[i]);
        Console.ResetColor(); //konec barvy
        Console.WriteLine("  (letenka tam i zpět {0} Kč, den {1} Kč)", cenyletenek[i], dennínáklady[i]);
    }
    Console.WriteLine();
    Console.Write("Vaše volba (volbu zadejte v číslech): ");
    int město;
    while (!int.TryParse(Console.ReadLine(), out město) || město < 1 || město > města.Length)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Nezadali jste správně. Zadejte číslo 1 - 10: ");
        Console.ResetColor();
    }
    int index = město -1; //pole se čísluje od 0
    //zadání rozpočtu
    //kontrola budgetu u každého města
    int minimum = cenyletenek[index] + dennínáklady[index] + výlety[index];
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Do města {0} potřebujete alespoň {1} Kč", města[index], minimum);
    Console.ResetColor();
    Console.WriteLine("Zadejte svůj rozpočet v Kč (celé číslo): ");
    int rozpočet;
    int počet = 0;
    while (!int.TryParse(Console.ReadLine(), out rozpočet))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Nezadali jste celé číslo, zkuste to znovu: ");
        Console.ResetColor();
    }

    while (rozpočet < minimum)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        if (rozpočet < 6400)
        {
            Console.WriteLine("Levnější dovolenou než za 6400 Kč nenabízíme.");
        }
        Console.WriteLine("Do města {0} potřebujete alespoň {1} Kč.", města[index], minimum);
        Console.ResetColor();

        Console.WriteLine("Máte vyšší rozpočet? (a/n): ");
        string odpověď = Console.ReadLine() ?? "";
        while (odpověď != "a" && odpověď != "n")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Napište pouze počáteční písmeno (a/n): ");
            Console.ResetColor();
         odpověď = Console.ReadLine() ?? "";
        }

        if (odpověď == "a")
        {
            Console.WriteLine("Zadejte nový rozpočet v Kč: ");
            while (!int.TryParse(Console.ReadLine(), out rozpočet))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Nezadali jste celé číslo, zkuste to znovu: ");
                Console.ResetColor();
            }
        }
        else
        {
            if (rozpočet >= 6400)
            {
                Console.WriteLine("S tímto rozpočtem se můžete podívat do:");
                for (int i = 0; i < města.Length; i++)
                {
                    if (cenyletenek[i] + výlety[i] + dennínáklady[i] <= rozpočet)
                    {
                        Console.WriteLine("{0} - {1}", i + 1, města[i]);
                        počet++;
                    }
                }
            }

            odpověď = "n";
            if (počet > 0)
            {
                Console.WriteLine("Chcete jiné město? (a/n): ");
                odpověď = Console.ReadLine() ?? "";
            }

            if (odpověď != "a")
            {
                Console.WriteLine("Děkujeme za použití našeho programu!");
                return;
            }

            Console.WriteLine("Zadejte číslo města ze seznamu: ");
            int novéMěsto;
            while (!int.TryParse(Console.ReadLine(), out novéMěsto) || novéMěsto < 1 || novéMěsto > města.Length
            || cenyletenek[novéMěsto - 1] + výlety[novéMěsto - 1] + dennínáklady[novéMěsto - 1] > rozpočet)
            {
                Console.WriteLine("Vyberte číslo ze seznamu: ");
            }
            index = novéMěsto - 1;
            minimum = cenyletenek[index] + výlety[index] + dennínáklady[index];
        }
    }

    //výběr aktivit
    Console.WriteLine();
    Console.WriteLine("Vaše plány v daném městě?");
    Console.WriteLine("1 - příroda");
    Console.WriteLine("2 - kultura");
    Console.WriteLine("3 - zážitky");
    Console.WriteLine("4 - pohoda");
    Console.WriteLine("Vaše volba (zadejte v číslech): "); 
    Console.WriteLine();
    int volba;
    while (!int.TryParse(Console.ReadLine(), out volba) || volba < 1 || volba > 4)
    {
         Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Nezadali jste správné číslo. Zadejte prosím znovu (1 - 4): ");
        Console.ResetColor();
    }
    
    string[] aktivity = příroda;
    if (volba == 2) aktivity = kultura;
    if (volba == 3) aktivity = zážitky;
    if (volba == 4) aktivity = pohoda;

    string[] nazvyaktivit = { "příroda", "kultura", "zážitky", "pohoda" };

    //výsledek uživatele
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine("=================Váš plán====================");
    Console.WriteLine("Destinace:   {0}", města[index]);
    Console.WriteLine("Rozpočet:    {0} Kč", rozpočet);
    Console.WriteLine("Aktivita:    {0}", nazvyaktivit[volba -1]);
    Console.WriteLine("Tip:         {0}", aktivity[index]);
    Console.WriteLine("=============================================");
    Console.ResetColor();

    //od rozpočtu odečteme letenky a výlety, zbytek je na jednotlivé dny
    int zbytek = rozpočet - cenyletenek[index] - výlety[index];
    int dny = zbytek / dennínáklady[index]; //celočíselné dělení = jen celé dny

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("=================Náklady=====================");
    Console.WriteLine("Letenky:        -{0}", cenyletenek[index]);
    Console.WriteLine("Výlety (cca):   -{0}", výlety[index]);
    Console.WriteLine("Náklady na den:  {0}", dennínáklady[index]);
    Console.WriteLine("=============================================");
    Console.ResetColor();
    Console.WriteLine();

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("Počet dní, které tam můžete být: {0}", dny);
    Console.WriteLine("Za pobyt zaplatíte {0} Kč a zbude Vám {1} Kč.", dny * dennínáklady[index], zbytek - dny * dennínáklady[index]);
    Console.ResetColor();

    Console.Write("Pro opakování programu stiskněte klávesu a, a následně klávesu enter");
    again = Console.ReadLine() ?? "";
}