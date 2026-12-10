# Digital Museum

An exhibit management and contributor portal built with ASP.NET Core. Visitors explore collections in History, Biology, and Art. Contributors propose new items, and curators decide what gets published.

Built by Group 3 for **COMP 306 — API Engineering and Cloud Computing**.

![Digital Museum home page with links to browse exhibits, contribute an item, and manage the collection](docs/screenshots/home.png)

## What you can do

- **Visitors** browse exhibits and open individual artifacts, artworks, and specimens.
- **Contributors** propose an item for an existing exhibit and use a reference number to check its status.
- **Curators** sign in to manage exhibits and items, upload photos, and approve or reject submissions.

When a curator approves a submission, the API creates an item in the selected exhibit and marks the original submission **Approved**. The contributor can check the decision with the same reference number.

## From submission to publication

**Submit an item.** The Contributor Portal creates a pending proposal and returns a tracking reference.

![Praying Mantis proposal in the Contributor Portal with a Pending confirmation](docs/screenshots/submission-pending.png)

**Review the proposal.** A curator can approve or reject it.

![Curator Review showing the pending Praying Mantis proposal with Approve and Reject buttons](docs/screenshots/curator-review.png)

**Check the decision.** The contributor sees the approved status using the original reference.

![Submission status lookup showing Approved](docs/screenshots/submission-approved.png)

**View the published item.** The approved specimen appears in the Insects exhibit.

![Published Praying Mantis exhibit item with a specimen photo](docs/screenshots/published-item.png)

## Architecture

The MVC website renders the pages and calls the REST API through `HttpClient`. The API handles validation and publishing, then uses repositories to store and retrieve records. DTOs define the API's request and response shapes, and AutoMapper maps between DTOs and data models.

```mermaid
flowchart TB
    subgraph Demo["Local demo"]
        direction LR
        Web["Museum website<br/>ASP.NET Core MVC"] -->|"HTTP on localhost"| LocalApi["ASP.NET Core API"]
        LocalApi --> LocalDb["DynamoDB Local<br/>Museum records"]
        LocalApi --> LocalPhotos["Amazon S3<br/>Exhibit photos"]
    end
```
```mermaid
flowchart TB
    subgraph Cloud["Cloud deployment"]
        direction LR
        Client["External API client"] -->|"API key"| Apigee["Google Apigee<br/>Verifies the key"]
        Apigee --> CloudApi["ASP.NET Core API<br/>ECS Fargate"]
        CloudApi --> CloudDb["Amazon DynamoDB<br/>Museum records"]
        CloudApi --> CloudPhotos["Amazon S3<br/>Exhibit photos"]
        Registry["Amazon ECR"] -. "Docker image at startup" .-> CloudApi
    end
```

- **Local demo.** The MVC website and API run on the same computer. DynamoDB Local provides persistent storage, and the API can use in-memory repositories for a quick start. We used an S3 bucket for photo storage as we did not have time to adapt the image-related code for a local demo.
- **Cloud deployment.** We packaged the same API code as a Docker image, pushed it to ECR, and ran it in one standalone ECS Fargate task. Apigee verified external API keys before forwarding requests to the task. We verified `401 Unauthorized` without a key and `200 OK` with a valid key.
- **Photo storage.** A private S3 bucket holds the image files. DynamoDB stores the object key on the exhibit item, and the API generates a temporary signed URL for the browser to load the photo.

## Assignment overview

| COMP 306 requirement | How Digital Museum meets it |
| --- | --- |
| Build and test a REST API | Three controllers support six core actions each for exhibits, exhibit items, and submissions. The exhibit item controller also supports image upload and removal. The API uses repositories, DTOs, and AutoMapper. |
| Store data in AWS | DynamoDB stores exhibits, exhibit items, and submissions. The seed includes six exhibits and twelve exhibit items. A private S3 bucket stores photos. |
| Build a client that consumes the API | The MVC website calls the API with `HttpClient`. The screenshots above show a proposal going from **Pending** to **Approved** and appearing in the public exhibit. |
| Containerize and deploy the API | We pushed the Docker image to Amazon ECR and ran it as one standalone ECS Fargate task. |
| Manage external access with Apigee | We set up a proxy, an API product, three developers, a registered app, and a developer portal. The same proxy request returned `401 Unauthorized` without a key and `200 OK` with a valid key. |

### Swagger testing

We used Swagger UI to exercise the API. The endpoint overview shows the routes by controller. The approval example shows the request and its response.

![Swagger UI showing the Exhibits, ExhibitItems, and Submissions endpoints](docs/screenshots/swagger-endpoints.png)

![Swagger UI showing a PATCH submission approval request and its successful response](docs/screenshots/swagger-submission-patch.png)

The assignment report contains the cloud deployment and Apigee test evidence. See [the ports and endpoints guide](README-summary-ports-endpoints-quickLinks.md#api-endpoints) for the full route reference.

## API and data model

| Resource | API route | DynamoDB key |
| --- | --- | --- |
| Exhibits | `/api/exhibits` | `Id` |
| Exhibit items | `/api/exhibits/{exhibitId}/items` | `ExhibitId` and `Id` |
| Submissions | `/api/submissions` | `Reference` |

Each resource supports listing, fetching a single record, creating with `POST`, replacing with `PUT`, updating selected fields with `PATCH`, and deleting. The exhibit item API also supports uploading and removing JPEG or PNG images. DynamoDB mode seeds six exhibits and twelve exhibit items.

| Project | Responsibility |
| --- | --- |
| [`DigitalMuseum.Web`](DigitalMuseum.Web/) | ASP.NET Core MVC pages, curator sign-in, and HTTP calls to the API |
| [`DigitalMuseum.Api`](DigitalMuseum.Api/) | REST controllers, DTOs, mapping, Swagger, and S3 integration |
| [`DigitalMuseum.Data`](DigitalMuseum.Data/) | Data models, in-memory and DynamoDB storage, and the submission approval workflow |

## Run locally

See [Running the App](README-running-the-app.md) for the quick start, DynamoDB Local configuration, and curator sign-in. See [API endpoints and image setup](README-summary-ports-endpoints-quickLinks.md) for routes and S3 configuration.
