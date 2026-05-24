namespace UserManagementAPI.Domain;

using System.ComponentModel.DataAnnotations;

public class User
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }

    public IEnumerable<ValidationResult> Validate()
    {
        var results = new List<ValidationResult>();

        if (string.IsNullOrWhiteSpace(Name))
        {
            results.Add(new ValidationResult("Name cannot be empty.", [nameof(Name)]));
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            results.Add(new ValidationResult("Email cannot be empty.", [nameof(Email)]));
        }
        else if (!IsValidEmail(Email))
        {
            results.Add(new ValidationResult("Email format is invalid.", [nameof(Email)]));
        }

        return results;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}