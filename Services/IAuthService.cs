using System.Threading.Tasks;
using PlacementAI.API.DTOs;

namespace PlacementAI.API.Services
{
    public interface IAuthService
    {
        Task<(bool Success, string Message, AuthResponseDto? Data)> RegisterAsync(RegisterDto dto);
        Task<(bool Success, string Message, AuthResponseDto? Data)> LoginAsync(LoginDto dto);
        Task<(bool Success, string Message, AuthResponseDto? Data)> LoginOrRegisterLinkedInAsync(string email, string fullName);
    }
}
