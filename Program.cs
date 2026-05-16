using System;
using System.Collections.Generic;

class Namized
{
    private int nomre;
    private string ad;
    private string peshe;
    private int tecrube;

    public int Nomre
    {
        get
        {
            return nomre;
        }

        set
        {
            nomre = value;
        }
    }

    public string Ad
    {
        get
        {
            return ad;
        }

        set
        {
            ad = value;
        }
    }

    public string Peshe
    {
        get
        {
            return peshe;
        }

        set
        {
            peshe = value;
        }
    }

    public int Tecrube
    {
        get
        {
            return tecrube;
        }

        set
        {
            tecrube = value;
        }
    }
}

class Program
{
    static List<Namized> namizedler = new List<Namized>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- ISHE QEBUL SISTEMI ---");
            Console.WriteLine("1. Namized elave et");
            Console.WriteLine("2. Namizedlere bax");
            Console.WriteLine("3. Namized axtar");
            Console.WriteLine("4. Namized sil");
            Console.WriteLine("5. Cixis");

            Console.Write("Secim et: ");
            int secim = Convert.ToInt32(Console.ReadLine());

            switch (secim)
            {
                case 1:
                    NamizedElaveEt();
                    break;

                case 2:
                    NamizedleriGoster();
                    break;

                case 3:
                    NamizedAxtar();
                    break;

                case 4:
                    NamizedSil();
                    break;

                case 5:
                    return;

                default:
                    Console.WriteLine("Yanlis secim!");
                    break;
            }
        }
    }

    static void NamizedElaveEt()
    {
        Namized n = new Namized();

        Console.Write("Nomre: ");
        n.Nomre = Convert.ToInt32(Console.ReadLine());

        Console.Write("Ad: ");
        n.Ad = Console.ReadLine();

        Console.Write("Peshe: ");
        n.Peshe = Console.ReadLine();

        Console.Write("Tecrube ili: ");
        n.Tecrube = Convert.ToInt32(Console.ReadLine());

        namizedler.Add(n);

        Console.WriteLine("Namized elave olundu!");
    }

    static void NamizedleriGoster()
    {
        foreach (Namized n in namizedler)
        {
            Console.WriteLine("\nNomre: " + n.Nomre);
            Console.WriteLine("Ad: " + n.Ad);
            Console.WriteLine("Peshe: " + n.Peshe);
            Console.WriteLine("Tecrube: " + n.Tecrube + " il");
        }
    }

    static void NamizedAxtar()
    {
        Console.Write("Ad daxil et: ");
        string ad = Console.ReadLine();

        foreach (Namized n in namizedler)
        {
            if (n.Ad == ad)
            {
                Console.WriteLine("Tapildi!");
                Console.WriteLine(n.Ad);
                Console.WriteLine(n.Peshe);
            }
        }
    }

    static void NamizedSil()
    {
        Console.Write("Silmek ucun nomre daxil et: ");
        int nomre = Convert.ToInt32(Console.ReadLine());

        Namized tapilan =
            namizedler.Find(x => x.Nomre == nomre);

        if (tapilan != null)
        {
            namizedler.Remove(tapilan);
            Console.WriteLine("Silindi!");
        }
        else
        {
            Console.WriteLine("Tapilmadi!");
        }
    }
}