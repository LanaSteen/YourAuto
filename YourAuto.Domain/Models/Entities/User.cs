using System;
using System.Collections.Generic;
using System.Text;
using YourAuto.Domain.Models.Enums;

namespace YourAuto.Domain.Models.Entities
{
	public class User
	{
		public int Id { get; set; }
		public string UserName { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }

		public string VerificationCode { get; set; }
		public bool IsVerified { get; set; } = false;

		public Role? Role { get; set; }

		public override string? ToString()
		{
			return $"{Id}|{UserName}|{Email}|{Password}|{VerificationCode}|{IsVerified}|{Role}";
		}
	}
}
