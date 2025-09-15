using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Controler.Model
{
    public class StaticModel
    {
    }


    public class UserCreateRequest
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
    }


    public class User
    {
        [BindNever]  // 👈 Prevent binding from client input
        public int Id { get; set; }

        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
    }



    public static class StaticUserStore
    {
        public static List<User> Users = new List<User>();
        public static int NextId = 1;
    }

}
