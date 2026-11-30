class Exercise4
{
    public static void Run()
    {
        // create an array of integers
        int[] numbers = { 5, 10, 15, 20, 25 };

        // create a variable to store the sum (initially, it contains 0)
        int sum = 0;

        // iterate through each element of the array and add it to the sum
        foreach (int number in numbers)
        {
            sum += number; // sum = sum + number;
        }

        // display the result
        Console.WriteLine($"Sum of all elements of an array: {sum}");
    }
}
