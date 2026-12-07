## Getting started

Open `DigitalMuseum.slnx` in Visual Studio and **build the solution** from PowerShell using the commands below. 

## Commands

Run these commands from the repository root (can use the Developer powershell in Visual Studio).

### Run Commands: 
- Run each in a **seperate terminal**, & keep them running
- `Ctrl + C` & re-run these commands after changing associated code to restart the app
- these commands **build + run** the projects + their apps & all dependencies (aka just run these 2 commands to build + run everything in this project)
```powershell
# Builds/runs API + DATA projects/apps
dotnet run --project .\DigitalMuseum.Api\DigitalMuseum.Api.csproj --launch-profile https
```
```powershell
# Builds/Runs WEB project and app
dotnet run --project .\DigitalMuseum.Web\DigitalMuseum.Web.csproj --launch-profile https
```

### Build Commands (Optional):
- to check if code **compiles only** (can skip this & just run the Run commands, which build + launch all projects)

```powershell
# Data project
dotnet build .\DigitalMuseum.Data\DigitalMuseum.Data.csproj

# API project 
dotnet build .\DigitalMuseum.Api\DigitalMuseum.Api.csproj
```

### Misc
- If the **API Run** command fails, try using the HTTP profile: 
`dotnet run --project .\DigitalMuseum.Api\DigitalMuseum.Api.csproj --launch-profile http`
- **AutoMapper** is already listed in the API project file and is restored during the build. For reference, this is the one-time command that was used to add it:
`dotnet add .\DigitalMuseum.Api\DigitalMuseum.Api.csproj package AutoMapper --version 16.3.0`

## Curator access for the local demo

1. In Visual Studio, right-click **DigitalMuseum.Web** in Solution Explorer and select **Manage User Secrets**.
2. Add the `Curator` section to `secrets.json`, keeping any existing settings. Replace both placeholders with your local demo credentials.

   ```json
   {
     "Curator": {
       "Username": "<your demo username>",
       "Password": "<your demo password>"
     }
   }
   ```

   User Secrets stores these values outside the repository. Keep the demo credentials in `secrets.json`.

3. Start the API and Web app using the HTTPS run commands above. Restart the Web app if it was already running when you saved `secrets.json`.
4. Open the [Museum Portal](https://localhost:7109) and choose **Manage Exhibits** or **Curator Review**. Sign in with the credentials you configured. Confirm that you can open the curator screens, then sign out and confirm that they prompt for sign-in again.
