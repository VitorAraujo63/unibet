using UniBet.Data.Contexts;
using UniBet.Entities;
using UniBet.Interfaces.IRepositories;

namespace UniBet.Repositories;

public class UserRepository : IUserRepository
{
    private  readonly Context _database;
    public UserRepository(Context database)
    {
        _database = database;
    }
    
    public User FindById(Guid UserId)
    {
        User user = _database.Users
            .Select(usr => usr)
            .Where(usr => usr.Id == UserId)
            .First();
        
        return user;
        
    }
}