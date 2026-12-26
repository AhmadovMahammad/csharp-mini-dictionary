namespace test_dictionary;

public partial class MiniDictionary
{
    private Node?[] _buckets = new Node [10];

    private int _count;


    public int Count => _count;

    public void Add(int key, int value)
    {
        int index = GetIndex(key);

        Node? head = _buckets[index];

        Node newNode = new Node { Key = key, Value = value };

        Node? current = head;

        // go through the chain and check if this key already exists
        while (current is not null)
        {
            if (current.Key == key)
            {
                throw new ArgumentException("An item with the same key has already been added.");
            }

            current = current.Next;
        }

        newNode.Next = head;

        _buckets[index] = newNode;

        _count++;

        Resize();
    }

    public bool Remove(int key)
    {
        int index = GetIndex(key);

        if (_buckets[index] is { } current)
        {
            // case 1: it is the first node, so the bucket starts from the second one now
            if (current.Key == key)
            {
                _buckets[index] = current.Next;
                _count--;
                return true;
            }

            // case 2: middle or last node, we look at the next one and skip it
            while (current is not null)
            {
                if (current.Next != null && current.Next.Key == key)
                {
                    current.Next = current.Next.Next;
                    _count--;
                    return true;
                }

                current = current.Next;
            }
        }

        return false;
    }

    public void Clear()
    {
        _buckets = new Node?[10];
        _count = 0;
    }


    private void Resize()
    {
        if ((double)_count / _buckets.Length <= .7)
        {
            return;
        }

        Node?[] newBuckets = new Node[_buckets.Length * 2];

        foreach (var oldHead in _buckets)
        {
            Node? currentNode = oldHead;

            while (currentNode != null)
            {
                int newIndex = GetIndex(currentNode.Key, newBuckets.Length);

                Node? newHead = newBuckets[newIndex];

                Node? leftoverNode = currentNode.Next;

                currentNode.Next = newHead;

                newBuckets[newIndex] = currentNode;

                currentNode = leftoverNode;
            }
        }

        _buckets = newBuckets;
    }

    private int GetIndex(int key, int? newSize = null)
    {
        int capacity = newSize ?? _buckets.Length;
        return (key.GetHashCode() & 0x7FFFFFFF) % capacity;
    }


    private class Node
    {
        public int Key { get; set; }
        public int Value { get; set; }
        public Node? Next { get; set; }
    }
}