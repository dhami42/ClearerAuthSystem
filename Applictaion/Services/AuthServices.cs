using ClearerAuthSytem.Applictaion.DTOs;
using ClearerAuthSytem.Core.Entities;
using ClearerAuthSytem.Core.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Application.Services;

public class AuthServices : IAuthServices
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthServices(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task<string> RegisterAsync(UserRegisterDto dto)
    {
        // Check if username already exists
        var existingUser = await _userRepository.GetByUsernameAsync(dto.Username);
        if (existingUser != null)
            throw new Exception("Username already taken");

        // (Optional) Check for duplicate email if repository supports it
        // var existingEmail = await _userRepository.GetByEmailAsync(dto.Email);
        // if (existingEmail != null)
        //     throw new Exception("Email already registered");

        // Validate password strength
        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6)
            throw new Exception("Password must be at least 6 characters long");

        // Create user entity
        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email
        };

        // Hash password
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        // Save user to database
        await _userRepository.AddAsync(user);

        // Return confirmation message instead of token
        return "User registered successfully. Please log in to get a token.";
    }

    public async Task<string> LoginAsync(UserLoginDto dto)
    {
        var user = await _userRepository.GetByUsernameAsync(dto.Username);
        if (user == null || !user.IsActive)
            throw new Exception("Invalid credentials");

        // Verify password
        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (result != PasswordVerificationResult.Success)
            throw new Exception("Invalid credentials");

        // Update last login time (optional persistence)
        user.LastLoginAt = DateTime.UtcNow;
        

        // Generate JWT token
        return GenerateToken(user);
    }

    private string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Issuer"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
