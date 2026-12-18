using System;
using System.Reflection.Metadata.Ecma335;
using System.Diagnostics;


namespace osnovprogramlab3
{
    class Program
    {
       
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool running = true;
            while (running)
            {
                Console.WriteLine("-----------------");
                Console.WriteLine(" Меню программы");
                Console.WriteLine("-----------------");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход\n");

                
                int choice = ReadInt("Выберити пункт меню:", 1, 4);

                switch (choice)
                {
                    case 1:
                        Play();
                        break;
                    case 2:
                        AboutAuthor();
                        break;
                    case 3:
                        Sorting();
                        break;
                    case 4:
                        if (Exit())
                        {
                            running = false;
                        }
                        break;
                }
            }
        }
        static double ReadDouble(string prompt, double min, double max)
        {
            
            double value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!double.TryParse(input, out value))
                {
                    Console.WriteLine("Ошибка: введено не число.");
                    continue;
                }
                if (value < min)
                {
                    Console.WriteLine($"Ошибка: число не должно быть меньше {min}.");
                    continue;
                }
                return value;
            }
            
        }
        
        static void GuessAnswer(double correctAnswer)
        {
            Console.WriteLine("Введите свой ответ, округленный до двух знаков после запятой.");
            int attempts = 3;
            bool won = false;
            double inputAnswer;
            while (attempts > 0 && !won)
            {
                Console.Write($"Попытка {4 - attempts} из 3. ");
                
                inputAnswer = ReadDouble("Введите ваш ответ:", double.MinValue, double.MaxValue);
             
                if (Math.Round(inputAnswer, 2) == Math.Round(correctAnswer, 2))
                {
                    Console.WriteLine("Поздравляю, вы написали правильный ответ!!!");
                    won = true;
                }
                else
                {
                    attempts -= 1;
                    if (attempts > 0)
                    {
                        Console.WriteLine($"Неверно, осталось {attempts} попытк(и/a).");
                    }
                }
            }
            if (!won)
            {
                Console.WriteLine($"Вы проиграли, правильный ответ {correctAnswer:F2}.");
            }

        }
        static double CorrectAnswer(double a, double b)
        {
            const double mPI = Math.PI;
            double cos7pi;
            double sqrlnB4;
            double chislit;
            double sinin;
            double sinout;
            cos7pi = Math.Pow(Math.Cos(mPI), 7);
            sqrlnB4 = Math.Sqrt(Math.Log(Math.Pow(b, 4)));
            chislit = cos7pi + sqrlnB4;
            sinin = Math.Sin(mPI / 2 + a);
            sinout = Math.Pow(sinin, 2);
            return chislit / sinout;
        }
        static void Play()
        {
            const double MIN_B = 1;
            double a, b;

            Console.WriteLine("Формула: ");
            Console.WriteLine("    cos⁷(π) + √ln(b⁴)");
            Console.WriteLine("F = ─────────────────");
            Console.WriteLine("     sin (π/2 + a)²");

            a = ReadDouble("Введите первое число (a): ", double.MinValue, double.MaxValue);
            b = ReadDouble("Введите второе число (b): ", MIN_B, double.MaxValue);
            Console.WriteLine($"a = {a}, b = {b}");

            double itog = CorrectAnswer(a, b);

            GuessAnswer(itog);
        }
        static void AboutAuthor()
        {
            Console.WriteLine("ФИО: Лудина Кира Сергеевна");
            Console.WriteLine("Группа: 6102 - 09.03.01 (ИВТ)");
        }



        static int ReadInt(string prompt, int min, int max)
        {
            int value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out value) && value >= min && value <= max)
                {
                    return value;
                    
                }
                else if (!int.TryParse(input, out value))
                {
                    Console.WriteLine($"Ошибка: введено не число.");
                    continue;
                }
                else
                {
                    Console.WriteLine("Ошибка: число вне диапозона.");
                }
            }
            
        }

        static int[] ShellSort(int[] a, int n)
        {
            n = a.Length;
            int gap = n / 2;

            while (gap > 0)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = a[i];
                    int j = i;
                    while (j >= gap && a[j - gap] > temp)
                    {
                        a[j] = a[j - gap];
                        j -= gap;
                    }
                    a[j] = temp;
                }
                gap /= 2;
            }
            return a;
        }
        static int[] BubbleSort(int[] a, int n)
        {
            n = a.Length;
            for (int j = 0; j < n - 1; j++)
            {
                for (int i = 0; i < n - 1 - j; i++)
                {
                    if (a[i] > a[i + 1])
                    {
                        int temp = a[i];
                        a[i] = a[i + 1];
                        a[i + 1] = temp;
                    }
                }
            }
            return a;
        }
        static void OutputArray(int[] a)
        {
            if (a.Length > 10)
            {
                Console.WriteLine("Массив не может быть выведен на экран, так как длина массива больше 10");
            }
            else
            {
                foreach (int i in a)
                {
                    Console.Write("{0} ", i);
                }
            }
            Console.WriteLine();
        }
        static int[] RandomArray(int[] a, int n)
        {
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                a[i] = rnd.Next(-10, 10);
            }
            return a;
        }
        static int LengthMas(string prompt, int min, int max)
        {

            int value;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!int.TryParse(input, out value))
                {
                    Console.WriteLine("Ошибка: введено не число.");
                    continue;
                }
                if (value < min)
                {
                    Console.WriteLine("Ошибка: число должно быть больше 0");
                    continue;
                }
                return value;
            }
        }
     

        static int[] Clone(int[] a)
        {
            return (int[])a.Clone();
        }
        static void Sorting()
        {
          

            int n = LengthMas("Введите размер массива:", 1, 10);
           
            int[] a = new int[n];
            a = RandomArray(a, n);
            Console.Write("Исходный массив: ");
            OutputArray(a);

            int[] sh = Clone(a);
            Stopwatch time = Stopwatch.StartNew();
            sh = ShellSort(sh, n);
            time.Stop();

            Console.Write("Массив после сортировки Шелла:");
            OutputArray(sh);
            double itog1 = time.Elapsed.TotalMilliseconds;
            Console.WriteLine($"Время выполнения: {itog1:F3} мс");

            int[] b = Clone(a);
            Stopwatch time2 = Stopwatch.StartNew();
            b = BubbleSort(b, n);
            time2.Stop();

            Console.Write("Массив после сортировки пузырьком:");
            OutputArray(b);
            double itog2 = time2.Elapsed.TotalMilliseconds;
            Console.WriteLine($"Время выполнения: {itog2:F3} мс");

            if (itog1 > itog2)
            {
                double srav1 = itog1 - itog2;
                Console.WriteLine($"Сортировка Шелла дольше выполняется на {srav1:F3} мс");
            }
            if (itog1 < itog2)
            {
                double srav2 = itog2 - itog1;
                Console.WriteLine($"Сортировка пузырьком дольше выполняется на {srav2:F3} мс");
            }

        }
       


        static bool Exit()
        {
            Console.WriteLine("Вы действительно хотите выйти? Нажмите 'д' - если да, нажмите 'н' - если нет.");
            string confirm = Console.ReadLine();

            while (confirm != "д" && confirm != "н")
            {
                Console.WriteLine("Ошибка, введите д или н!!!");
                Console.Write("Вы действительно хотите выйти?\n");
                confirm = Console.ReadLine();

            }
            if (confirm == "д")
            {
                Console.WriteLine("Нажмите на любую клавишу, чтобы выйти.");
                Console.ReadKey();
                return true;
            }
            return false;
        }
    }



}
