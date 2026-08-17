
using Domain;
using Infastructure;
Database db = new Database();
db.CreateUser(new User { Id = 1, FullName = "Ibragim" });
db.CreateUser(new User { Id = 2, FullName = "Ali" });
db.CreateUser(new User { Id = 3, FullName = "Bob" });
Console.WriteLine("=== ALL USERS ===");

foreach (User user in db.users)
{
    Console.WriteLine($"{user.Id} - {user.FullName}");
}
Console.WriteLine("=== GET USER ===");
User foundUser = db.GetUserId(2);
if (foundUser != null)
{
    Console.WriteLine($"{foundUser.Id} - {foundUser.FullName}");
}
Console.WriteLine("=== UPDATE USER ===");
db.UpdateUser(2, "Alisher");
User updatedUser = db.GetUserId(2);
if (updatedUser != null)
{
    Console.WriteLine($"{updatedUser.Id} - {updatedUser.FullName}");
}
Console.WriteLine("=== DELETE USER ===");
db.DeleteUser(3);
foreach (User user in db.users)
{
    Console.WriteLine($"{user.Id} - {user.FullName}");
}
Console.WriteLine("=== SEARCH USERS ===");
List<User> result = db.SearchUsers("Ali");

foreach (User user in result)
{
    Console.WriteLine($"{user.Id} - {user.FullName}");
}