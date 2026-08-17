using Domain;

namespace Infastructure;

public class Database
{
    public List<User> users = new List<User>();
    public void CreateUser(User user)
    {
        users.Add(user);
    }
    public User GetUserId(int id)
    {
        foreach(User user in users)
        {
            if(user.Id == id)
            {
                return user;
            }
        }
        return null;
    }
    public void UpdateUser(int id , string fullName)
    {
        foreach(User user in users)
        {
            if(user.Id == id)
            {
                user.FullName = fullName;
            }
        }
    }
    public void DeleteUser(int id)
    {
        User user = GetUserId(id);
        users.Remove(user);
    }
    public List<User> SearchUsers(string keyword)
    {
        List<User> result = new List<User>();

        foreach (User user in users)
        {
            if (user.FullName.Contains(keyword))
            {
            result.Add(user);
            }
        }
    return result;
    }
}
