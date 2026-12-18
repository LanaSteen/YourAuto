using System;
using System.Collections.Generic;
using System.Text;
using YourAuto.Domain.Models.Enums;

namespace YourAuto.Domain.Models.DTOs.UserDTOs
{
	public class UpdateUserDTO
	{
		
		public string UserName { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }

		public Role? Role { get; set; }
	}
}
