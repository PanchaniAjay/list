using Controler.Model;
using System.Data;

//using Crudopp.Common_Layer.Model;
//using emailsend.Comon_Layer;
//using emailsend.Comon_Layer.Model;
//using emailsend.Comon_Layer.model_state;
//using Microsoft.EntityFrameworkCore;
//using SendGrid.Helpers.Mail;
//using System.Data;
using System.Data.SqlClient;

namespace Controler.RepositoriesLayer
{
    public class ListRL: IListRL
    {


        public readonly IListRL _listRL;
        private readonly IConfiguration _configuration;
        private SqlConnection _sqlConnection;


        public ListRL(IConfiguration configuration)
        {
            _configuration = configuration;
            _sqlConnection = new SqlConnection(_configuration[key: "ConnectionStrings:DBSettingConnection"]);

        }

      

        public async Task<DataPostResponce?> CreateRecord(DataPostRequest request)
        {
            DataPostResponce responce = new DataPostResponce();
            responce.IsSuccess = true;
            responce.Message = "Successful";

            try
            {
                // Using the stored procedure to insert a new record
                using (SqlCommand sqlCommand = new SqlCommand("InsertRecord", _sqlConnection))

                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.CommandTimeout = 180;

                    // Add parameters for the stored procedure
                    sqlCommand.Parameters.AddWithValue("@Name", request.Name);
                    sqlCommand.Parameters.AddWithValue("@Age", request.Age);
                    sqlCommand.Parameters.AddWithValue("@Email", request.Email);
                    sqlCommand.Parameters.AddWithValue("@MobileNumber", request.MobileNumber);

                    _sqlConnection.Open();
                    int status = await sqlCommand.ExecuteNonQueryAsync();

                    //if (status <= 0)
                    //{
                    //    responce.IsSuccess = false;
                    //    responce.Message = "Something went wrong while inserting the record.";
                    //}
                }
            }

            catch (Exception ex)
            {
                responce.IsSuccess = false;
                responce.Message = ex.Message;
            }

            finally
            {
                _sqlConnection.Close();
            }

            return responce;
        }

        public async Task<List<UserDataResponse>> GetAllUsers()
        {
            List<UserDataResponse> users = new List<UserDataResponse>();

            try
            {
                using (SqlCommand command = new SqlCommand("GetAllUsers", _sqlConnection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    _sqlConnection.Open();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            users.Add(new UserDataResponse
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Name = reader["Name"].ToString(),
                                Age = Convert.ToInt32(reader["Age"]),
                                Email = reader["Email"].ToString(),
                                MobileNumber = reader["MobileNumber"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // handle logging or return empty list/error response
            }
            finally
            {
                _sqlConnection.Close();
            }

            return users;
        }

        public async Task<DataPostResponce> UpdateRecord(DataUpdateRequest request)
        {
            DataPostResponce responce = new DataPostResponce
            {
                IsSuccess = true,
                Message = "Updated Successfully"
            };

            try
            {
                using (SqlCommand cmd = new SqlCommand("UpdateRecord", _sqlConnection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", request.Id);
                    cmd.Parameters.AddWithValue("@Name", request.Name);
                    cmd.Parameters.AddWithValue("@Age", request.Age);
                    cmd.Parameters.AddWithValue("@Email", request.Email);
                    cmd.Parameters.AddWithValue("@MobileNumber", request.MobileNumber);

                    _sqlConnection.Open();
                    int result = await cmd.ExecuteNonQueryAsync();

                    //if (result <= 0)
                    //{
                    //    responce.IsSuccess = false;
                    //    responce.Message = "No record updated. Check ID.";
                    //}
                }
            }
            catch (Exception ex)
            {
                responce.IsSuccess = false;
                responce.Message = ex.Message;
            }
            finally
            {
                _sqlConnection.Close();
            }

            return responce;
        }

        public async Task<DataPostResponce> DeleteRecord(int id)
        {
            DataPostResponce responce = new DataPostResponce
            {
                IsSuccess = true,
                Message = "Deleted Successfully"
            };

            try
            {
                using (SqlCommand cmd = new SqlCommand("DeleteRecord", _sqlConnection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    _sqlConnection.Open();
                    int result = await cmd.ExecuteNonQueryAsync();

                    //if (result <= 0)
                    //{
                    //    responce.IsSuccess = false;
                    //    responce.Message = "No record found with this Id.";
                    //}
                }
            }
            catch (Exception ex)
            {
                responce.IsSuccess = false;
                responce.Message = ex.Message;
            }
            finally
            {
                _sqlConnection.Close();
            }

            return responce;
        }


    }
}
