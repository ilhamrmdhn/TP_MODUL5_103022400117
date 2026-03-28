using System.Diagnostics;

class HaloGeneric
{
    public void SapaUser<T>(T user)
    {
        Console.WriteLine("Halo user " + user);
    }
}

﻿class DataGeneric<T>
{
    private T data;

    public DataGeneric(T data)
    {
        this.data = data;
    }

    public void PrintData()
    {
        Console.WriteLine("Data yang tersimpan adalah: " + data);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Generic Method
        HaloGeneric halo = new HaloGeneric();
        halo.SapaUser<string>("Ilham");

        // Generic Class
        DataGeneric<string> data = new DataGeneric<string>("103022400117");
        data.PrintData();

        Console.ReadLine();
    }
}