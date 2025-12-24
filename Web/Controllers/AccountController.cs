using System.Net;
using Domain.Dtos;
using Domain.Response;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Application.DTOs;

namespace Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new Response<RegisterDto>(HttpStatusCode.BadRequest, errors));
            }

            var response = await _accountService.Register(model);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new Response<string>(HttpStatusCode.BadRequest, errors));
            }

            var response = await _accountService.Login(model);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new Response<string>(HttpStatusCode.BadRequest, errors));
            }

            var response = await _accountService.ForgotPasswordTokenGenerator(model);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new Response<string>(HttpStatusCode.BadRequest, errors));
            }

            var response = await _accountService.ResetPassword(model);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(new Response<string>(HttpStatusCode.BadRequest, errors));
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var response = await _accountService.ChangePassword(model, userId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("add-role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddUserToRole([FromBody] UserRoleDto model)
        {
            var response = await _accountService.AddOrRemoveUserFromRole(model, false);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("remove-role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveUserFromRole([FromBody] UserRoleDto model)
        {
            var response = await _accountService.AddOrRemoveUserFromRole(model, true);
            return StatusCode(response.StatusCode, response);
        }
    }
}