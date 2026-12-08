namespace TABIBK.Models;

public sealed record AccountPasswordField(
    string Id,
    string Label,
    string Autocomplete,
    string? Hint = null,
    string? Name = null);
public sealed record AccountPhoneField(string Placeholder, string Name = "PhoneNumber", string? Value = null);

public sealed record AccountNotice(string Id, string Heading, string Message);
