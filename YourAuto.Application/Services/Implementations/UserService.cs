using System;
using System.Collections.Generic;
using System.Text;
using YourAuto.Application.Services.Interfaces;
using YourAuto.Domain.Interfaces;
using YourAuto.Domain.Models.DTOs.UserDTOs;
using YourAuto.Domain.Models.Entities;

namespace YourAuto.Application.Services.Implementations
{
	public class UserService : IUserService
	{
		private readonly IUserRepository _userRepository;

		public UserService(IUserRepository userRepository)
		{
			_userRepository = userRepository;
		}




		public void RegisterUser(CreateUserDTO user)
		{
			// Implement user creation logic here
			// For example, you might want to hash the password before storing it

			User userEntity = new User
			{
				UserName = user.UserName,
				Email = user.Email,
				Password = BCrypt.Net.BCrypt.HashPassword(user.Password),  
				Role = user.Role
			};

			_userRepository.AddUser(userEntity);
		}
	

		public bool LoginUser(string email, string password)
		{
			User user = _userRepository.GetByEmail(email);
			if (user != null && BCrypt.Net.BCrypt.Verify(password, user.Password)) // In a real application, compare hashed passwords
			{
				return true;
			}
			return false;
		}



	}
}
