using Controler.Model;
using Controler.RepositoriesLayer;

namespace Controler.ServicesLayer
{
    public class ListSL: IListSL
    {
        public readonly IListRL _listRL;

        public ListSL(IListRL listRL)
        {
            _listRL = listRL;
        }

        public async Task<DataPostResponce?> CreateRecord(DataPostRequest request)
        {
            return await _listRL.CreateRecord(request);

        }

        public async Task<DataPostResponce> DeleteRecord(int id)
        {
            return await _listRL.DeleteRecord(id);
        }

        public async Task<List<UserDataResponse>> GetAllUsers()
        {
            return await _listRL.GetAllUsers();
        }

        public async Task<DataPostResponce> UpdateRecord(DataUpdateRequest request)
        {
            return await _listRL.UpdateRecord(request);
        }


        //public async Task<FormGetResponce?> GetAllUsers()
        //{
        //    return await _listRL.GetAllUsers();
        //}

        //public async Task<List<UserDataResponse>> GetAllUsers()
        //{
        //    return await _listRL.GetAllUsers(); // assuming this repo method returns the list
        //}

        //Task IListSL.GetAllUsers()
        //{
        //    return GetAllUsers();
        //}
    }
}
