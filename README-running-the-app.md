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

### DynamoDB storage (optional)
- By default the API keeps exhibits, items and submissions **in memory** (`"Storage": { "Provider": "InMemory" }` in `DigitalMuseum.Api\appsettings.json`), so nothing else is needed to run it.
- To keep the data in **DynamoDB** instead, set the environment variables below in the API's terminal **before** the API run command. They only last for that terminal.
- On start, the API creates any missing tables (`Exhibits`, `ExhibitItems`, `Submissions`) and adds the sample data (6 exhibits with 2 items each) that is not there yet.

**With DynamoDB Local** (on your computer, needs Java 17 or later):
1. Download and unzip DynamoDB Local from the AWS guide: https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/DynamoDBLocal.DownloadingAndRunning.html
2. In a **separate terminal**, from the unzipped folder, start it & keep it running:
```powershell
java "-Djava.library.path=./DynamoDBLocal_lib" -jar DynamoDBLocal.jar -sharedDb -port 8000
```
3. In the API terminal:
```powershell
$env:Storage__Provider="DynamoDb"
$env:DynamoDb__ServiceUrl="http://localhost:8000"
```

**With AWS** (keys are never saved in the repo):
```powershell
$env:Storage__Provider="DynamoDb"
$env:AWS_ACCESS_KEY_ID="<your access key>"
$env:AWS_SECRET_ACCESS_KEY="<your secret key>"
$env:AWS_REGION="<your region, for example us-east-1>"
```
- Leave `DynamoDb__ServiceUrl` unset (or empty) to use AWS.
- The table names can be changed with `$env:DynamoDb__ExhibitsTable`, `$env:DynamoDb__ExhibitItemsTable` and `$env:DynamoDb__SubmissionsTable`.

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
