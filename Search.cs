using System;

namespace Algorithm.Search;

public class Search
{
    public static T SearchInList<T>(List<T> list, T key)
    {
        return list.FirstOrDefault(x => x == key);
    }
}