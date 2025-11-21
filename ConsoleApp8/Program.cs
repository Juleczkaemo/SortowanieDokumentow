using System;

public interface IDokument
{
    string Tytul {  get; }
    DateTime DataUtworzenia { get; }
    void Wyswietl();
}

class Faktura : IDokument
{
    public string Tytul { get; }
    public DateTime DataUtworzenia { get; }
    public decimal Kwota {  get; }

    public Faktura(string tytul, DateTime dataUtworzenia, decimal kwota)
    {
        Tytul = tytul;
        DataUtworzenia = dataUtworzenia;
        Kwota = kwota;
    }

    public void  Wyswietl()
    {
        Console.WriteLine($"Tytul: {Tytul}\n Data utworzenia: {DataUtworzenia}\n Kwota: {Kwota}");
    }
}
class Raport : IDokument
{
    public string Tytul { get; }
    public DateTime DataUtworzenia { get; }
    public string Autor{ get; }

    public Raport(string tytul, DateTime dataUtworzenia, string autor)
    {
        Tytul = tytul;
        DataUtworzenia = dataUtworzenia;
        Autor = autor;
    }

    public void Wyswietl()
    {
        Console.WriteLine($"Tytul: {Tytul}\n Data utworzenia: {DataUtworzenia}\n Autor: {Autor}");
    }
}
class Email : IDokument
{
    public string Tytul { get; }
    public DateTime DataUtworzenia { get; }
    public string Nadawca { get; }

    public Email(string tytul, DateTime dataUtworzenia, string nadawca)
    {
        Tytul = tytul;
        DataUtworzenia = dataUtworzenia;
        Nadawca = nadawca;
    }

    public void Wyswietl()
    {
        Console.WriteLine($"Tytul: {Tytul}\n Data utworzenia: {DataUtworzenia}\n Nadawca: {Nadawca}");
    }
}


class Program
{


    static void Main()
    {
        List<IDokument> dokumenty = new List<IDokument>();

        dokumenty.Add(new Faktura("Faktura", new DateTime(2025, 11, 20), 100));
        dokumenty.Add(new Raport("Raport", new DateTime(2025, 11, 21), "Anna"));
        dokumenty.Add(new Email("Email", new DateTime(2025, 11, 23), "AnnaA"));

        Console.WriteLine("====Wszystkie dokumenty====");
        foreach (var d in dokumenty)
        {
            d.Wyswietl();
        }

        dokumenty.Sort((a,b) => a.DataUtworzenia.CompareTo(b.DataUtworzenia));
        Console.WriteLine("====Posortowane dokumenty====");
        foreach (var d in dokumenty)
        {
            d.Wyswietl();
        }
    }
}