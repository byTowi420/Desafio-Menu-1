using System.Collections.Generic;

namespace Ucu.Poo.Restaurant
{
    /// <summary>
    /// Representa el conjunto de platillos <see cref="Dish"/> disponibles en el
    /// restaurante.
    /// </summary>
    public class Menu
    {
        private List<Dish> dishes = new List<Dish>();

        public void AddDish(Dish plato)
        {
            this.dishes.Add(plato);
        }

        public void RemoveDish(Dish plato)
        {
            this.dishes.Remove(plato);
        }

        public Dish GetDishByName(string aName)
        {
            foreach (Dish plato in dishes)
            {
                if (plato.name == aName)
                {
                    return plato;
                }
            }

            return null;
        }
    }
}