using InkSync.Application.DTOs;
using InkSync.Application.Mappers;
using InkSync.Application.Utils;
using InkSync.Domain.Repositories;

namespace InkSync.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;

    public UserService(IUserRepository _repo)
    {
        this._repo = _repo;
    }

    public async Task<AuthResultDTO> LoginUser(LoginUserDTO userDTO)
    {
        try
        {
            var user = await _repo.GetUserByEmailAsync(userDTO.Email);

            if (user is null || !PasswordHasher.verify(userDTO.Password, user.PassHash))
                throw new ArgumentException("Wrong email or password!");

            return MapperUtil.MapUserToAuthDTO(user);
        }
        catch (ArgumentException ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public async Task<AuthResultDTO> RegisterUser(RegisterUserDTO userDTO)
    {
        try
        {
            var user = await _repo.CreateUserAsync(MapperUtil.MapRegisterDtoToUser(userDTO));

            if (user is null)
                throw new ArgumentException("Something went wrong on our part. Please try again!");

            return MapperUtil.MapUserToAuthDTO(user);
        }
        catch (ArgumentException ex)
        {
            throw new ArgumentException(ex.Message);
        }
    }

    public Task DeleteUserAsync(RegisterUserDTO userDTO)
    {
        throw new NotImplementedException();
    }
}
