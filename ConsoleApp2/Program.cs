using System;
namespace ConsoleApp2;
class Program {

    static void Main(string[] args)
    {   Console.WriteLine("Enter a binary integer (0s and 1s):");
          string Binary = Console.ReadLine();
        int PowersOfTwo = 1;
        int DecimalValue = 0;
        for (int i = Binary.Length - 1; i >= 0; i--) {
            int currentDigit = Binary[i] - '0';
            DecimalValue += currentDigit * PowersOfTwo;
            PowersOfTwo *= 2;
            
        
        }
        Console.WriteLine($"Decimal Number: {DecimalValue}");



    }
}        


