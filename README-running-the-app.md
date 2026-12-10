# Running the App

Install the .NET 8 SDK and open two PowerShell terminals at the repository root. Run the API first, then the website. You can also open `DigitalMuseum.slnx` in Visual Studio.

## Quick start

### Terminal 1 — API

To browse the sample exhibit with in-memory data and no S3 photos, run these settings first. To use DynamoDB or S3, set the [storage options](#dynamodb-storage-optional) and [image configuration](README-summary-ports-endpoints-quickLinks.md#api-endpoints) you need before running the API command below.

```powershell
$env:Storage__Provider = 'InMemory'
$env:MuseumImages__Region = 'ca-central-1'
Remove-Item Env:MuseumImages__BucketName -ErrorAction SilentlyContinue
```

The API uses the region setting to initialize the S3 client when opening an exhibit item.

```powershell
dotnet run --project .\DigitalMuseum.Api\DigitalMuseum.Api.csproj --launch-profile https
```

### Terminal 2 — Website

```powershell
dotnet run --project .\DigitalMuseum.Web\DigitalMuseum.Web.csproj --launch-profile https
```

Open the [Museum Portal](https://localhost:7109) and browse Dinosaurs, or open [Swagger UI](https://localhost:7147/swagger) to explore the API. Keep both terminals running. Press Ctrl+C to stop either app.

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
- The quick start uses in-memory storage for exhibits, items, and submissions. Restarting the API resets in-memory data.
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
