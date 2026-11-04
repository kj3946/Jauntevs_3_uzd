using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ievadi taisnleņķa trijstūra pirmo kateti");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("Ievadi taisnleņķa trijstūra otro kateti");
            double b = double.Parse(Console.ReadLine()); // Cilvēks ir ievadījis abas taisnleņķa trijstūra katetes
            double c = Math.Sqrt(a*a+b*b); // Aprēķina taisnleņķa trijstūra hipotenūzu
            Console.WriteLine("Taisnleņķa trijstūra hipotenūza ir " + c); // Izvada uz ekrāna taisnleņķa trijstūra hipotenūzu
            Console.WriteLine("Taisnleņķa trijstūra laukums ir " + (a*b/2)); // Aprēķina un izvada uz ekrāna taisnleņķa trijstūra laukumu
            Console.WriteLine("Taisnleņķa trijstūra perimetrs ir " + (a+b+c)); // Aprēķina un izvada taisnleņķa perimetru uz ekrāna
        }
    }
}