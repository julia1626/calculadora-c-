using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Calculadora de Média Escolar");

        Console.Write("Digite a primeira nota: ");
        double n1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite a segunda nota: ");
        double n2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite a terceira nota: ");
        double n3 = Convert.ToDouble(Console.ReadLine());

        double media = (n1 + n2 + n3) / 3;

        Console.WriteLine($"\nMédia final: {media:F2}");

        if (media >= 7)
            Console.WriteLine("Status: Aprovado!");
        else if (media >= 5)
            Console.WriteLine("Status: Recuperação.");
        else
            Console.WriteLine("Status: Reprovado.");
    }
}
