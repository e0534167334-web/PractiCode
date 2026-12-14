# CvSite

הרצה:

    cd CvSite.Api
    dotnet user-secrets set "GitHubIntegrationOptions:UserName" "your-user"
    dotnet user-secrets set "GitHubIntegrationOptions:Token" "ghp_xxxxxx"
    dotnet run

ואז לפתוח /swagger בכתובת שמופיעה בטרמינל.

Endpoints:
- GET /api/github/portfolio
- GET /api/github/search?repoName=..&language=CSharp&userName=..
