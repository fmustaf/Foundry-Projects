# EntraWebAppDemo

Minimal ASP.NET Core MVC application demonstrating Microsoft Entra ID authentication with Microsoft.Identity.Web.

## Visual Studio setup

1. In Microsoft Entra admin center, create an App registration for a single organizational tenant.
2. Add a Web redirect URI: `https://localhost:5001/signin-oidc`.
3. Copy the Directory (tenant) ID and Application (client) ID.
4. Open `EntraWebAppDemo.sln` in Visual Studio 2022.
5. Update `appsettings.json` with your TenantId and ClientId.
6. Restore NuGet packages and press F5.
7. Choose **Sign in with Microsoft**.
8. Open **Secure** to test `[Authorize]` and **Claims** to inspect Entra-issued claims.

No client secret is required for this basic sign-in-only demo.
