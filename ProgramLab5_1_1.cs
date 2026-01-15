//Задание 1 – 5. Поле first – вещественное положительное число, цена
//товара; поле second – целое положительное число, количество единиц товара.
//Реализовать метод cost( ) – вычисление стоимости товара.
using System;

namespace elza5lab;
public class Product
{
    private double price;    
    private int quantity;   

    public Product(double price, int quantity)
    {
        if (price > 0)
            this.price = price;
        else
            this.price = 1.0;

        if (quantity > 0)
            this.quantity = quantity;
        else
            this.quantity = 1;
    }

    public double Cost()
    {
        return price * quantity;
    }

    public override string ToString()
    {
        return $"товар: цена = {price:F2}, кол-во = {quantity}, стоимость товара = {Cost():F2}";
    }
    public double Price
    {
        get { return price; }
        set
        {
            if (value > 0)
                price = value;
        }
    }
    public int Quantity
    {
        get { return quantity; }
        set
        {
            if (value > 0)
                quantity = value;
        }
    }
}

class Program
{
    static void Main(string[] args )
    {
        Product product1 = new Product(150.5, 3);
        Product product2 = new Product(89.99, 5);
        Product product3 = new Product(250.0, 2);

        Console.WriteLine(product1);
        Console.WriteLine(product2);
        Console.WriteLine(product3);

        Console.WriteLine();
        Console.WriteLine("изменения свойств:");

        product1.Price = 180.0;
        product1.Quantity = 4;
        Console.WriteLine($"измененный первый товар: {product1}");

        Console.WriteLine();
        Console.WriteLine("стоимость второго товара: " + product2.Cost().ToString("F2"));
        Console.WriteLine("стоимость третьего товара: " + product3.Cost().ToString("F2"));
    }
}