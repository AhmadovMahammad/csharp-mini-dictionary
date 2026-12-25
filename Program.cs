namespace test_dictionary;

public abstract class Program
{
    public static void Main()
    {
        var dict = new MiniDictionary();

        int[] keys = [3, 13, 23, 33, 4, 5, 6];

        foreach (int key in keys)
        {
            dict.Add(key, key * 10);
        }

        dict.Print();

        dict.Remove(13);

        dict.Print();
    }
}