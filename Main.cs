namespace hello_github;

public class Main
{
    private string nom;

    public string Nom { get; set; }

    public Main(string monNom)
    {
        Nom = monNom;
    }
    public void AfficherNom()
    {
        Console.WriteLine($"Hello, GitHub! Je m'appelle {Nom}");
    }
}