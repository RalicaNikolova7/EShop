using System;

namespace EShop.Core
{
    public class Menu
    {
        public void Show()
        {
            Console.WriteLine("\n=== E-SHOP MENU ===");
            Console.WriteLine("1. Добави продукт");
            Console.WriteLine("2. Виж всички продукти");
            Console.WriteLine("3. Промени продукт");
            Console.WriteLine("4. Изтрий продукт");
            Console.WriteLine("5. Изход");
            Console.Write("Избор: ");
        }
    }
}
