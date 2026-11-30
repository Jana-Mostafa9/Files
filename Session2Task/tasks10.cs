using System;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {

            Task1();
            Task21();
            Task22();
            Task3();
            Task4();
            Task5();
            Task6();
            Task7();
            Task8();
            Task9();
            Task10();



        }

        static void Task1()
        {

            Console.Write("Enter score: ");
            int Score = int.Parse(Console.ReadLine());

            if (Score < 0 || Score > 100)
            {
                Console.WriteLine("Invalid Score");
            }
            else if (Score >= 90)
            {
                Console.WriteLine(" Grade :A");
            }
            else if (Score >= 80 && Score < 90)
            {
                Console.WriteLine(" Grade :B");
            }
            else if (Score >= 70 && Score < 80)
            {
                Console.WriteLine(" Grade :C");
            }
            else if (Score < 70)
            {
                Console.WriteLine(" Try Again ");
            }
        }



          





        static void Task21()
        {

            Console.Write("Enter day number : ");
            int day = int.Parse(Console.ReadLine());
            switch (day)
            {
                case 1:
                    Console.WriteLine("Sunday");
                    break;
                case 2:
                    Console.WriteLine("Monday");
                    break;
                case 3:
                    Console.WriteLine("Tuesday");
                    break;
                case 4:
                    Console.WriteLine("Wednesday");
                    break;
                case 5:
                    Console.WriteLine("Thursday");
                    break;
                case 6:
                    Console.WriteLine("Friday (Weekend)");
                    break;
                case 7:
                    Console.WriteLine("Saturday (Weekend)");
                    break;
            }
        }












        static void Task22()
        {
           
                Console.Write("Enter day number: ");
                int day = int.Parse(Console.ReadLine());

                var type  = day switch
                {
                   
                    1 => "Sunday",
                    2 => "Monday",
                    3 => "Tuesday",
                    4 => "Wednesday",
                    5 => "Thursday",
                    6 => "Friday (Weekend)",
                    7 => "Saturday (Weekend)",

                };

                Console.WriteLine(type);
            }
        
        








        static void Task3()
        {

            Console.Write("Enter a number: ");
            int a = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 10; i++)
            {
                int result = a * i;
                Console.WriteLine(a + "*" + i + "=" + result);
            }
        }









        static void Task4()
        {

            int sum = 0;
            int count = 0;

            while (true)
            {
                Console.Write("Enter a number (0 to stop): ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int number))
                {
                    Console.WriteLine("Not a number, try again.");
                    continue;
                }

                if (number == 0)
                {
                    break;
                }

                sum += number;
                count++;
            }

            Console.WriteLine("Sum=" + sum + " Count=" + count);
        }








        static void Task5()
        {

            string[] students = { "Ali", "Sara", "Omar", "Laila", "Mona" };
            foreach (string student in students)
            {
                if (student == "Sara") continue;

                if (student == "Laila") break;

                Console.WriteLine(student);
            }
        }









        static void Task6()

        {
            bool x = IsEven(5);
            Console.WriteLine(x);
            int y = Max(3, 4);
            Console.WriteLine(y);
            PrintLine("jana");
        }
        static bool IsEven(int n)
        {
            return n % 2 == 0;
        }
        static int Max(int a, int b)
        {
            if (a > b)
                return a;
            else
                return b;
        }
        static void PrintLine(string text)
        {
            Console.WriteLine(text);
            for (int i = 0; i < text.Length; i++)
            {
                Console.Write("-");

            }
            Console.WriteLine();
        }











        static void Task7()
        {
            Console.Write("Enter first number: ");
            double fn = double.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            double sn = double.Parse(Console.ReadLine());
            Console.Write("Enter operator ");
            char o = char.Parse(Console.ReadLine());
            double Result = Calculate(fn, sn, o);
            Console.WriteLine("Result:" + Result);

        }
        static double Add(double fn, double sn)
        {
            return fn + sn;
        }
        static double Sub(double fn, double sn)
        {
            return fn - sn;
        }
        static double Mul(double fn, double sn)
        {
            return fn * sn;
        }
        static double Div(double fn, double sn)
        {
            if ((fn / sn) == 0)
            {
                Console.WriteLine("NOT VALLID ");
            }
            return fn / sn;
        }
        static double Calculate(double fn, double sn, char o)
        {
            switch (o)
            {
                case '+':
                    return Add(fn, sn);
                case '-':
                    return Sub(fn, sn);
                case '*':
                    return Mul(fn, sn);
                case '/':
                    return Div(fn, sn);
                default:
                    Console.WriteLine("Invalid operator!");
                    return 0;

            }
        }















        static void Task8()
        {
            PrintInvoice("jana ", 500);
            PrintInvoice("jana ", 500, 0.12);
            PrintInvoice("jana", 500, showTax: false);

            PrintInvoice(amount: 500, showTax: true, taxRate: 0.14, customer: "jana ");

        }

        static void PrintInvoice(string customer, double amount, double taxRate = 0.14, bool showTax = true)
        {
            Console.WriteLine("customer:" + customer + ", amount:" + amount + ", taxRate:" + taxRate + ", showTax:" + showTax);
        }








        static void Task9()
        {
            Console.WriteLine("Circle Area: " + Area(5));
            Console.WriteLine("Rectangle Area: " + Area(4, 6));
            Console.WriteLine("Triangle Area: " + Area(3, 4, 5));
        }

        static double Area(double radius)
        {
            return Math.PI * radius * radius;
        }
        static double Area(double width, double height)
        {
            return width * height;
        }

        static double Area(double a, double b, double c)
        {
            double s = (a + b + c) / 2;
            return Math.Sqrt(s * (s - a) * (s - b) * (s - c));
        }












        static void Task10()
        { 
                static int Sum(int max)
                {
                    int total = 0;

                    // Bug 1: If max is less than 1, return 0 directly instead of running an invalid range
                    if (max < 1)
                    {
                        return 0;
                    }

                    // Bug 2: Used '<' instead of '<=', which skipped adding 'max' itself
                    for (int i = 1; i <= max; i++)
                    {
                        total += i;
                    }

                    // Bug 3: Missing return statement to send back the calculated sum
                    return total;
                }


            }


        }
    }

            
    

   











        
