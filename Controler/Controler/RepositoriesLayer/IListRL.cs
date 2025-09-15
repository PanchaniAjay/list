using Controler.Model;

namespace Controler.RepositoriesLayer
{
    public interface IListRL
    {
        Task<DataPostResponce?> CreateRecord(DataPostRequest request);
        Task<DataPostResponce> DeleteRecord(int id);
        Task<List<UserDataResponse>> GetAllUsers();

        //Task<Task<DataPostResponce?>> CreateRecord(DataPostRequest request);

        public void SomeMethod()
        {
            // Implementation
        }

        Task<DataPostResponce> UpdateRecord(DataUpdateRequest request);
    }
}
