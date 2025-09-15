
using Controler.Model;
using Controler.ServicesLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Controler.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/List")]

    [ApiController]
    public class List_Controller : ControllerBase
    {
        private readonly IListSL _listSL;
        private readonly IConfiguration _configuration;

        // ✅ Inject IListSL instead of IList
        public List_Controller(IListSL listSL, IConfiguration configuration)
        {
            _listSL = listSL;
            _configuration = configuration;
        }

        [HttpPost]
        [Route("CreateRecord")]
        public async Task<IActionResult> CreateRecord(DataPostRequest request)
        {
            DataPostResponce responce = new DataPostResponce();
            try
            {
                responce = await _listSL.CreateRecord(request);
            }
            catch (Exception ex)
            {
                responce.IsSuccess = false;
                responce.Message = ex.Message;
            }

            return Ok(responce);
        }


        [HttpGet]
        [Route("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var result = await _listSL.GetAllUsers();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }


        [HttpPut]
        [Route("UpdateRecord")]
        public async Task<IActionResult> UpdateRecord([FromBody] DataUpdateRequest request)
        {
            DataPostResponce responce = new DataPostResponce();

            try
            {
                responce = await _listSL.UpdateRecord(request);
            }
            catch (Exception ex)
            {
                responce.IsSuccess = false;
                responce.Message = ex.Message;
            }

            return Ok(responce);
        }

        [HttpDelete]
        [Route("DeleteRecord/{id}")]
        public async Task<IActionResult> DeleteRecord(int id)
        {
            DataPostResponce responce = new DataPostResponce();

            try
            {
                responce = await _listSL.DeleteRecord(id);
            }
            catch (Exception ex)
            {
                responce.IsSuccess = false;
                responce.Message = ex.Message;
            }

            return Ok(responce);
        }

    }
}
