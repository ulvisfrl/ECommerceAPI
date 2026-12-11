using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.DTOs.Users
{
    public class UpdateProfileDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
    }
}
