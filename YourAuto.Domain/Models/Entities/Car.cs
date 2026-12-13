using System;
using System.Collections.Generic;
using System.Text;

namespace YourAuto.Domain.Models.Entities
{
	public class Car
	{
		public int Id { get; set; }
		public string Model { get; set; }

		public string Uploader { get; set; }

		public override string? ToString()
		{
			return $"{Id}|{Model}|{Uploader}";
		}
	}

}
