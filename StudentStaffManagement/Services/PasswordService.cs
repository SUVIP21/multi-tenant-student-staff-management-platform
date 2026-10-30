using System.Security.Cryptography;

namespace StudentStaffManagementSystem.Services;

/// <summary>
/// Handles password hashing and verification.
///
/// IMPORTANT:
/// We never store plain-text passwords in MySQL.
///
/// The project requirements explicitly state that sensitive
/// information must not be stored in plain text.
///
/// PBKDF2 is used here to derive a cryptographic password hash
/// from the user's password and a randomly generated salt.
///
/// The database stores the resulting hash and salt together.
/// </summary>
public class PasswordService
{
    // Number of PBKDF2 iterations.
    // A deliberately high value makes password cracking more expensive.
    private const int Iterations = 100_000;

    // A 256-bit salt.
    private const int SaltSize = 32;

    // A 256-bit derived password hash.
    private const int HashSize = 32;

    /// <summary>
    /// Creates a salted PBKDF2 password hash.
    ///
    /// The returned string contains:
    /// iteration count + salt + hash
    /// </summary>
    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException(
                "Password cannot be empty.",
                nameof(password));
        }

        // Generate a unique random salt for this password.
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

        // Generate the password-derived hash.
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        // Store the values as Base64 so they can safely be stored in MySQL.
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    /// <summary>
    /// Checks whether a supplied password matches the stored hash.
    /// </summary>
    public bool VerifyPassword(string password, string storedHash)
    {
        try
        {
            string[] parts = storedHash.Split('.');

            if (parts.Length != 3)
            {
                return false;
            }

            int iterations = int.Parse(parts[0]);

            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] storedPasswordHash = Convert.FromBase64String(parts[2]);

            byte[] calculatedHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                storedPasswordHash.Length);

            // Cryptographic comparison prevents timing-based attacks.
            return CryptographicOperations.FixedTimeEquals(
                calculatedHash,
                storedPasswordHash);
        }
        catch
        {
            // Invalid/corrupt password hashes simply fail authentication.
            return false;
        }
    }
}