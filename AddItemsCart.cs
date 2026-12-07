using System;
using System.Collections.Generic;
using System.Linq;

namespace Feature.Cart.Add;

public class CartExtensions
{
    public static void AddToCart<T>(this List<T> cart, T item)
    {
        cart.Add(item);
    }
}