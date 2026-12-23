
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SCG.AuditoriumBooking.api.Logging;
using SCG.AuditoriumBooking.Application.Features.Authentication.AuditoriumAdminRequest.DTOs;
using SCG.AuditoriumBooking.Application.Features.Authentication.Login.DTOs;
using SCG.AuditoriumBooking.Application.Features.Authentication.Login.Services;
using SCG.AuditoriumBooking.Application.Features.Authentication.Register.DTOs;
using SCG.AuditoriumBooking.Application.Features.Authentication.Register.Services;

namespace SCG.AuditoriumBooking.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly LoginService _loginService;
    private readonly AuditLogger _auditLogger;
    private readonly RegisterUserService _registerUserService;

    public AuthController(
        LoginService loginService,
        RegisterUserService registerUserService,
        AuditLogger auditLogger)
    {
        _loginService = loginService;
        _registerUserService = registerUserService;
        _auditLogger = auditLogger;
    }

    // ============================================================
    // LOGIN
    // POST: api/Auth/login
    // ============================================================

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _loginService.LoginAsync(
                request,
                cancellationToken);

            if (response is null)
            {
                const string message = "Invalid email or password.";

                _auditLogger.Log(
                    userId: null,
                    action: "Login",
                    status: "Failure",
                    description: $"HTTP {StatusCodes.Status401Unauthorized} - {message}");

                return Unauthorized(new
                {
                    message
                });
            }

            const string successMessage = "User logged in successfully.";

            _auditLogger.Log(
                userId: response.UserId,
                action: "Login",
                status: "Success",
                description: $"HTTP {StatusCodes.Status200OK} - {successMessage}");

            return Ok(response);
        }
        catch (Exception)
        {
            const string message =
                "Login processing failed due to an unexpected error.";

            _auditLogger.Log(
                userId: null,
                action: "Login",
                status: "Failure",
                description: $"HTTP {StatusCodes.Status500InternalServerError} - {message}");

            throw;
        }
    }

    // ============================================================
    // NORMAL USER REGISTRATION
    // POST: api/Auth/register
    // ============================================================

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _registerUserService.RegisterAsync(
                request,
                cancellationToken);

            if (response is null)
            {
                const string message =
                    "Unable to register with these details.";

                _auditLogger.Log(
                    userId: null,
                    action: "Register",
                    status: "Failure",
                    description: $"HTTP {StatusCodes.Status409Conflict} - {message}");

                return Conflict(new
                {
                    message
                });
            }

            const string successMessage =
                "User registered successfully.";

            _auditLogger.Log(
                userId: response.UserId,
                action: "Register",
                status: "Success",
                description: $"HTTP {StatusCodes.Status201Created} - {successMessage}");

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }
        catch (ArgumentException ex)
        {
            _auditLogger.Log(
                userId: null,
                action: "Register",
                status: "Failure",
                description: $"HTTP {StatusCodes.Status400BadRequest} - {ex.Message}");

            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlException
                  && (sqlException.Number == 2601 ||
                      sqlException.Number == 2627))
        {
            const string message =
                "Unable to register with these details.";

            _auditLogger.Log(
                userId: null,
                action: "Register",
                status: "Failure",
                description: $"HTTP {StatusCodes.Status409Conflict} - {message}");

            return Conflict(new
            {
                message
            });
        }
        catch (Exception)
        {
            const string message =
                "Registration failed due to an unexpected error.";

            _auditLogger.Log(
                userId: null,
                action: "Register",
                status: "Failure",
                description: $"HTTP {StatusCodes.Status500InternalServerError} - {message}");

            throw;
        }
    }

    // ============================================================
    // AUDITORIUM ADMIN REGISTRATION REQUEST
    // POST: api/Auth/auditorium-admin-request
    // ============================================================

    [AllowAnonymous]
    [HttpPost("auditorium-admin-request")]
    public async Task<IActionResult> SubmitAuditoriumAdminRequest(
        [FromBody] AuditoriumAdminRequestDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response =
                await _registerUserService.SubmitAuditoriumAdminRequestAsync(
                    request,
                    cancellationToken);

            const string successMessage =
                "Auditorium admin registration request submitted successfully.";

            _auditLogger.Log(
                userId: null,
                action: "AuditoriumAdminRequest",
                status: "Success",
                description: $"HTTP {StatusCodes.Status201Created} - {successMessage}");

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }
        catch (ArgumentException ex)
        {
            _auditLogger.Log(
                userId: null,
                action: "AuditoriumAdminRequest",
                status: "Failure",
                description: $"HTTP {StatusCodes.Status409Conflict} - {ex.Message}");

            return Conflict(new
            {
                message = ex.Message
            });
        }
        catch (DbUpdateException ex)
    when (ex.InnerException is SqlException sqlException
          && (sqlException.Number == 2601 ||
              sqlException.Number == 2627))
        {
            const string responseMessage =
                "A registration request or account already exists with this email address.";

            var sqlErrorMeaning = sqlException.Number switch
            {
                2601 => "Cannot insert duplicate key row in a unique index.",
                2627 => "Violation of PRIMARY KEY or UNIQUE constraint.",
                _ => "Database constraint violation."
            };

            _auditLogger.Log(
                userId: null,
                action: "AuditoriumAdminRequest",
                status: "Failure",
                description:
                    $"HTTP 409 Conflict - SQL Error {sqlException.Number}: {sqlErrorMeaning} Response: {responseMessage}");

            return Conflict(new
            {
                message = responseMessage
            });
        }
        catch (Exception)
        {
            const string message =
                "Auditorium admin registration request failed due to an unexpected error.";

            _auditLogger.Log(
                userId: null,
                action: "AuditoriumAdminRequest",
                status: "Failure",
                description: $"HTTP {StatusCodes.Status500InternalServerError} - {message}");

            throw;
        }
    }
}
