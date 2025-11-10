using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP15_3
{
    public interface IPrise
    {
        decimal GetPrice();
    }
    public interface IGaranty
    {
        int GetGaranty();
    }
    public class Phone : IPrise, IGaranty
    {
        public decimal Price { get; set; }
        public int Garanty { get; set; }
        public Phone(decimal price, int garanty)
        {
            this.Price = price;
            this.Garanty = garanty;
        }
        public decimal GetPrice()
        {
            return Price;
        }
        public int GetGaranty()
        {
            return Garanty;
        }
    }
    class Laptop : IPrise
    {
        public decimal Price { get; set; }

        public Laptop(decimal price)
        {
            this.Price = price;
        }

        public decimal GetPrice()
        {
            return Price;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = new List<IPrise>
        {
            new Phone(99, 52),
            new Laptop(1145),
            new Phone(666, 66)
        };
            decimal totalPrice = 0.0m;
            foreach (var product in products)
            {
                totalPrice += product.GetPrice();
            }
            Console.WriteLine($"Общая цена: {totalPrice:F2}");
        }
    }
}


        

       
      