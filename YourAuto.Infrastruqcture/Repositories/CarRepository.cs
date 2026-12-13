using System;
using System.Collections.Generic;
using System.Text;
using YourAuto.Domain.Interfaces;
using YourAuto.Domain.Models.Entities;

namespace YourAuto.Infrastruqcture.Repositories
{
	public class CarRepository : ICarRepository
	{
		private readonly string _path = "C:\\Users\\l4nst\\Desktop\\YourAuto\\YourAuto.Infrastruqcture\\Data\\Car.txt";
	
	

		public List<Car> GetAllCars()
		{
			var lines = File.ReadAllLines(_path);
			List<Car> cars = new List<Car>();
			foreach (var item in lines)
			{
				var parts = item.Split('|');
				Car car = new();
				car.Id = int.Parse(parts[0]);
				car.Model = parts[1];
				car.Uploader = parts[2];
				cars.Add(car);
			}

			return cars;
		}



	}
}
