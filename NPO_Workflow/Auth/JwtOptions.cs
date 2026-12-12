namespace NPO_Workflow.Auth;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "NPO_Workflow";

    public string Audience { get; set; } = "NPO_Workflow";

    public string Key { get; set; } = string.Empty;

    public int LifetimeMinutes { get; set; } = 480;
}
