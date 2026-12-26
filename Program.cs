namespace test_dictionary;

public abstract class Program
{
    public static void Main()
    {
        Dictionary<int, int> a = new Dictionary<int, int>();
        a.ContainsKey(1);
        
        MiniDictionary dict = new MiniDictionary();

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

        dict.Print();

        int lost = 0;

        foreach (int key in keys)
        {
            if (!dict.Remove(key))
            {
                lost++;
            }
        }

        Console.WriteLine($"Lost: {lost}");
    }
}