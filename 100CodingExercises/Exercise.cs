namespace _100CodingExercises;

internal class Exercise
{
    public static bool ContainsNegative(IEnumerable<int> numbers)
    {
        // without Linq & using foreach
        //foreach (int n in numbers)
        //{
        //    if (n < 0) return true;
        //}
        //return false;

        //with Linq
        return numbers.Any(n => n < 0);
    }

    public static (string firstName, string lastName) SplitFullName(string fullName)
    {
        fullName = fullName?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            return (string.Empty, string.Empty);
        }

        var parts = fullName.Split(' ');

        return parts.Length switch
        {
            1 => (parts[0], string.Empty),
            _ => (parts[0], string.Join(' ', parts.Skip(1)))
        };
    }

    public static Dictionary<char, int> CountCharacterFrequencies(
            string input)
    {
        // more performant 
        var result = new Dictionary<char, int>();

        foreach (char character in input)
        {
            if (result.TryGetValue(character, out int count))
            {
                result[character] = count + 1;
            }
            else
            {
                result[character] = 1;
            }
        }

        return result;

        //return input.ToCharArray()
        //            .GroupBy(x => x)
        //            .ToDictionary(x => x.Key, x => x.Count());

    }

    public static List<string> GetQualifiedPlayers(
            Dictionary<string, int> playerScores)
    {

        int maximumScore = 100;
        int minumumScore = 50;
        var qualifedPlayers = new List<string>();

        foreach (var player in playerScores)
        {

            if (player.Value < minumumScore) continue;

            if (player.Value >= maximumScore) break;

            qualifedPlayers.Add(player.Key);
        }

        return qualifedPlayers;

        //return playerScores
        //     .TakeWhile(x => x.Value < 100)
        //     .Where(x => x.Value >= 50)
        //     .Select(x => x.Key)
        //     .ToList();
    }

    public static bool AreParenthesesBalanced(string expression)
    {
        //your code goes here
        if (string.IsNullOrEmpty(expression)) return true;
        var stack = new Stack<char>();
        foreach (char character in expression)
        {
            if (character == '(') stack.Push(character);
            else if (character == ')')
            {
                if (stack.Count == 0)
                    return false;

                stack.Pop();
            }
        }

        return stack.Count == 0;
    }
}
