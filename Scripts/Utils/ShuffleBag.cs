using System;
using System.Collections.Generic;

namespace CigMage.Utils;

public class ShuffleBag<T>
{
    private readonly List<T> allItems;
    private List<T> bag;
    private readonly Random random = new Random();

    public ShuffleBag(IEnumerable<T> items)
    {
        allItems = new List<T>(items);
        bag = new List<T>(allItems);
    }

    public T GetNext()
    {
        if (bag.Count == 0) Refill();

        int index = random.Next(bag.Count);
        T item = bag[index];
        
        bag.RemoveAt(index);

        return item;
    }

    public void Refill()
    {
        bag.Clear();
        bag.AddRange(allItems);
    }
}
