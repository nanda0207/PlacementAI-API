using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PlacementAI.API.DTOs;
using PlacementAI.API.Services;

namespace PlacementAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _config;

        public AuthController(IAuthService authService, IConfiguration config)
        {
            _authService = authService;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            if (!result.Success) return BadRequest(new { message = result.Message });
            return Ok(result.Data);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (!result.Success) return Unauthorized(new { message = result.Message });
            return Ok(result.Data);
        }

        [HttpGet("linkedin-callback")]
        public async Task<IActionResult> LinkedInCallback(
            [FromQuery] string? code = null, 
            [FromQuery] string? error = null, 
            [FromQuery] string? error_description = null)
        {
            if (string.IsNullOrEmpty(code))
            {
                var errMsg = error_description ?? error ?? "Authorization code was missing";
                return Redirect($"http://localhost:5173/?sync=failed&error={System.Uri.EscapeDataString(errMsg)}");
            }

            using var client = new HttpClient();
            
            try
            {
                // 1. Exchange auth code for access token
                var tokenRequest = new Dictionary<string, string>
                {
                    { "grant_type", "authorization_code" },
                    { "code", code },
                    { "redirect_uri", "http://localhost:5299/api/auth/linkedin-callback" },
                    { "client_id", _config["Authentication:LinkedIn:ClientId"] ?? "YOUR_LINKEDIN_CLIENT_ID" },
                    { "client_secret", _config["Authentication:LinkedIn:ClientSecret"] ?? "YOUR_LINKEDIN_CLIENT_SECRET" }
                };
                
                var tokenResponse = await client.PostAsync("https://www.linkedin.com/oauth/v2/accessToken", new FormUrlEncodedContent(tokenRequest));
                var tokenJson = await tokenResponse.Content.ReadAsStringAsync();
                
                // Parse access token
                using var tokenDoc = System.Text.Json.JsonDocument.Parse(tokenJson);
                if (!tokenDoc.RootElement.TryGetProperty("access_token", out var accessTokenProp))
                {
                    return BadRequest(new { message = "Failed to obtain access token", details = tokenJson });
                }
                
                var accessToken = accessTokenProp.GetString();
                
                // 2. Fetch real user profile from LinkedIn UserInfo endpoint
                var userInfoRequest = new HttpRequestMessage(HttpMethod.Get, "https://api.linkedin.com/v2/userinfo");
                userInfoRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                
                var userInfoResponse = await client.SendAsync(userInfoRequest);
                var userInfoJson = await userInfoResponse.Content.ReadAsStringAsync();
                
                using var userInfoDoc = System.Text.Json.JsonDocument.Parse(userInfoJson);
                var root = userInfoDoc.RootElement;
                
                string name = "LinkedIn User";
                string email = "";
                string picture = "";
                
                if (root.TryGetProperty("name", out var nameProp)) name = nameProp.GetString() ?? name;
                if (root.TryGetProperty("email", out var emailProp)) email = emailProp.GetString() ?? email;
                if (root.TryGetProperty("picture", out var picProp)) picture = picProp.GetString() ?? picture;

                // Log in or register user in database
                var authResult = await _authService.LoginOrRegisterLinkedInAsync(email, name);

                string token = "";
                string refreshToken = "";
                string userId = "";

                if (authResult.Success && authResult.Data != null)
                {
                    token = authResult.Data.Token;
                    refreshToken = authResult.Data.RefreshToken;
                    userId = authResult.Data.UserId.ToString();
                }
                
                // Redirect to client passing the real details
                var queryParams = $"?sync=success&name={System.Uri.EscapeDataString(name)}&email={System.Uri.EscapeDataString(email)}&picture={System.Uri.EscapeDataString(picture)}&token={System.Uri.EscapeDataString(token)}&refreshToken={System.Uri.EscapeDataString(refreshToken)}&userId={System.Uri.EscapeDataString(userId)}";
                return Redirect("http://localhost:5173/" + queryParams);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = "LinkedIn authentication failed", details = ex.Message });
            }
        }
    }
}
