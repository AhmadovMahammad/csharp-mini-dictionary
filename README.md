# Mini Dictionary in C#

A simple hash table I wrote to understand how dictionaries work under the hood.
It uses separate chaining for collisions.

## Why load factor 0.7?

With too few buckets we get many collisions and lookups become slow.
With too many buckets we waste memory. A common rule of thumb is to keep
about 7 elements per 10 buckets. When it goes above that, the table grows
and every element is placed again, because its index depends on the capacity.

Inspired by chapter 8 of "A Common-Sense Guide to Data Structures and Algorithms" by Jay Wengrow.
"Blazing Fast Lookup with Hash Tables"

## The Great Balancing Act

You learned that a hash table’s efficiency goes up as its number of collisions
goes down. In theory, then, the best way to avoid collisions would be to have
a hash table with a large number of cells. Imagine we want to store just five
items in our hash table. A hash table with 1,000 cells would seem to be
wonderful for our case, since odds are there would be no collisions.
However, while avoiding collisions is important, we have to balance that with
avoiding memory hogging as well.
Although a hash table with 1,000 cells for our five pieces of data is great for
avoiding collisions, we’d be using up 1,000 cells just to store just five pieces
of data, and that’s a poor use of memory.
This is the balancing act that a hash table must perform. A good hash table
strikes a balance of avoiding collisions while not consuming lots of memory.
To accomplish this, computer scientists have developed the following rule of
thumb: for every 7 data elements stored in a hash table, it should have 10 cells.
So, if you’re planning on storing 14 elements, you’d want to have 20 available
cells, and so on.
This ratio of data to cells is called the load factor. Using this terminology, we’d
say that the ideal load factor is 0.7 (7 elements / 10 cells).

## TODO

- [X] Fix `Resize` so no elements are lost while moving chains
- [X] Make the dictionary generic (`TKey`, `TValue`)
- [X] Add `TryAdd`
- [X] Add `TryGetValue`
- [X] Add an indexer (`dictionary[key]`)