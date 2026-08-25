using DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Converza.Common;
using System.Collections.Generic;
using System.Threading.Tasks;
using ViewModels.Common;

namespace Converza.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [EnableCors]
    [Authorize]
    public class CannedResponseController : ControllerBase
    {
        private readonly ICannedResponseRepository _repository;

        public CannedResponseController(ICannedResponseRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ApiResponse<List<CannedResponseVM>>> GetAll()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<CannedResponseVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            long userId = long.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var data = await _repository.GetAll(userId);
            return new ApiResponse<List<CannedResponseVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = data };
        }

        [HttpGet]
        public async Task<ApiResponse<List<CannedResponseVM>>> Search(string query)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<CannedResponseVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            long userId = long.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var data = await _repository.Search(query ?? "", userId);
            return new ApiResponse<List<CannedResponseVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = data };
        }

        [HttpPost]
        public async Task<ApiResponse<CannedResponseVM>> Save(CannedResponseVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<CannedResponseVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            model.CreatedBy = long.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var result = await _repository.Save(model);
            return new ApiResponse<CannedResponseVM>()
            {
                IsSuccess = result > 0,
                Message = result > 0 ? ApiMessages.Success : ApiMessages.Failure
            };
        }

        [HttpDelete]
        public async Task<ApiResponse<CannedResponseVM>> Delete(long id)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<CannedResponseVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            var result = await _repository.Delete(id);
            return new ApiResponse<CannedResponseVM>()
            {
                IsSuccess = result > 0,
                Message = result > 0 ? ApiMessages.Success : ApiMessages.Failure
            };
        }

        [HttpGet]
        public async Task<ApiResponse<List<CannedResponseCategoryVM>>> GetCategories()
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<List<CannedResponseCategoryVM>>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            var data = await _repository.GetCategories();
            return new ApiResponse<List<CannedResponseCategoryVM>>() { IsSuccess = true, Message = ApiMessages.Success, Result = data };
        }

        [HttpPost]
        public async Task<ApiResponse<CannedResponseCategoryVM>> SaveCategory(CannedResponseCategoryVM model)
        {
            if (!TokenValidator.IsValidToken(Request))
                return new ApiResponse<CannedResponseCategoryVM>() { IsSuccess = false, Message = ApiMessages.TokenExpired };

            var result = await _repository.SaveCategory(model);
            return new ApiResponse<CannedResponseCategoryVM>()
            {
                IsSuccess = result > 0,
                Message = result > 0 ? ApiMessages.Success : ApiMessages.Failure
            };
        }
    }
}
