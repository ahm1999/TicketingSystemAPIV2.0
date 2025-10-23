using APPLICATION;
using APPLICATION.Abstractions;
using APPLICATION.DTOs.AppUserRoles;
using APPLICATION.DTOs.Organization;
using APPLICATION.UseCases.Organizations.Commands;
using DOMAIN.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationController : ControllerBase
    {

        private readonly IDispatcher _dispatcher;

        public OrganizationController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }


        [HttpPost("Create")]
        [Authorize]
        public async Task<IActionResult> CreateOrganization([FromBody]AddOrganizationCommand command,CancellationToken token) {

            var response = await _dispatcher.Dispatch<AddOrganizationCommand, ServiceResponse<OrganizationResponseDTO>>(command,token);
            if (!response._Success)
            {   
                return BadRequest(response);
                
            }

            return Ok(response);
        
        }

        [HttpPost("AddToOrganization/AppUserId/{AppUserId:Guid}/OrgId/{OrgId:guid}/Role/{Role}")]
        [Authorize]

        public async Task<IActionResult> AddUserToOrganization(
            [FromRoute] Guid AppUserId,
            [FromRoute] Guid OrgId,
            [FromRoute] OrganziatationRoles Role
            ,CancellationToken token
            )
        { 
            var command = new AddUserToOrganizationCommand(OrgId, AppUserId, Role);

            var response = await _dispatcher.Dispatch<AddUserToOrganizationCommand, ServiceResponse<RoleResponseDTO>>(command,token);


            if (!response._Success)
            {
                return BadRequest(response);

            }

            return Ok(response);



        }

    }
}
