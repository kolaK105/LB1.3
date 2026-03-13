
using System;
using lb3;

namespace StringApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            

            str CB1 = new str();
            str CB2 = new str("abcd");
            str temp = new str("efgh");
            str CB3 = new str(temp);

            Console.WriteLine($"СВ1: '{CB1.GetData()}' (довжина: {CB1.GetLength()})");
            Console.WriteLine($"СВ2: '{CB2.GetData()}' (довжина: {CB2.GetLength()})");
            Console.WriteLine($"СВ3: '{CB3.GetData()}' (довжина: {CB3.GetLength()})\n");

            
            CB3 = CB3 * 2;
            Console.WriteLine($"СВ3 * 2: '{CB3.GetData()}'\n");

            
            CB1 = CB2 + CB3;
            Console.WriteLine($"Результат СВ1 = (СВ2 + СВ3): '{CB1.GetData()}'\n");

            
            str extra = new str("!!!");
            str Result = CB2 + CB3 + extra;
            Console.WriteLine($"Ланцюгове додавання (CB2 + CB3 + extra): '{Result.GetData()}'");

            Console.ReadLine();
        }
    }
}