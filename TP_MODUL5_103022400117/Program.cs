using System.Diagnostics;

class HaloGeneric
{
    public void SapaUser<T>(T user)
    {
        Console.WriteLine("Halo user " + user);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Generic Method
        HaloGeneric halo = new HaloGeneric();
        halo.SapaUser<string>("Ilham");

        Console.ReadLine();
    }
}