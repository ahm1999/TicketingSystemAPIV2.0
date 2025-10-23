using APPLICATION;
using APPLICATION.Abstractions;
using APPLICATION.DTOs.AppUserRoles;
using APPLICATION.UseCases.ApplicatioUser.Commands;
using APPLICATION.UseCases.Organizations.Commands;
using DOMAIN.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IDispatcher _dispatcher;

        public UserController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpPost("SetUser")]
        [Authorize]
        public async Task<IActionResult> SetApplicationUser(CancellationToken token) {

            var command = new CreateApplicationUserCommand();

            var response =  await _dispatcher.Dispatch<CreateApplicationUserCommand, ServiceResponse<ApplicationUser>>(command, token);

            if (!response._Success)
            {
                return BadRequest(response);
            }
            return Ok(response);

        }


        [HttpGet("CurrnetUserRoles")]
        [Authorize]

        public async Task<IActionResult> GetCurrentRoles(CancellationToken token) {

            var Command = new GetUserRolesCommand();

            var response = await _dispatcher.Dispatch<GetUserRolesCommand, ServiceResponse<List<RoleResponseDTO>>>(Command);

            if (!response._Success)
            {
                return BadRequest(response);
            }
            return Ok(response);


        }

    }
}
