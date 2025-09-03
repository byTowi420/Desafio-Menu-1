using System;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Programa principal.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Punto del entrada al programa.
        /// </summary>
        public static void Main()
        {
            Dish burger = new Dish("Burger", 5.99, false);
            Dish salad = new Dish("Salad", 4.99, true);
            
            Console.WriteLine("Platos creados:");
            Console.WriteLine($"- {burger.name}");
            Console.WriteLine($"- {salad.name}");
            Console.WriteLine();
            
            
            Menu menu = new Menu();
            menu.AddDish(burger);
            menu.AddDish(salad);
            
            Console.WriteLine("Busco platos en el menú:");
            Console.WriteLine($"Burger -> {(menu.GetDishByName("Burger") != null ? "ENCONTRADO" : "NO")}");
            Console.WriteLine($"Pizza  -> {(menu.GetDishByName("Pizza")  != null ? "ENCONTRADO" : "NO")}");
            Console.WriteLine();
            
            
            Table oneTable = new Table(1);
            Waiter waiter = new Waiter("John");
            waiter.AssignTable(oneTable);
            oneTable.Occupy();
            waiter.TakeOrder(oneTable, burger);
            
            Console.WriteLine(
                 $"La mesa {oneTable.number} está ocupada: {oneTable.isOccupied} " +
                 $"y la atiende: {waiter.name}");
            oneTable.Free();
            Console.WriteLine(
                 $"La mesa {oneTable.number} está ocupada: {oneTable.isOccupied}");
        }
    }
}