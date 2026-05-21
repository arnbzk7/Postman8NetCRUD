using CrudApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using CrudApi.Infrastructure.Persistence;

namespace CrudApi.Controllers;

[ApiController]
[Route("Api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly DatabaseDbContext _context;
    public UsersController(DatabaseDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<IEnumerable<User>> Get()
    {
        var users = _context.Users.ToList();
        return Ok(users);
    }

    [HttpGet("{Id}")]
    public ActionResult<User>GetUserById(int Id)
    {
        var user = _context.Users.Find(Id);

        if (user == null)
        {
            return NotFound("Usuario no encontrado.");
        }

        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User>CreateUser(User newUser)
    {
        _context.Users.Add(newUser);        
        _context.SaveChanges();
        return Ok(newUser);
    }

    [HttpPut("{id}")]
    public ActionResult UpdateUser(int id, User updateUser)
    {
        var existingUser = _context.Users.Find(id);

        if (existingUser == null)
        {
            return NotFound("El usuario que intentas actualizar no existe.");
        }

        // 2. Se modifican las propiedades del objeto que EF Core ya está rastreando
        existingUser.Name = updateUser.Name;
        existingUser.Age = updateUser.Age;
        existingUser.Gender = updateUser.Gender;
        
        _context.SaveChanges();        
        return Ok(existingUser);

    }

    [HttpDelete("{id}")]
    public ActionResult DeleteUser(int id)

    {
        var user = _context.Users.Find(id);
        if (user == null) return NotFound();

        _context.Users.Remove(user); 
        _context.SaveChanges(); 

        return NoContent();
    }
    //metodos HTTP para buscar por NOMBRE, pueden ser otros tambien. 
    [HttpGet("ByName/{name}")]
    public ActionResult<IEnumerable<User>> GetUserByName(string name)
    {
        var users = _context.Users
            .Where(u => u.Name.Contains(name))
            .ToList();

        return Ok(users);
    }
}