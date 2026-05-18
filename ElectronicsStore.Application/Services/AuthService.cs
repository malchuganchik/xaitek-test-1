using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Interfaces;
using BCryptNet = BCrypt.Net.BCrypt;

namespace ElectronicsStore.Application.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            var username = registerDto.Username.Trim();
            var email = registerDto.Email.Trim().ToLowerInvariant();

            if (await _userRepository.GetByEmailAsync(email) != null)
            {
                throw new InvalidOperationException("User with this email already exists.");
            }

            if (await _userRepository.GetByUsernameAsync(username) != null)
            {
                throw new InvalidOperationException("User with this username already exists.");
            }

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = BCryptNet.HashPassword(registerDto.Password),
                Role = "User",
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.CreateAsync(user);
            return CreateAuthResponse(createdUser);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var email = loginDto.Email.Trim().ToLowerInvariant();
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null || !BCryptNet.Verify(loginDto.Password, user.PasswordHash))
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            return CreateAuthResponse(user);
        }

        private AuthResponseDto CreateAuthResponse(User user)
        {
            return new AuthResponseDto
            {
                Token = _jwtTokenGenerator.GenerateToken(user),
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role
            };
        }
    }
}
