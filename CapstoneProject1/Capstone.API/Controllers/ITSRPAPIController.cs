using Capstone.DAL.Model;
using Capstone.DAL.Repository;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;

namespace Capstone.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ITSRPAPIController : ControllerBase
    {
        private readonly IRepository _repository;
        private readonly IConfiguration _configuration;

        public ITSRPAPIController(
            IRepository repository,
            IConfiguration configuration)
        {
            _repository = repository;
            _configuration = configuration;
        }

        [HttpGet("Authenticate")]
        public IActionResult Authenticate(string userName, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userName) ||
                    string.IsNullOrWhiteSpace(password))
                {
                    return BadRequest(
                        "Username and password are required.");
                }

                var user = new User
                {
                    UserName = userName,
                    Password = password
                };

                if (!_repository.Authenticate(user))
                {
                    return Unauthorized(
                        "Invalid username or password.");
                }

                var authenticatedUser =
                    _repository.GetUser(userName);

                if (authenticatedUser == null)
                {
                    return Unauthorized(
                        "Invalid username or password.");
                }

                // Convert RoleId to role name
                string roleName;

                if (authenticatedUser.RoleId == 1)
                {
                    roleName = "User";
                }
                else if (authenticatedUser.RoleId == 2)
                {
                    roleName = "Admin";
                }
                else
                {
                    return Unauthorized(
                        "Invalid user role.");
                }

                // Create JWT claims
                var claims = new[]
                {
            new Claim(
                ClaimTypes.Name,
                authenticatedUser.UserName
            ),

            new Claim(
                ClaimTypes.Role,
                roleName
            ),

            new Claim(
                "RoleId",
                authenticatedUser.RoleId.ToString()
            )
        };

                // Get JWT key
                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        _configuration["Jwt:Key"]!
                    )
                );

                var credentials = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );

                // Create token
                var token = new JwtSecurityToken(
                    issuer: _configuration["Jwt:Issuer"],
                    audience: _configuration["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(
                        double.Parse(
                            _configuration["Jwt:ExpiryMinutes"]!
                        )
                    ),
                    signingCredentials: credentials
                );

                // Convert token to string
                var jwtToken =
                    new JwtSecurityTokenHandler()
                        .WriteToken(token);

                // Return token + user information
                return Ok(new
                {
                    token = jwtToken,
                    userName = authenticatedUser.UserName,
                    roleId = authenticatedUser.RoleId,
                    role = roleName
                });
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An error occurred while authenticating the user.");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("GetAllRequest")]
        public IActionResult GetAllRequest()
        {
            try
            {
                var requests = _repository.ViewRequests();

                if (requests == null || requests.Count == 0)
                {
                    return NotFound("No service requests found.");
                }

                return Ok(requests);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An error occurred while retrieving requests.");
            }
        }
        [Authorize]
        [HttpGet("GetRequestByuserName")]
        public IActionResult GetRequestByUN(string userName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userName))
                {
                    return BadRequest("Username is required.");
                }

                var loggedInUser = User.Identity?.Name;
                var role = User.FindFirst(ClaimTypes.Role)?.Value;

                // Admin can search any user's requests
                if (role != "Admin" &&
                    !string.Equals(
                        loggedInUser,
                        userName,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }

                var requests = _repository.ViewRequests(userName);

                return Ok(requests);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An error occurred while retrieving requests.");
            }
        }
        [Authorize(Roles = "User")]
        [HttpPost("reopen")]
        public IActionResult ReOpenRequest(ServiceRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingRequest =
                    _repository.GetRequestById(request.RequestId);

                if (existingRequest == null)
                {
                    return NotFound("Service request not found.");
                }

                var loggedInUser = User.Identity?.Name;

                if (string.IsNullOrWhiteSpace(loggedInUser))
                {
                    return Unauthorized("User is not authenticated.");
                }

                if (!string.Equals(
                        existingRequest.RaisedBy,
                        loggedInUser,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }

                // Only update the justification supplied by the user
                existingRequest.Justification = request.Justification;

                if (!_repository.ReOpenRequest(existingRequest))
                {
                    return BadRequest(
                        "Unable to reopen the request.");
                }

                var updatedRequest =
                    _repository.GetRequestById(request.RequestId);

                return Ok(updatedRequest);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An error occurred while reopening the request.");
            }
        }
        [Authorize(Roles = "User")]
        [HttpPost("CreateNewSerRequest")]
        public IActionResult Post(ServiceRequest newRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var loggedInUser = User.Identity?.Name;

                if (string.IsNullOrWhiteSpace(loggedInUser))
                {
                    return Unauthorized("User is not authenticated.");
                }

                newRequest.RaisedBy = loggedInUser;
                newRequest.RaisedOn = DateTime.Now;

                var requestId =
                    _repository.RaiseRequest(newRequest);

                if (requestId <= 0)
                {
                    return BadRequest(
                        "Unable to create service request.");
                }

                var createdRequest =
                    _repository.GetRequestById(requestId);

                return CreatedAtAction(
                    nameof(GetRequestById),
                    new { reqId = requestId },
                    createdRequest);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An error occurred while creating the request.");
            }
        }
        [Authorize]
        [HttpGet("GetRequestById")]
        public IActionResult GetRequestById(int reqId)
        {
            try
            {
                var request = _repository.GetRequestById(reqId);

                if (request == null)
                {
                    return NotFound("Service request not found.");
                }

                var loggedInUser = User.Identity?.Name;
                var role = User.FindFirst(ClaimTypes.Role)?.Value;

                // Admin can view any request
                if (role == "Admin")
                {
                    return Ok(request);
                }

                // User can view only their own request
                if (!string.Equals(
                        request.RaisedBy,
                        loggedInUser,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }

                return Ok(request);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An error occurred while retrieving the request.");
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("GetUser")]
        public IActionResult GetUser(string userName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userName))
                {
                    return BadRequest("Username is required.");
                }

                var user = _repository.GetUser(userName);

                if (user == null)
                {
                    return NotFound("User not found.");
                }

                return Ok(user);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An error occurred while retrieving the user.");
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("CloseRequest")]
        public IActionResult CloseRequest(int id)
        {
            try
            {
                var request = _repository.GetRequestById(id);

                if (request == null)
                {
                    return NotFound("Service request not found.");
                }

                if (!_repository.CloseRequest(id))
                {
                    return BadRequest("Unable to close the request.");
                }

                return Ok("Service request closed successfully.");
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An error occurred while closing the request.");
            }
        }
        [Authorize(Roles = "User")]
        [HttpGet("Delete")]
        public IActionResult Delete(int id)
        {
            try
            {
                var loggedInUser = User.Identity?.Name;

                if (string.IsNullOrWhiteSpace(loggedInUser))
                {
                    return Unauthorized("User is not authenticated.");
                }

                var request = _repository.GetRequestById(id);

                if (request == null)
                {
                    return NotFound("Service request not found.");
                }

                if (!string.Equals(
                        request.RaisedBy,
                        loggedInUser,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }

                if (!_repository.DeleteRequest(id))
                {
                    return BadRequest(
                        "Unable to delete the request.");
                }

                return Ok(
                    "Service request deleted successfully.");
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "An error occurred while deleting the request.");
            }
        }
    }
}