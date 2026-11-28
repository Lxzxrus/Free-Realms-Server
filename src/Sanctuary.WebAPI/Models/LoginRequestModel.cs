using System.ComponentModel.DataAnnotations;

namespace Sanctuary.WebAPI.Models;

public class LoginRequestModel
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, ErrorMessage = "Username must be at most 50 characters long.")]
    public required string Username { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, ErrorMessage = "Password must be at most 100 characters long.")]
    public required string Password { get; set; }

    /// <summary>
    /// <c>"memory"</c> or <c>"saved"</c> asks for a device token as well. Checked in the handler, not here, so that
    /// a server with device tokens turned off ignores it as an older server would.
    /// </summary>
    public string? Device { get; set; }

    /// <summary>What the launcher calls this PC. Display only.</summary>
    public string? Label { get; set; }
}