using System.Web;

public class CookieSetup
{
    public void Configure(HttpCookie session)
    {
        // ruleid: csharp-insecure-cookie-flags
        session.HttpOnly = false;
        // ruleid: csharp-insecure-cookie-flags
        session.Secure = false;
    }

    public void ConfigureSafe(HttpCookie session)
    {
        // ok: csharp-insecure-cookie-flags
        session.HttpOnly = true;
        // ok: csharp-insecure-cookie-flags
        session.Secure = true;
    }
}
