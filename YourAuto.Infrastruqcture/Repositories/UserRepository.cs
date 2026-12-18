using System;
using System.Collections.Generic;
using System.Text;
using YourAuto.Domain.Interfaces;
using YourAuto.Domain.Models.Entities;
using YourAuto.Domain.Models.Enums;

namespace YourAuto.Infrastruqcture.Repositories
{
	public class UserRepository : IUserRepository
	{

		private readonly string _path = "C:\\Users\\l4nst\\Desktop\\YourAuto\\YourAuto.Infrastruqcture\\Data\\User.txt";


		public List<User> GetAllUser()
		{
			var users = new List<User>();

			var lines = File.ReadAllLines(_path);

			foreach (var item in lines)
			{
				User user = new();
				var parts = item.Split('|');
				user.Id = int.Parse(parts[0]);
				user.UserName = parts[1];
				user.Email = parts[2];
				user.Password = parts[3];
				user.VerificationCode = parts[4];
				user.IsVerified = bool.Parse(parts[5]);
				user.Role = Enum.Parse<Role>(parts[6]);

				users.Add(user);
			}

			return users;
		}


		public User GetById(int id)
		{
			var users = GetAllUser();
			User user = users.FirstOrDefault(u => u.Id == id);
			return user;
		}

		public User GetByEmail(string email)
		{
			var users = GetAllUser();
			User user = users.FirstOrDefault(u => u.Email == email);
			return user;
		}


		public void AddUser(User user)
		{
			var users = GetAllUser();
			int maxId = 1;
			
			if(users.Any())
			{
				maxId = users.Max(u => u.Id) + 1;
			}
			user.Id = maxId;
			user.VerificationCode = Random.Shared.Next(1000, 9999).ToString();
			user.IsVerified = false;
			if(user.Role is null) 
			{
				user.Role = Role.User;
			}

			File.AppendAllLines(_path, [user.ToString()]);
		}




		public void UpdateUser(User user)
		{
			var users = GetAllUser();
			var existingUser = users.FirstOrDefault(u => u.Id == user.Id);
			if (existingUser != null)
			{
				existingUser.UserName = user.UserName;
				existingUser.Email = user.Email;
				existingUser.Password = user.Password;
				existingUser.VerificationCode = user.VerificationCode;
				existingUser.IsVerified = user.IsVerified;
				existingUser.Role = user.Role;
				var lines = users.Select(u => u.ToString()).ToArray();
				File.WriteAllLines(_path, lines);
			}
		}


		public void DeleteUser(int id)
		{
			var users = GetAllUser();
			var userToDelete = users.FirstOrDefault(u => u.Id == id);
			if (userToDelete != null)
			{
				users.Remove(userToDelete);
				var lines = users.Select(u => u.ToString()).ToArray();
				File.WriteAllLines(_path, lines);
			}
		}

	}
}
