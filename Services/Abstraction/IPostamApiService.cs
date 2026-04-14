using Admin_Dash.Models;
using Application.Features.Authanttication.Common;

namespace Admin_Dash.Services.Abstraction
{
    public interface IPostamApiService
    {
        Task<ApiResult<List<UserDto>>> GetAllClientsAsync();
    }
}
