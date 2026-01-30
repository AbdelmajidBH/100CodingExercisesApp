namespace _100CodingExercises;

internal class Program
{
    static void Main(string[] args)
    {
        bool result1 = Exercise.AreParenthesesBalanced("(a + b)");  // Returns: true  
        bool result2 = Exercise.AreParenthesesBalanced("(a + b))"); // Returns: false  
        bool result3 = Exercise.AreParenthesesBalanced(")a + b(");  // Returns: false  
        var result = Exercise.ContainsNegative([5, 3, 0, -1, 7]); // => true
        Console.WriteLine(result);
        result = Exercise.ContainsNegative([1, 2, 3, 4]);
        Console.WriteLine(result); // => false

        var (firstName, lastName) = Exercise.SplitFullName("John Doe");
        Console.WriteLine("firstname: " + firstName + ",lastname : " + lastName);
        (firstName, lastName) = Exercise.SplitFullName("Jane Mary Smith");
        Console.WriteLine("firstname: " + firstName + ",lastname : " + lastName);


        var charactersCount = Exercise.CountCharacterFrequencies("HelloO!");

        foreach (var character in charactersCount)
        {
            Console.WriteLine(character);
        }
    }
}
