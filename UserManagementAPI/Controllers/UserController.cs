using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(UserStore.Users);

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var user = UserStore.Users.FirstOrDefault(u => u.Id == id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public IActionResult Create(User user)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        user.Id = UserStore.Users.Any() ? UserStore.Users.Max(u => u.Id) + 1 : 1;
        UserStore.Users.Add(user);

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, User updatedUser)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var user = UserStore.Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound();

        user.Name = updatedUser.Name;
        user.Email = updatedUser.Email;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = UserStore.Users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound();

        UserStore.Users.Remove(user);
        return NoContent();
    }
}
