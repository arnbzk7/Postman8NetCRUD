namespace CrudApi.Models;

public class User
{
    public int Id { set; get; }
    public string Name { set; get; } = string.Empty;
    public int Age { set; get; }
    public string Gender { set; get; } = string.Empty;

}