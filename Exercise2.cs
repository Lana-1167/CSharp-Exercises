class Exercise2
{
    public static void Run()
    {
        Console.Write("Enter any integer: ");

        // the symbol "?" indicates that a variable can contain a null value
        string? input = Console.ReadLine();

        // int.TryParse safely convert text into a number
        // if successful, it stores the result in the variable number and returns true
        if (int.TryParse(input, out int number))
        {
            if (number > 0)
            {
                Console.WriteLine("The number is positive.");
            }
            else if (number < 0)
            {
                Console.WriteLine("The number is negative.");
            }
            else
            {
                Console.WriteLine("This is zero.");
            }
        }
        else
        {
            Console.WriteLine("Error: you must enter an integer!");
        }
    }
}
