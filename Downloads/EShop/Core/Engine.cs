using System;
using EShop.Services;
using EShop.Data.Models;

namespace EShop.Core
{
    public class Engine
    {
        private readonly ProductService productService = new();
        private readonly Menu menu = new();

        public void Run()
        {
            bool running = true;
            while (running)
            {
                menu.Show();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": // Добавяне на продукт
                        AddProduct();
                        break;
                    case "2": // Всички продукти
                        ShowProducts();
                        break;
                    case "3": // Промяна
                        UpdateProduct();
                        break;
                    case "4": // Изтриване
                        DeleteProduct();
                        break;
                    case "5": // Изход
                        running = false;
                        Console.WriteLine("Изход от приложението");
                        break;
                    default:
                        Console.WriteLine("Невалиден избор. Опитай пак!");
                        break;
                }
            }
        }

        private void AddProduct()
        {
            Console.Write("Име на продукта: ");
            string name = Console.ReadLine();

            Console.Write("Цена: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Количество: ");
            int quantity = int.Parse(Console.ReadLine());

            productService.AddProduct(new Product
            {
                Id = new Random().Next(1, 1000), 
                Name = name,
                Price = price,
                Quantity = quantity
            });

            Console.WriteLine("Продуктът е добавен успешно!");
        }

        private void ShowProducts()
        {
            var products = productService.GetAllProducts();
            Console.WriteLine("\n--- Списък с продукти ---");
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id}. {p.Name} - {p.Price} лв - {p.Quantity} налични");
            }
        }

        private void UpdateProduct()
        {
            Console.Write("ID на продукта за промяна: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Нова цена: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Ново количество: ");
            int quantity = int.Parse(Console.ReadLine());

            bool updated = productService.UpdateProduct(id, price, quantity);
            if (updated)
                Console.WriteLine("Продуктът е обновен успешно!");
            else
                Console.WriteLine("Продуктът не е намерен.");
        }

        private void DeleteProduct()
        {
            Console.Write("ID на продукта за изтриване: ");
            int id = int.Parse(Console.ReadLine());

            bool deleted = productService.DeleteProduct(id);
            if (deleted)
            {
                Console.WriteLine("Продуктът е изтрит успешно!");

            }
            else
            {
                Console.WriteLine("Продуктът не е намерен.");

            }
        }
    }
}
