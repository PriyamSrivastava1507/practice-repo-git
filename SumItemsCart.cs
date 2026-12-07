using System;
using System.Collections.Generic;
using System.Linq;

namespace Feature.Cart.Sum;

public class CartExtensions
{
    public static int SumItemsInCart(this List<int> cart)
    {
        return cart.Sum(x => x);
    }
}