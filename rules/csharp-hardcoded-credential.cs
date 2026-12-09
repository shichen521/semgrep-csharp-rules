public class Config
{
    // ruleid: csharp-hardcoded-credential
    private string password = "hunter2-is-not-good";

    public void Configure()
    {
        // ruleid: csharp-hardcoded-credential
        this.apiKey = "AKIAIOSFODNN7EXAMPLE";
    }

    // ok: csharp-hardcoded-credential
    private string loadedFromEnv = System.Environment.GetEnvironmentVariable("DB_PASSWORD");

    // ok: csharp-hardcoded-credential
    private string displayName = "admin";
}
