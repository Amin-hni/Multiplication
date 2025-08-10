using Multiplication;
zarb zarb = new zarb();
int choice = 0;

Console.WriteLine("Please choose from the options:");

Console.WriteLine("[1]---->Multiply 2 integers");
Console.WriteLine("[2]---->Multiply 2 decimal numbers");
Console.WriteLine("[3]---->Multiply 3 integers");
Console.WriteLine("[4]---->Multiply 4 decimal numbers");

try
{
    Console.WriteLine("Pelease enter number");
    choice = int.Parse(Console.ReadLine());
    switch (choice)
    {
        case 1:
            Console.Write("enter number1:");
            int number1_1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("enter number2:");
            int number1_2 = Convert.ToInt32(Console.ReadLine());
            int result1 = zarb.Multi(number1_1, number1_2);
            Console.WriteLine("result=" + result1); break;

        case 2:
            Console.Write("enter number1:");
            double number2_1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("enter number2:");
            double number2_2 = Convert.ToDouble(Console.ReadLine());
            double result2 = zarb.Multi(number2_1, number2_2);
            Console.WriteLine("result=" + result2); break;

        case 3:
            Console.Write("enter number1:");
            int number3_1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("enter number2:");
            int number3_2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("enter number3:");
            int number3_3 = Convert.ToInt32(Console.ReadLine());
            int result3 = zarb.Multi(number3_1, number3_2, number3_3);
            Console.WriteLine("result=" + result3); break;

        case 4:
            Console.Write("enter number1:");
            double number4_1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("enter number2:");
            double number4_2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("enter number3:");
            double number4_3 = Convert.ToDouble(Console.ReadLine());
            Console.Write("enter number4:");
            double number4_4 = Convert.ToDouble(Console.ReadLine());
            double result4 = zarb.Multi(number4_1, number4_2, number4_3, number4_4);
            Console.WriteLine("result=" + result4); break;

    }
}
catch
{
    Console.WriteLine("Error:Just enter the number");
}

