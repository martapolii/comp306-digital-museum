# Digital Museum local demo

Open three PowerShell tabs in this order. Keep all three running while using the site. If a tab is already running the right process, reuse it.

| Order | PowerShell tab | Ready when |
| --- | --- | --- |
| 1 | DynamoDB Local | The startup output shows port 8001. |
| 2 | Museum API | The ASP.NET Core logs show that it is listening. |
| 3 | Museum web app | The browser can open https://localhost:7109. |

## One-time setup

If the bucket already exists, skip the bucket setup and start with Step 1.

1. In the AWS account you use with the `c306-museum` profile, open the [S3 console](https://console.aws.amazon.com/s3/), choose **General purpose buckets**, then **Create bucket**.
2. Use **Canada (Central)** (`ca-central-1`) and the bucket name `c306-museum-app-demo-photos`.
3. Keep **Block all public access** on, **ACLs disabled**, **Bucket Versioning** disabled, and default encryption set to **SSE-S3**. Choose **Create bucket**.

Set up curator credentials once using the [curator access instructions](README-running-the-app.md#curator-access-for-the-local-demo) if you haven't done so on this computer.

## 1. Tab 1 — DynamoDB Local

From your extracted DynamoDB Local folder, run the JAR with the installed Java 25 executable. Calling it by its full path bypasses the older Java 8 entry on this computer's PATH. DynamoDB Local requires Java 17 or newer. If you're on a different computer, use its extracted folder and its Java 17+ executable.

~~~powershell
Set-Location 'C:\Users\Marta\Downloads\dynamodb_local_latest'
& 'C:\Program Files\Amazon Corretto\jdk25.0.2_10\bin\java.exe' '-Djava.library.path=./DynamoDBLocal_lib' -jar DynamoDBLocal.jar -sharedDb -port 8001
~~~

With these options, DynamoDB Local stores its data in `shared-local-instance.db` in the extracted folder. Start it from that same folder each time to pick up the same data.

## 2. Tab 2 — Museum API and photo storage

The API uses DynamoDB Local on port 8001 for exhibit data and the private S3 bucket for photos.

### Sign in to AWS before starting the API

If the API is already running in Tab 2, press **Ctrl+C** first. Run the sign-in command and complete the browser prompt using the account that owns the bucket.

~~~powershell
aws login --profile c306-museum
~~~

After sign-in succeeds, verify that the profile returns the expected AWS account.

~~~powershell
aws sts get-caller-identity --profile c306-museum --region ca-central-1
~~~

### Start the API

Run the entire block in the same Tab 2 after the AWS account check succeeds. When restarting the API, rerun all these lines so they overwrite any older settings in that tab. Copy the bucket name exactly as shown, with no asterisks or spaces inside the quotes.

~~~powershell
Set-Location 'C:\GitRepos\Sem6\comp306-digital-museum'
$env:Storage__Provider = 'DynamoDb'
$env:DynamoDb__ServiceUrl = 'http://localhost:8001'
$env:AWS_PROFILE = 'c306-museum'
$env:MuseumImages__Region = 'ca-central-1'
$env:MuseumImages__BucketName = 'c306-museum-app-demo-photos'
dotnet run --project .\DigitalMuseum.Api\DigitalMuseum.Api.csproj --launch-profile https
~~~

The API creates any missing `Exhibits`, `ExhibitItems`, and `Submissions` tables and seeds missing sample exhibits and items. Wait until the API reports that it is listening. The MVC web app calls it on `http://localhost:5101/`.

## 3. Tab 3 — Museum web app

~~~powershell
Set-Location 'C:\GitRepos\Sem6\comp306-digital-museum'
dotnet run --project .\DigitalMuseum.Web\DigitalMuseum.Web.csproj --launch-profile https
~~~

Open the [Museum Portal](https://localhost:7109). Port 8001 is the database endpoint used by the API.

## 4. Check the site before the demo

1. Open **Manage Exhibits** and make sure you can sign in as a curator.
2. Open **City at Night** in **Emerging Artists**. Upload one JPEG or PNG, then reopen the item in the visitor view to confirm the photo displays. This checks both upload and read access.
If you see **Login Token has expired**, stop the API in Tab 2, repeat the AWS sign-in and account check in Step 2, rerun the full **Start the API** block in Step 2, then try the upload again. Leave Tabs 1 and 3 running.

If S3 says **The specified bucket is not valid**, press **Ctrl+C** in Tab 2 and rerun the full **Start the API** block in Step 2. The bucket name must be exactly `c306-museum-app-demo-photos`. An AWS sign-in refresh keeps the bucket value already set in that tab. Leave Tabs 1 and 3 running and retry the upload once the API is listening.

If the site says **Image storage is not configured**, rerun the full **Start the API** block in Step 2. If S3 returns **Access Denied**, check that the profile can put and read objects under the bucket's `exhibit-images/` prefix. Replacing or removing photos also requires delete access.

## 5. Run the demo

1. Browse **Dinosaurs** and open an exhibit item.
2. Use the **Contributor Portal** to submit a new item to Dinosaurs. Save its reference number and look up its **Pending** status.
3. Sign in to **Curator Review** and approve the submission.
4. Look up the same reference number to show **Approved**, then reopen Dinosaurs to show the published item.

When you're finished, press Ctrl+C in tabs 3, 2, and 1, in that order.
