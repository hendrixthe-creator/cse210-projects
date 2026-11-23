using System;
using System.Collections.Generic;


public class Order
{
    private List<Product> _products;
    private Customer _Customer;

    public Order(Customer customer)
    {
        _Customer = customer;

        _products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
         _products.Add(product);
    }
    public double GetTotalPrice()
    {
        double total = 0;

        foreach (Product product in _products)
        {
            total = total + product.GetTotalCost();
        }
        if(_Customer.LivesInUSA())
        {
            total = total + 5;
        }
        else
        {
            total = total + 35;
        }
        return total;
    }
    public string GetPackingLabel()
    {
        string lable = "";

        foreach(Product product in _products)
        {
            lable = lable +$"{product.GetName()} ({product.GetProductId()})\n";
        }   
        return lable;
    }
    public string GetShippingLabel()
    {
        return $"{_Customer.GetName()}\n{_Customer.GetAddressText()}";
    }

}