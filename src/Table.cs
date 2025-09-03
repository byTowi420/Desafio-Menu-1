using System.Collections.Generic;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa una mesa en el restaurante.
    /// </summary>
    public class Table
    {
        private List<Dish> order = new List<Dish>();
        public int number;
        public bool isOccupied;

        public bool HasOrders()
        {
            return this.order.Count > 0;
        }

        public Table(int aNumber)
        {
            this.number = aNumber;
        }

        public void Occupy()
        {
            this.isOccupied = true;
        }

        public void Free()
        {
            this.isOccupied = false;
            this.order.Clear();
        }

        public void AddToOrder(Dish plato)
        {
            this.order.Add(plato);
        }
    }
}