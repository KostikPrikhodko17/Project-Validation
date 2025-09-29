using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Check_Write_Numbers
{
    class Program
    {
        static int ParsePostiveNumber(string input)
        {
            int number;
            int.TryParse(input, out number);
            if (number < 1 || number > 100000)
            {
                Console.WriteLine("Неверный ввод. Введите значение от 1 до 100000\n");
                throw new ArgumentException();
            }
            return number;
        }
        static void Main(string[] argg)
        {
            Console.Write("Введите число от 1 до 100000 : ");
            string? input = Console.ReadLine();

            ParsePostiveNumber(input);

            Console.WriteLine($"\nВы ввели: {input}. \tДанные успешно обработаны.");
        }
    }
}