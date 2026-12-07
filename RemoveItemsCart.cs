using System;
using System.Collections.Generic;
using System.Linq;

namespace Feature.Cart.Remove;

public class CartExtensions
{
    public static void RemoveFromCart<T>(this List<T> cart, T item)
    {
        cart.Remove(item);
    }
}