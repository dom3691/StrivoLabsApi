using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StrivoLabsApi.Data;
using StrivoLabsApi.Models.DTOs;
using StrivoLabsApi.Models.Entities;
using StrivoLabsApi.Services;

namespace StrivoLabsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly ISubscriptionService _subscriptionService;
        private readonly AppDbContext _context;

        public SubscriptionController(ITokenService tokenService, ISubscriptionService subscriptionService, AppDbContext context)
        {
            _tokenService = tokenService;
            _subscriptionService = subscriptionService;
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            var result = await _tokenService.LoginAsync(request);

            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

        [HttpPost("subscribe")]
        public async Task<ActionResult<SubscriptionResponse>> Subscribe([FromBody] SubscriptionRequest request)
        {
            var result = await _subscriptionService.SubscribeAsync(request);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("unsubscribe")]
        public async Task<ActionResult<SubscriptionResponse>> Unsubscribe([FromBody] SubscriptionRequest request)
        {
            var result = await _subscriptionService.UnsubscribeAsync(request);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("check-status")]
        public async Task<ActionResult<StatusResponse>> CheckStatus([FromBody] SubscriptionRequest request)
        {
            var result = await _subscriptionService.CheckStatusAsync(request);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("register-service")]
        public async Task<ActionResult> RegisterService([FromBody] RegisterServiceRequest request)
        {
            var service = new Service
            {
                ServiceId = request.ServiceId,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                ServiceName = request.ServiceName,
                CreatedAt = DateTime.UtcNow
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Service registered successfully" });
        }

        public class RegisterServiceRequest
        {
            public string ServiceId { get; set; } = null!;
            public string Password { get; set; } = null!;
            public string ServiceName { get; set; } = null!;
        }
    }
}