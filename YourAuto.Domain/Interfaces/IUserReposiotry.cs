using System;
using System.Collections.Generic;
using System.Text;
using YourAuto.Domain.Models.Entities;

namespace YourAuto.Domain.Interfaces
{
	public interface IUserRepository
	{
		List<User> GetAllUser();
		User GetById(int id);
		User GetByEmail(string email);
		void AddUser(User user);
		void UpdateUser(User user);
		void DeleteUser(int id);

	}
}
