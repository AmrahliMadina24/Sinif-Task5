namespace ConsoleApp39
{
    interface IPayment 
    {
        void Pay(double amount);
        string GetPaymentInfo();
    }

    class CardPayment : IPayment 
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Card payment done: {amount} AZN");
        }

        public string GetPaymentInfo()
        {
            return "Payment by Card";
        }
    }

    class CashPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Cash payment done: {amount} AZN");
        }

        public string GetPaymentInfo()
        {
            return "Payment by Cash";
        }
    }

    class Program
    {
        static void Main()
        {
            List<IPayment> payments = new List<IPayment>()
        {
            new CardPayment(),
            new CashPayment()
        };

            foreach (var p in payments)
            {
                p.Pay(50);
                Console.WriteLine(p.GetPaymentInfo());
            }
        }
    }
}




namespace ConsoleApp39
{
    using System;
    using System.Collections.Generic;

    interface IRepository<T>
    {
        void Add(T item);
        void Remove(T item);
        List<T> GetAll();
    }

    class InMemoryRepository<T> : IRepository<T>
    {
        private List<T> _items = new List<T>();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public void Remove(T item)
        {
            _items.Remove(item);
        }

        public List<T> GetAll()
        {
            return _items;
        }
    }

    class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public override string ToString()
        {
            return $"{Name} - {Age}";
        }
    }

    class Program2
    {
        static void Main()
        {
            IRepository<Student> repo = new InMemoryRepository<Student>();

            var s1 = new Student { Name = "Nihat", Age = 20 };
            var s2 = new Student { Name = "Aynur", Age = 21 };

            repo.Add(s1);
            repo.Add(s2);
            repo.Remove(s1);

            foreach (var s in repo.GetAll())
            {
                Console.WriteLine(s);
            }
        }
    }
}





namespace ConsoleApp39
{
    using System;
    using System.Collections.Generic;

    class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public override string ToString()
        {
            return $"{Name} - {Price} AZN";
        }
    }

    delegate bool ProductFilter(Product p);

    class ProductService
    {
        public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)
        {
            List<Product> result = new List<Product>();

            foreach (var p in products)
            {
                if (filter(p))
                    result.Add(p);
            }

            return result;
        }
    }

    class Program3
    {
        static void Main()
        {
            List<Product> products = new List<Product>()
        {
            new Product { Name = "Laptop", Price = 1500 },
            new Product { Name = "Mouse", Price = 25 },
            new Product { Name = "Keyboard", Price = 55 },
            new Product { Name = "Phone", Price = 900 }
        };

            var expensiveFilter = new ProductFilter(p => p.Price > 100);
            var cheapFilter = new ProductFilter(p => p.Price < 100);
            var longNameFilter = new ProductFilter(p => p.Name.Length > 5);

            var expensive = ProductService.FilterProducts(products, expensiveFilter);
            var cheap = ProductService.FilterProducts(products, cheapFilter);
            var longNames = ProductService.FilterProducts(products, longNameFilter);

            Console.WriteLine("Expensive:");
            expensive.ForEach(Console.WriteLine);

            Console.WriteLine("Cheap:");
            cheap.ForEach(Console.WriteLine);

            Console.WriteLine("Long Names:");
            longNames.ForEach(Console.WriteLine);
        }
    }
}




