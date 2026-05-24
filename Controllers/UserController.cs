using System.Collections.Concurrent;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Domain;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private static readonly ConcurrentDictionary<int, User> _users = new();

    [HttpGet]
    [ProducesResponseType(typeof(IList<User>), StatusCodes.Status200OK)]
    public ActionResult<IList<User>> GetUsers()
    {
        return Ok(_users.Values.ToList());
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<User> GetUser(int id)
    {
        if (_users.TryGetValue(id, out var user))
        {
            return Ok(user);
        }
        return NotFound();
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult CreateUser(User user)
    {
        if (user == null)
            return BadRequest("User cannot be null.");

        if (user.Id <= 0)
            return BadRequest("User ID must be a positive integer.");

        var validationResults = user.Validate().ToList();
        if (validationResults.Count != 0)
        {
            return BadRequest(new { errors = validationResults.Select(r => r.ErrorMessage) });
        }

        if (_users.Values.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict("A user with this email already exists.");
        }

        if (!_users.TryAdd(user.Id, user))
        {
            return Conflict($"A user with ID {user.Id} already exists.");
        }

        return Created();
    }

    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult UpdateUser(int id, User user)
    {
        if (user == null)
            return BadRequest("User cannot be null.");

        if (user.Id != id)
            return BadRequest("User Id must match");

        if (user.Id <= 0)
            return BadRequest("User ID must be a positive integer.");

        var validationResults = user.Validate().ToList();
        if (validationResults.Count != 0)
        {
            return BadRequest(new { errors = validationResults.Select(r => r.ErrorMessage) });
        }

        if (_users.Values.Any(u => u.Id != id && u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
        {
            return Conflict("A user with this email already exists.");
        }

        var existedBefore = _users.ContainsKey(id);
        _users.AddOrUpdate(id, user, (_, __) => user);

        return existedBefore ? Ok() : Created();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public ActionResult DeleteUser(int id)
    {
        _users.TryRemove(id, out _);
        return NoContent();
    }
}