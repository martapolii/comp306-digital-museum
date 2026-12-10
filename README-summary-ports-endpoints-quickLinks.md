# Digital Museum Ports, API Endpoints, and Quick Links (Working List)
For setup and run commands, see [Running the app](README-running-the-app.md).

## Local ports

| App | Launch profile | Protocol | Port | Base address |
|---|---|---|---|---|
| API | Project | HTTPS | `7147` | <https://localhost:7147> |
| API | Project | HTTP | `5101` | <http://localhost:5101> |
| Web app | Project | HTTPS | `7109` | <https://localhost:7109> |
| Web app | Project | HTTP | `5243` | <http://localhost:5243> |
| API | IIS Express | HTTPS | `44397` | <https://localhost:44397> |
| API | IIS Express | HTTP | `20222` | <http://localhost:20222> |
| Web app | IIS Express | HTTPS | `44396` | <https://localhost:44396> |
| Web app | IIS Express | HTTP | `29903` | <http://localhost:29903> |

The `dotnet run` commands in [Running the app](README-running-the-app.md)
use the **Project** ports. The web app's `MuseumApi` client calls `http://localhost:5101/`.
If you run the API through IIS Express, update that base address to
match the API's IIS Express address.

The containerized API listens on HTTP port `8080` inside the Docker container and its ECS Fargate task.

## API endpoints

#### Exhibits 
| Method | Path | What it does | Success response |
|---|---|---|---|
| `GET` | `/api/exhibits` | List all exhibits | `200 OK` |
| `GET` | `/api/exhibits/{id}` | Get one exhibit by ID | `200 OK` |
| `POST` | `/api/exhibits` | Create an exhibit | `201 Created` |
| `PUT` | `/api/exhibits/{id}` | Replace all editable fields on an exhibit | `204 No Content` |
| `PATCH` | `/api/exhibits/{id}` | Update one or more exhibit fields | `204 No Content` |
| `DELETE` | `/api/exhibits/{id}` | Delete an exhibit | `204 No Content` |
- Use `dinosaurs` to test the seeded exhibit. 
- To test deletion, create a temporary exhibit with POST and use its generated ID.

#### Exhibit items
| Method | Path | What it does | Success response |
|---|---|---|---|
| `GET` | `/api/exhibits/{exhibitId}/items` | List the items in an exhibit | `200 OK` |
| `GET` | `/api/exhibits/{exhibitId}/items/{id}` | Get one item in an exhibit by ID | `200 OK` |
| `POST` | `/api/exhibits/{exhibitId}/items` | Create an item in an existing exhibit | `201 Created` |
| `PUT` | `/api/exhibits/{exhibitId}/items/{id}` | Replace all editable fields on an item (it stays in its exhibit) | `204 No Content` |
| `PATCH` | `/api/exhibits/{exhibitId}/items/{id}` | Update one or more item fields | `204 No Content` |
| `DELETE` | `/api/exhibits/{exhibitId}/items/{id}` | Delete an item | `204 No Content` |
| `POST` | `/api/exhibits/{exhibitId}/items/{id}/image` | Upload and attach an image to an item | `204 No Content` |
| `DELETE` | `/api/exhibits/{exhibitId}/items/{id}/image` | Remove the image association from an item | `204 No Content` |
- Use `trex-skull` in the `dinosaurs` exhibit to test the seeded item.
- An item ID used under a different exhibit returns `404 Not Found`.


To test image upload in local Swagger, use `POST /api/exhibits/dinosaurs/items/trex-skull/image`. Send `multipart/form-data` with a nonempty `.jpg`, `.jpeg`, or `.png` file in the `file` field. Set `MuseumImages__BucketName` and `MuseumImages__Region` in the API environment and run it with AWS credentials that can upload to the bucket.

The API returns `400 Bad Request` for an invalid file, `404 Not Found` for an item missing from the specified exhibit, `503 Service Unavailable` if the bucket name is missing, and `502 Bad Gateway` if the S3 upload fails. The API route currently accepts direct requests without a curator session.

#### Submissions 
| Method | Path | What it does | Success response |
|---|---|---|---|
| `GET` | `/api/submissions` | List all submissions | `200 OK` |
| `GET` | `/api/submissions/{reference}` | Look up a submission's status by reference | `200 OK` |
| `POST` | `/api/submissions` | Create a submission with `Pending` status and generate a reference | `201 Created` |
| `PUT` | `/api/submissions/{reference}` | Replace the exhibit ID, title, and description while keeping the current status | `200 OK` |
| `PATCH` | `/api/submissions/{reference}` | Approve and publish a new exhibit item, or reject the proposal | `200 OK` |
| `DELETE` | `/api/submissions/{reference}` | Delete a submission by reference | `204 No Content` |

- Use the reference returned by `POST /api/submissions` to look up, update, or delete the submission.
- To test `PATCH`, create a pending submission and send `{"status":"Approved"}` or `{"status":"Rejected"}` with its reference. Approval creates an item in the selected exhibit and marks the submission `Approved`. Rejection marks it `Rejected`.
- In-memory storage resets when the API restarts. Records stored in AWS DynamoDB persist across API restarts.

## Curator Web routes

| Method | Path | What it does |
|---|---|---|
| `GET` | `/CuratorAccount/Login` | Show the sign-in form. An optional `returnUrl` can take the curator back to a local page after sign-in. |
| `POST` | `/CuratorAccount/Login` | Check the configured credentials and set the session cookie on success. |
| `POST` | `/CuratorAccount/Logout` | Clear the signed-in curator's cookie and redirect to the home page. |

