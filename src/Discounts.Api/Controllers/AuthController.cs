using Asp.Versioning;
using Discounts.Application.Auth;
using Discounts.Application.Auth.Commands.Login;
using Discounts.Application.Auth.Commands.Register;
using Discounts.Application.Common.Dtos;
using Discounts.Persistence.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Discounts.Api.Controllers
{
   
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _config;
        private readonly SignInManager<AppUser> _signInManager;

        public AuthController(UserManager<AppUser> userManager, IConfiguration config, IMediator mediator, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _config = config;
            _mediator = mediator;
            _signInManager = signInManager;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest model)
        {
            var token = await _mediator.Send(new LoginCommand(model.Email, model.Password));
            return Ok(new { Token = token });
        }


        [HttpPost("register-customer")]
        public async Task<IActionResult> RegisterCustomer([FromBody] Discounts.Application.Auth.Commands.Register.RegisterRequest request)
        {
            var command = new RegisterCommand(request.Email, request.Password, AppRoles.Customer);
            await _mediator.Send(command);
            return StatusCode(201, new { message = "Customer account created successfully." });
        }

        [HttpPost("register-merchant")]
        public async Task<IActionResult> RegisterMerchant([FromBody] Discounts.Application.Auth.Commands.Register.RegisterRequest request)
        {
            var command = new RegisterCommand(request.Email, request.Password, AppRoles.Merchant);
            await _mediator.Send(command);
            return StatusCode(201, new { message = "Merchant account created successfully." });
        }

        
    }
}
