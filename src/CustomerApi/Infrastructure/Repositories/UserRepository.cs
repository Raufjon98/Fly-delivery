using CustomerApi.Data;
using CustomerApi.DTOs;
using CustomerApi.Interfaces;
using CustomerApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace CustomerApi.Repositories;

public class UserRepository : IUserRepository
{
    private readonly CustomerDbContext _context;

    public UserRepository(CustomerDbContext context)
    {
        _context = context;        
    }
    public async Task<List<User>> GetUsersAsync()
    {
         return await _context.Users.ToListAsync();
    }

    public async Task<User?> GetUserAsync(string id)
    {
        var customer = await _context.Users.FirstOrDefaultAsync(c=>c.Id == id);
        return customer;
    }

    public async Task<User> CreateUserAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateUserAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteUserAsync(User user)
    {
        _context.Users.Remove(user);
        return await _context.SaveChangesAsync() > 0;        
    }
}