Use the Web forms for sign-in and sign-out. Both POST actions require an antiforgery token. See [curator setup for the local demo](README-running-the-app.md#curator-access-for-the-local-demo).

## Quick links

These links use the **Project** launch profiles. Replace `dinosaurs` with the
exhibit ID and `trex-skull` with the item ID you want to open.

| Page | HTTPS | HTTP | What you can do |
|---|---|---|---|
| API Swagger | <https://localhost:7147/swagger> | <http://localhost:5101/swagger> | Browse and test the API endpoints |
| Web app home | <https://localhost:7109/> | <http://localhost:5243/> | Open the web app |
| Browse exhibits | <https://localhost:7109/Visitor> | <http://localhost:5243/Visitor> | Explore exhibits by subject |
| Public exhibit | <https://localhost:7109/Visitor/Exhibit/dinosaurs> | <http://localhost:5243/Visitor/Exhibit/dinosaurs> | View the Dinosaurs exhibit and its items |
| Public exhibit item | <https://localhost:7109/Visitor/Item/trex-skull?exhibitId=dinosaurs> | <http://localhost:5243/Visitor/Item/trex-skull?exhibitId=dinosaurs> | View an item and its photo, when available |
| Curator sign-in | <https://localhost:7109/CuratorAccount/Login> | <http://localhost:5243/CuratorAccount/Login> | Sign in to manage exhibits and review submissions |
| Manage exhibits | <https://localhost:7109/CuratorExhibits> | <http://localhost:5243/CuratorExhibits> | List exhibits and open their details |
| Exhibit details | <https://localhost:7109/CuratorExhibits/Details/dinosaurs> | <http://localhost:5243/CuratorExhibits/Details/dinosaurs> | View the exhibit's name, subject, and description |
| Create exhibit | <https://localhost:7109/CuratorExhibits/Create> | <http://localhost:5243/CuratorExhibits/Create> | Add an exhibit using POST |
| Edit exhibit | <https://localhost:7109/CuratorExhibits/Edit/dinosaurs> | <http://localhost:5243/CuratorExhibits/Edit/dinosaurs> | Edit the prefilled form and save all fields using PUT |
| Quick Edit | <https://localhost:7109/CuratorExhibits/QuickEdit/dinosaurs> | <http://localhost:5243/CuratorExhibits/QuickEdit/dinosaurs> | Update selected fields using PATCH. Gray placeholders show current values. |
| Delete confirmation | <https://localhost:7109/CuratorExhibits/Delete/dinosaurs> | <http://localhost:5243/CuratorExhibits/Delete/dinosaurs> | Open the confirmation page. Confirming calls DELETE. |
| Manage items | <https://localhost:7109/CuratorExhibitItems?exhibitId=dinosaurs> | <http://localhost:5243/CuratorExhibitItems?exhibitId=dinosaurs> | List an exhibit's items (also reached from Manage items on the exhibit details page) |
| Item details | <https://localhost:7109/CuratorExhibitItems/Details/trex-skull?exhibitId=dinosaurs> | <http://localhost:5243/CuratorExhibitItems/Details/trex-skull?exhibitId=dinosaurs> | View an item's title and description |
| Create item | <https://localhost:7109/CuratorExhibitItems/Create?exhibitId=dinosaurs> | <http://localhost:5243/CuratorExhibitItems/Create?exhibitId=dinosaurs> | Add an item to the exhibit using POST |
| Edit item | <https://localhost:7109/CuratorExhibitItems/Edit/trex-skull?exhibitId=dinosaurs> | <http://localhost:5243/CuratorExhibitItems/Edit/trex-skull?exhibitId=dinosaurs> | Edit the title and description, or upload, replace, or remove the image |
| Quick Edit item | <https://localhost:7109/CuratorExhibitItems/QuickEdit/trex-skull?exhibitId=dinosaurs> | <http://localhost:5243/CuratorExhibitItems/QuickEdit/trex-skull?exhibitId=dinosaurs> | Update selected fields using PATCH. Gray placeholders show current values. |
| Delete item confirmation | <https://localhost:7109/CuratorExhibitItems/Delete/trex-skull?exhibitId=dinosaurs> | <http://localhost:5243/CuratorExhibitItems/Delete/trex-skull?exhibitId=dinosaurs> | Open the confirmation page. Confirming calls DELETE. |
| Contributor Portal | <https://localhost:7109/Contributor> | <http://localhost:5243/Contributor> | Select an existing exhibit, submit a proposed item, or check a submission's status |
| Curator Review | <https://localhost:7109/CuratorSubmissions> | <http://localhost:5243/CuratorSubmissions> | List, approve, reject, edit, or delete submissions |
| Privacy | <https://localhost:7109/Home/Privacy> | <http://localhost:5243/Home/Privacy> | Open the web app's privacy page |

The Contributor Portal loads its exhibit choices from `GET /api/exhibits`.
It submits the form through `POST /Contributor/Submit` and checks status
through `GET /Contributor/CheckStatus?reference=...`.

On the Curator Review page, the browser posts approval or rejection to
`/CuratorSubmissions/Review`, edits to `/CuratorSubmissions/Edit`, and
deletes to `/CuratorSubmissions/Delete`. The web app calls the submission
API using `PATCH`, `PUT`, and `DELETE`, respectively.