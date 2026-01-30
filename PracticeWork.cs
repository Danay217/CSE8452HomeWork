using System;
using System.Collections.Generic;

public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public User(string name, string email, string role)
    {
        Name=name;
        Email=email;
        Role=role;
    }
}
public class UserManager
{
    private readonly List<User> _users = new List<User>();
    //ПОИСК
    private User FindUser(string email)
    {
        return _users.Find(u => u.Email == email);
    }
    //ДОБАВЛЕНИЕ ПОЛЬЗОВАТЕЛЯ
    public void AddUser(User user)
    {
        if (FindUser(user.Email)==null)
        {
            _users.Add(user);
        }
    }
    //УДАЛЕНИЕ ПОЛЬЗОВАТЕЛЯ
    public void RemoveUser(string email)
    {
        var user = FindUser(email);
        if (user != null)
        {
            _users.Remove(user);
        }
    }
    //ОБНОВЛЕНИЕ ПОЛЬЗОВАТЕЛЯ
    public void UpdateUser(string email,string newName,string newRole)
    {
        var user = FindUser(email);
        if (user != null)
        {
            user.Name = newName;
            user.Role = newRole;
        }
    }
    //ВЫВОД
    public void PrintUsres()
    {
        foreach (var user in _users)
        {
            Console.WriteLine($"{user.Name}, {user.Email},{user.Role}");
        }
    }
}

class Program 
{
    static void Main()
    {
        UserManager manager =  new UserManager();
        //Добваление пользователя
        manager.AddUser(new User("Danay", "nazarovdanai123@gmail.com", "Admin"));
        manager.AddUser(new User("Alihan", "naggets@mail.com", "User"));
        manager.PrintUsres();
        //Обновление и удаление
        manager.UpdateUser("naggets@mail.com", "Ualihan", "Admin");
        manager.RemoveUser("nazarovdanai123@gmail.com");
        manager.PrintUsres();
    }
}




