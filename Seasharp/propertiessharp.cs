using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Seasharp
{
    class Product
    {
        public Product(int v1, string v2, string v3)
        {
            Id = v1;
            Name = v2;
            Price = v3;
        }

        public Product()
        {
            //only for id3=4
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }

        public void Display()
        {
            Console.WriteLine("Id: " + Id);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Price: " + Price);
            Console.WriteLine();
        }
    }
    internal class propertiessharp
    {
       public void Operation()
        {
            var productList = new List<Product>();
            productList.Add(new Product(1, "rajesh", "dhinar"));
            productList.Add(new Product(2, "rajesh", "dhinar"));
            productList.Add(new Product(3, "rajesh", "dhinar"));
            productList.Add(new Product { Id=4,Name = "tyagi",Price = "dollar"});

            productList[1].Display();
            productList[3].Display();
        }
    }
}
