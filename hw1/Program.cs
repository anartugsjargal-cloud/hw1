
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw1
{
    internal class Program
    {
        static void PrintArray(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i]);

                if (i < array.Length - 1)
                    Console.Write(";");
            }

            Console.WriteLine();
        }

        static void ChangeArray(int[] array, int k)
        {
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = (array[i] + k) % 10;
            }
        }

        static int SumArray(int[] array)
        {
            int sum = 0;

            for (int i = 0; i < array.Length; i++)
            {
                sum = (sum + array[i]) % 10;
            }

            return sum;
        }

        static int[] SwapElements(int[] array)
        {
            int[] newArray = (int[])array.Clone();

            for (int i = 0; i < newArray.Length - 1; i += 2)
            {
                int temp = newArray[i];
                newArray[i] = newArray[i + 1];
                newArray[i + 1] = temp;
            }

            return newArray;
        }

        static void Main(string[] args)
        {
            Console.Write("Введите положительное число n: ");
            ulong n = ulong.Parse(Console.ReadLine());

            string number = n.ToString();

            int[] array = new int[number.Length];

            for (int i = 0; i < number.Length; i++)
            {
                array[i] = number[number.Length - 1 - i] - '0';
            }

            Console.WriteLine("Исходный массив:");
            PrintArray(array);

            Console.Write("Введите число k: ");
            int k = int.Parse(Console.ReadLine());

            ChangeArray(array, k);

            Console.WriteLine("Измененный массив:");
            PrintArray(array);

            Console.WriteLine("Сумма элементов по модулю 10: "
                + SumArray(array));

            int[] result = SwapElements(array);

            Console.WriteLine("Массив после перестановки:");
            PrintArray(result);
        }
    }
}
