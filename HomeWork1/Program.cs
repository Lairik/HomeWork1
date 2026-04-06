Console.WriteLine("=== Search with typos (Damerau-Levenshtein distance) ===");
Console.WriteLine("To exit, enter 'exit' as the FIRST string.");
Console.WriteLine();

while (true)
{
    Console.Write("Enter first string: ");
    string first = Console.ReadLine();

    if (first == "exit")
    {
        Console.WriteLine("Program terminated.");
        break;
    }

    Console.Write("Enter second string: ");
    string second = Console.ReadLine();

    int distance = DamerauLevenshteinDistance.Compute(first, second);
    Console.WriteLine("Distance: " + distance);
    Console.WriteLine();
}

public static class DamerauLevenshteinDistance
{
    public static int Compute(string str1, string str2)
    {
        if (string.IsNullOrEmpty(str1))
            return string.IsNullOrEmpty(str2) ? 0 : str2.Length;
        if (string.IsNullOrEmpty(str2))
            return str1.Length;

        string s1 = str1.ToUpper();
        string s2 = str2.ToUpper();

        int len1 = s1.Length;
        int len2 = s2.Length;

        int[,] d = new int[len1 + 1, len2 + 1];

        for (int i = 0; i <= len1; i++)
            d[i, 0] = i;
        for (int j = 0; j <= len2; j++)
            d[0, j] = j;

        for (int i = 1; i <= len1; i++)
        {
            for (int j = 1; j <= len2; j++)
            {
                int cost = (s1[i - 1] == s2[j - 1]) ? 0 : 1;

                int deletion = d[i - 1, j] + 1;
                int insertion = d[i, j - 1] + 1;
                int substitution = d[i - 1, j - 1] + cost;

                d[i, j] = Math.Min(Math.Min(deletion, insertion), substitution);

                if (i > 1 && j > 1 &&
                    s1[i - 1] == s2[j - 2] &&
                    s1[i - 2] == s2[j - 1])
                {
                    d[i, j] = Math.Min(d[i, j], d[i - 2, j - 2] + cost);
                }
            }
        }

        return d[len1, len2];
    }
}