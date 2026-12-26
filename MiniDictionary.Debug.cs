namespace test_dictionary;

public partial class MiniDictionary<TKey, TValue> where TKey : notnull
{
    // only for debugging during development
    public void Print()
    {
        for (int i = 0; i < _buckets.Length; i++)
        {
            Console.Write($"[{i}] ");

            for (Node? node = _buckets[i]; node is not null; node = node.Next)
            {
                Console.Write($"({node.Key}: {node.Value}) -> ");
            }

            Console.WriteLine("null");
        }

        Console.WriteLine();
    }
}