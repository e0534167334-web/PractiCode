namespace CvSite.Service;

/// <summary>הגדרות החיבור ל-GitHub. הערכים נטענים מ-secrets.json (Development) או ממשתני סביבה (Production).</summary>
public class GitHubIntegrationOptions
{
    public string UserName { get; set; } = "";   // שם המשתמש ב-GitHub
    public string Token { get; set; } = "";      // Personal Access Token
}
