using System;
using System.Collections.Generic;
using System.Text;

namespace _6laba_2_
{
    internal class Garaz :ICar 
    {
        public List<Car> cars;

        public Garaz()
        {
            cars = new List<Car>();
        }

        public void AddCar()
        {
            cars.Add(new Car("Lada Largus", "Lada Largus", "Кузя", 3500000));
            cars.Add(new Car("Shevrolet Niva", string.Empty, "Мила", 4000000));
            cars.Add(new Car("Kopeika", string.Empty, "Пчелёнок", 500000));
        }

        public int ExpensiveCar()
        {
            var sortedPrise = from c in cars orderby c.price descending select c;
            Car maxCar = sortedPrise.FirstOrDefault();
            return maxCar?.price ?? 0;
        }

        public string ManyCar()
        {
            var manyCars = from c in cars where !string.IsNullOrEmpty(c.model2) select c;
            return string.Join(", ", manyCars.Select(c => c.model));
        }
    }
}
