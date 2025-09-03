using System.Reflection;
using System;
namespace Ucu.Poo.Restaurant
{

    /// <summary>
    /// Representa un platillo individual en el menú del restaurante.
    /// </summary>
    public class Dish
    {
        public string name; //no me permite private ni con get. PQ?
        private double price;
        private bool isVegetarian;

        public Dish(string aName, double aPrice, bool veg)
        {
            this.name = aName;
            this.price = aPrice;
            this.isVegetarian = veg;
        }
    }
}