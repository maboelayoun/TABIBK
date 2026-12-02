namespace TABIBK.Models;

public sealed record AccountPasswordField(string Id, string Label, string Autocomplete, string? Hint = null);

public sealed record AccountNotice(string Id, string Heading, string Message);
