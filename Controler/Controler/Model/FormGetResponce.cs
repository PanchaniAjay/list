
namespace Controler.Model
{
    public class FormGetResponce
    {
        public bool IsSuccess { get; internal set; }
    }

    public class DataPostRequest
    {

        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }

       
    }
    public class DataPostResponce
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

    }


    public class UserDataResponse
    {
        public int Id { get; set; }  // assuming you have an identity column
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
    }




    public class DataUpdateRequest
    {
        public int Id { get; set; } // required for update
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
    }



    //public class DataPostResponce
    //{
    //    public bool IsSuccess { get; set; }
    //    public string Message { get; set; }
    //}


}
