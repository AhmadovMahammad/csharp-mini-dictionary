namespace test_dictionary;

public abstract class Program
{
    public static void Main()
    {
        MiniDictionary<int, int> dict = new MiniDictionary<int, int>();

        Random random = new Random(42);

        HashSet<int> keys = new HashSet<int>();

        while (keys.Count < 30)
        {
            int key = random.Next(-1000, 1000);

            if (keys.Add(key))
            {
                dict.Add(key, key * 10);
            }
        }

        int storedKey = keys.First();

        dict.Print();

        Console.WriteLine($"existence of key 13 : {dict.ContainsKey(13)}");

        if (!dict.TryAdd(storedKey, storedKey * 10))
        {
            Console.WriteLine($"Could not add the key : {storedKey}, because it already exists!");
        }
    }
}