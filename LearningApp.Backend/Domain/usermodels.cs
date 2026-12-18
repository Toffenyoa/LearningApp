using Microsoft.AspNetCore.Identity;

namespace LearningApp.Backend.Domain
{
    public class UserCtrls
    {
        public class User
        {
            public int? Id { get; set; }
            public String Name { get; set; } = "";
            public String EMail { get; set; } = "";
            public String PasswordHash { get; set; } = "";

            public User(String name, String email)
            {
                Name = name;
                EMail = email;
            }           
        }

        public class RegistrationRequest
        {
            public String Name { get; set; }
            public String EMail { get; set; }
            public String Password { get; set; }

            public RegistrationRequest(String name, String email, String password) 
            {
                Name = name;
                EMail = email;
                Password = password;
            }
            public RegistrationRequest() 
            {
            }
        }

        public class LoginRequest
        {
            public String Name { get; set; }
            public String Password { get; set; }

            LoginRequest(String name, String password)
            {
                Name = name;
                Password = password;
            }
        }
    }
}