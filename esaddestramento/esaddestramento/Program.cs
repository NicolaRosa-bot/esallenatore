// See https://aka.ms/new-console-template for more information
using System;

enum TipoMostro
{
    Fuoco,
    Acqua,
    Erba,
    Elettrico,
    Roccia
}

enum LivelloEnergia
{
    Basso,
    Medio,
    Alto
}

struct MostroDigitale
{
    public int codice;
    public TipoMostro tipo;
    public LivelloEnergia energia;
    public int eta;
    public int forza;
    public string allenatore;

    public MostroDigitale(int c, TipoMostro t, LivelloEnergia e, int eta, int forza, string a)
    {
        codice = c;
        tipo = t;
        energia = e;
        this.eta = eta;
        this.forza = forza;
        allenatore = a;
    }

    public bool ÈAllenabile()
    {
        return energia != LivelloEnergia.Basso;
    }

    public void CambiaAllenatore(string nuovoAllenatore)
    {
        allenatore = nuovoAllenatore;
    }

    public void Allenati(int punti)
    {
        forza += punti;
        if (forza > 100)
            forza = 100;
    }

    public string Descrizione()
    {
        return "Codice: " + codice +
               " | Tipo: " + tipo +
               " | Energia: " + energia +
               " | Eta: " + eta +
               " | Forza: " + forza +
               " | Allenatore: " + allenatore;
    }

    public bool ÈStanco()
    {
        return energia == LivelloEnergia.Basso;
    }
}

class Program
{
    static MostroDigitale[] centro = new MostroDigitale[5];

    static void Main()
    {
        string scelta;

        do
        {
            Console.WriteLine("CENTRO ADDESTRAMENTO");
            Console.WriteLine("1. Inizializza centro");
            Console.WriteLine("2. Allena un mostro");
            Console.WriteLine("3. Cambia allenatore");
            Console.WriteLine("4. Scambia allenatori");
            Console.WriteLine("5. Visualizza tutti");
            Console.WriteLine("6. Filtra per tipo");
            Console.WriteLine("7. Filtra per energia");
            Console.WriteLine("8. Mostra stanchi");
            Console.WriteLine("e. Esci");

            Console.Write("Scelta: ");
            scelta = Console.ReadLine();

            switch (scelta)
            {
                case "1": Inizializza(); break;
                case "2": Allena(); break;
                case "3": CambiaAllenatore(); break;
                case "4": ScambiaAllenatori(); break;
                case "5": Visualizza(); break;
                case "6": FiltraTipo(); break;
                case "7": FiltraEnergia(); break;
                case "8": MostraStanchi(); break;
            }

        } while (scelta != "e");
    }

    static void Inizializza()
    {
        for (int i = 0; i < centro.Length; i++)
        {
            Console.WriteLine("\nMostro " + (i + 1));

            Console.Write("Codice: ");
            int codice = int.Parse(Console.ReadLine());

            Console.WriteLine("Tipo (0=Fuoco,1=Acqua,2=Erba,3=Elettrico,4=Roccia): ");
            TipoMostro tipo = (TipoMostro)int.Parse(Console.ReadLine());

            Console.WriteLine("Energia (0=Basso,1=Medio,2=Alto): ");
            LivelloEnergia energia = (LivelloEnergia)int.Parse(Console.ReadLine());

            Console.Write("Eta: ");
            int eta = int.Parse(Console.ReadLine());

            Console.Write("Forza: ");
            int forza = int.Parse(Console.ReadLine());

            Console.Write("Allenatore: ");
            string allenatore = Console.ReadLine();

            centro[i] = new MostroDigitale(codice, tipo, energia, eta, forza, allenatore);
        }
    }

    static int CercaPerCodice(int codice)
    {
        for (int i = 0; i < centro.Length; i++)
        {
            if (centro[i].codice == codice)
                return i;
        }
        return -1;
    }

    static void Allena()
    {
        Console.Write("Codice mostro: ");
        int codice = int.Parse(Console.ReadLine());

        int indice = CercaPerCodice(codice);

        if (indice != -1)
        {
            if (centro[indice].ÈAllenabile())
            {
                Console.Write("Punti allenamento: ");
                int punti = int.Parse(Console.ReadLine());
                centro[indice].Allenati(punti);
                Console.WriteLine("Allenamento completato!");
            }
            else
            {
                Console.WriteLine("Mostro stanco!");
            }
        }
        else
        {
            Console.WriteLine("Mostro non trovato.");
        }
    }

    static void CambiaAllenatore()
    {
        Console.Write("Codice mostro: ");
        int codice = int.Parse(Console.ReadLine());

        int indice = CercaPerCodice(codice);

        if (indice != -1)
        {
            Console.Write("Nuovo allenatore: ");
            string nuovo = Console.ReadLine();
            centro[indice].CambiaAllenatore(nuovo);
        }
    }

    static void ScambiaAllenatori()
    {
        Console.Write("Primo codice: ");
        int c1 = int.Parse(Console.ReadLine());

        Console.Write("Secondo codice: ");
        int c2 = int.Parse(Console.ReadLine());

        int i1 = CercaPerCodice(c1);
        int i2 = CercaPerCodice(c2);

        if (i1 != -1 && i2 != -1)
        {
            string temp = centro[i1].allenatore;
            centro[i1].allenatore = centro[i2].allenatore;
            centro[i2].allenatore = temp;

            Console.WriteLine("Scambio effettuato!");
        }
    }

    static void Visualizza()
    {
        for (int i = 0; i < centro.Length; i++)
        {
            Console.WriteLine(centro[i].Descrizione());
        }
    }

    static void FiltraTipo()
    {
        Console.WriteLine("Tipo (0-4): ");
        TipoMostro tipo = (TipoMostro)int.Parse(Console.ReadLine());

        for (int i = 0; i < centro.Length; i++)
        {
            if (centro[i].tipo == tipo)
                Console.WriteLine(centro[i].Descrizione());
        }
    }

    static void FiltraEnergia()
    {
        Console.WriteLine("Energia (0-2): ");
        LivelloEnergia energia = (LivelloEnergia)int.Parse(Console.ReadLine());

        for (int i = 0; i < centro.Length; i++)
        {
            if (centro[i].energia == energia)
                Console.WriteLine(centro[i].Descrizione());
        }
    }

    static void MostraStanchi()
    {
        for (int i = 0; i < centro.Length; i++)
        {
            if (centro[i].ÈStanco())
                Console.WriteLine(centro[i].Descrizione());
        }
    }
}
