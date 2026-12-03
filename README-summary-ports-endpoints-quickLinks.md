# Summary of Local Ports, API Endpoints & Quick Links
Using this README to track this info, will update as things get added. 

## Local ports

| App | Launch option | Protocol | Port | Base address |
|---|---|---|---|---|
| API | Project | HTTPS | `7147` | https://localhost:7147 |
| API | Project | HTTP | `5101` | http://localhost:5101 |
| Web app | Project | HTTPS | `7109` | https://localhost:7109 |
| Web app | Project | HTTP | `5243` | http://localhost:5243 |
| API | IIS Express | HTTPS | `44397` | https://localhost:44397 |
| API | IIS Express | HTTP | `20222` | http://localhost:20222 |
| Web app | IIS Express | HTTPS | `44396` | https://localhost:44396 |
| Web app | IIS Express | HTTP | `29903` | http://localhost:29903 |

The `dotnet run` commands above use the **Project** ports. The web app's
`MuseumApi` client is configured to call http://localhost:5101/.
If you run the API through IIS Express, update that base address to
match the API's IIS Express address.

## API endpoints

#### Exhibits API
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

#### Submissions API
| Method | Path | What it does | Success response |
|---|---|---|---|
| `GET` | `/api/submissions` | List all submissions | `200 OK` |
| `GET` | `/api/submissions/{reference}` | Look up a submission's status by reference | `200 OK` |
| `POST` | `/api/submissions` | Create a submission with `Pending` status and generate a reference | `201 Created` |
| `PUT` | `/api/submissions/{reference}` | Replace the exhibit ID, title, and description while keeping the current status | `200 OK` |

- To test submission status, use the reference returned when you create a submission.

## Quick links

These links use the Project launch profiles.

| Page | HTTPS | HTTP | What you can do |
|---|---|---|---|
| API Swagger | https://localhost:7147/swagger | http://localhost:5101/swagger | Browse and test the API endpoints |
| Web app home | https://localhost:7109/ | http://localhost:5243/ | Open the web app |
| Manage exhibits | https://localhost:7109/CuratorExhibits | http://localhost:5243/CuratorExhibits | List exhibits and select one to view its details |
| Exhibit details (Dinosaurs) | https://localhost:7109/CuratorExhibits/Details/dinosaurs | http://localhost:5243/CuratorExhibits/Details/dinosaurs | View the Dinosaurs exhibit’s subject and description |
| Contributor Portal | https://localhost:7109/Contributor | http://localhost:5243/Contributor | Suggest an item or check a submission’s status |
| Privacy | https://localhost:7109/Home/Privacy | http://localhost:5243/Home/Privacy | Open the web app’s privacy page |

The Contributor Portal submits its form to `POST /Contributor/Submit`
and checks status through `GET /Contributor/CheckStatus?reference=...`.
It currently offers **Dinosaurs** as the exhibit choice.