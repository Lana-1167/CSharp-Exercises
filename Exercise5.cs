class Exercise5
{
    public static void Run()
    {
        // call the method for the number 4 and store the result in a variable
        int result1 = Square(4);
        Console.WriteLine($"The square of the number 4 is equal to: {result1}");

        // call the method for the number 7
        int result2 = Square(7);
        Console.WriteLine($"The square of the number 7 is equal to: {result2}");

        // the method can be called directly inside Console.WriteLine, without an extra variable
        Console.WriteLine($"The square of the number 10 is equal to: {Square(10)}");
        Console.WriteLine($"The square of the number -3 is equal to: {Square(-3)}");
    }

    // method for squaring a number
    static int Square(int number)
    {
        return number * number;
    }
}
