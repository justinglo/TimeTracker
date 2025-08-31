using backend.Interfaces;
using backend.Models;

namespace backend.Services;

public class UserService : BaseService, IUserService
{
    public UserService(IDataRepository dataRepository) : base(dataRepository)
    {
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await WrapAsync(_dataRepository.Users);
    }

    public async Task<User?> GetUserByIdAsync(string id)
    {
        return await WrapAsync(_dataRepository.Users.FirstOrDefault(u => u.Id == id));
    }

    public async Task<User> CreateUserAsync(CreateUserRequest request)
    {
        ValidateRequiredString(request.Username, "Username");

        if (await UserExistsAsync(request.Username))
            throw new InvalidOperationException("Username already exists");

        var newUser = new User
        {
            Id = GenerateId(),
            Username = request.Username.Trim(),
            CreatedAt = GetCurrentUtcTime()
        };

        _dataRepository.Users.Add(newUser);
        return await WrapAsync(newUser);
    }

    public async Task<bool> UserExistsAsync(string username)
    {
        return await WrapAsync(_dataRepository.Users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)));
    }
}
