using CrudApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CrudApi.Controllers;

[ApiController]
[Route("Api/[controller]")]
public class UsersController : ControllerBase
{
    private static List<User> users = new List<User>()
    {
    new User{Age = 100, Gender =  "Male", Id = 1, Name = "Juan"},
    new User {Age =  100, Gender =  "Female", Id = 2, Name = "Maria"},
    new User{Age = 12, Gender = "Male", Id= 3, Name = "chipi"}
    };

    [HttpGet]
    public ActionResult<IEnumerable<User>> Get()
    {
        return  Ok(users);
    }

    [HttpGet("{Id}")]
    public ActionResult<User>GetUserById(int Id)
    {
        var user = users.Find(u => u.Id == Id);

        if (user==null)
        {
            return NotFound();
        }
        
        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User>CreateUser(User newUser)
    {
        users.Add(newUser);
        return CreatedAtAction(nameof(GetUserById), new { Id=newUser.Id }, newUser);
    }

    [HttpPut("{id}")]
    public ActionResult UpdateUser(int id, User updateUser)
    {
        var existingUser = users.Find(u=>u.Id == id);
        if (existingUser == null)
        {
            return  NotFound();
        }
        existingUser.Name = updateUser.Name;
        existingUser.Age = updateUser.Age;
        existingUser.Gender = updateUser.Gender;
        return Ok(existingUser);
    
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteUser(int id)

    {
        var user = users.Find(u => u.Id == id);
        if (user==null)
        {
            return NotFound();
        }
        users.Remove(user);
        return Ok();
    }
    
}