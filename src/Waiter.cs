using System.Collections.Generic;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa un mozo en el restaurante, encargado de atender mesas.
    /// </summary>
    public class Waiter
    {
        private List<Table> assignedTables = new List<Table>();
        public string name;

        public Waiter(string suName)
        {
            this.name = suName;
        }

        public void AssignTable(Table mesa)
        {
            this.assignedTables.Add(mesa);
        }

        public void TakeOrder(Table mesa, Dish plato)
        {
            mesa.AddToOrder(plato);
        }
    }
    
}