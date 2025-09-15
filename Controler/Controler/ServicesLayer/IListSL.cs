using Controler.Model;

namespace Controler.ServicesLayer
{
    public interface IListSL
    {
        public Task<DataPostResponce?> CreateRecord(DataPostRequest request);
        Task<DataPostResponce> DeleteRecord(int id);
        Task<List<UserDataResponse>> GetAllUsers();
        Task<DataPostResponce> UpdateRecord(DataUpdateRequest request);
        //Task GetAllUsers();

        //public void SomeMethod()
        //{
        //    // Implementation
        //}
    }
}
