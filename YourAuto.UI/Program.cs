using YourAuto.Application.Services.Implementations;
using YourAuto.Domain.Models.DTOs.UserDTOs;
using YourAuto.Domain.Models.Entities;
using YourAuto.Domain.Models.Enums;
using YourAuto.Infrastruqcture.Repositories;
using static System.Net.Mime.MediaTypeNames;

namespace YourAuto.UI
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Hello, World!");

			UserRepository userRepository = new UserRepository();
			UserService userService = new UserService(userRepository);
			userService.RegisterUser(new CreateUserDTO
			{
				UserName = "ddd",
				Email = "dd@dd",
				Password = "dd",
				Role = Role.Admin,

			});

			var logedIn = userService.LoginUser("dd@dd", "dd");
			Console.WriteLine(logedIn);
		}
	}
}


//BCrypt.Net - Next