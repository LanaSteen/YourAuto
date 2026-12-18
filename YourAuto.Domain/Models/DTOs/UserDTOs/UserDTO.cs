using System;
using System.Collections.Generic;
using System.Text;
using YourAuto.Domain.Models.Enums;

namespace YourAuto.Domain.Models.DTOs.UserDTOs
{
	public class UserDTO
	{
		public int Id { get; set; }
		public string UserName { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }

		public string VerificationCode { get; set; }
		public bool IsVerified { get; set; } = false;

		public Role? Role { get; set; }
	}
}
