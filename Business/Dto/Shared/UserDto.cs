using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Dto.Shared
{
    public class UserDto
    {
        public int Id { get; set; }        
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
    }

    public class UserRegisterDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
    }
}
