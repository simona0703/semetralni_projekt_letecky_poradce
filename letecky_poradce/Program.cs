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
    string[] příroda = {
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

    string[] kultura = {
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

    string[] zážitky = {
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

    string[] pohoda = {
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
    Console.WriteLine("Vyberte si město kam chcete letět:");
    for (int i = 0; i < města.Length; i++)
    {
        Console.Write("{0} -", i + 1);
        Console.ForegroundColor = ConsoleColor.Green; //zelené písmo měst
        Console.Write(města[i]);
        Console.ResetColor(); //konec barvy
        Console.WriteLine("(letenka tam, i zpět {0} Kč, den {1} Kč)", cenyletenek[i], dennínáklady[i]);
    }
    Console.Write("Pro opakování programu stiskněte klávesu a. a následně klávesu enter");
    again = Console.ReadLine() ?? "";
}