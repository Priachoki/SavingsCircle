# Savings Circle API
An API for a group savings club (known as a *rotating savings group*). Members pay in the same amount every round (weekly or monthly), and each round one member gets the full pot, taking turns. The API tracks who has paid, who still owes, and whose turn is next.

- **Live API (Azure):** https://savingscircle-api.kindisland-20b9d44c.francecentral.azurecontainerapps.io
- **API docs (Scalar):** https://savingscircle-api.kindisland-20b9d44c.francecentral.azurecontainerapps.io/scalar

The Azure database is on the free tier and sleeps when it isn't used, so the first request can take 30–60 seconds.

## Technologies
- ASP.NET Core Web API (.NET 10), controllers
- Entity Framework Core 10 (Code-First, migrations, SQL Server)
- JWT authentication
- OpenAPI + Scalar for the docs page
- xUnit + EF Core InMemory for unit tests
- Postman for use-case testing
- Azure Container Apps + Azure SQL Database for deployment
- Blazor WebAssembly for the client

## Design (Design-First)

### Actors
- **Visitor** - not logged in. Can register, log in and preview an invitation.
- **Member** - logged in user who belongs to a group.
- **Treasurer** - the member who created the group and manages it.

### Use cases
| ID | Actor | Use case |
|---|---|---|
| UC1| Visitor | Register an account |
| UC2| Visitor | Log in and receive a token |
| UC3| Member | Create a group (I become the treasurer) |
| UC4| Member | View the groups I belong to |
| UC5| Treasurer | Update or delete a group before it starts |
| UC6| Treasurer | Add a member by email, or remove a member |
| UC7| Treasurer | Invite people to the group (split into UC15–UC20 below) |
| UC8| Treasurer | Set the payout order |
| UC9| Treasurer | Start the group which creates the first round |
| UC10| Member | See the current round: who has paid, who owes, whose turn it is |
| UC11| Treasurer | Record a member's contribution |
| UC12| Treasurer | Correct or delete a contribution |
| UC13| Treasurer | Pay out the round to the recipient |
| UC14| Member | View my payment history and the group's summary |
| UC15| Treasurer | Create an invitation: a **shared link** anyone can use, or a **personal invite** for one email |
| UC16| Treasurer | See all invitations for my group |
| UC17| Treasurer | Cancel (revoke) an invitation |
| UC18| Visitor | Preview an invitation to see which group it is for |
| UC19| Member | Join a group with an invitation |
| UC20| Member | See the personal invitations sent to me |

UC7 was planned in the first design as one use case. When I built it, I split it into UC15–UC20 and added **personal invites**, because a savings group involves money and trust, so the treasurer should be able to control exactly who joins.


### Acceptance criteria
| Use case | Given / When | Then |
|---|---|---|
| UC1 | The email is already registered | 409 Conflict |
| UC2 | Correct email and password | 200 OK with a JWT token |
| UC2 | Incorrect email or password | 401 Unauthorized |
| UC3 | Logged in, valid name and amount > 0 | 201 Created; the creator is the Treasurer |
| UC4 | No token sent | 401 Unauthorized |
| UC5 | A member (not a Treasurer) tries to update | 403 Forbidden |
| UC5 | The group has already started | 409 Conflict |
| UC6 | The user is already in the group | 409 Conflict |
| UC9 | The group has fewer than 2 members | 400 Bad Request |
| UC10 | A user who isn't in the group asks | 403 Forbidden |
| UC11 | The member already paid this round | 409 Conflict |
| UC11 | The amount isn't the group's contribution amount | 400 Bad Request |
| UC11 | The round is already paid out | 409 Conflict |
| UC13 | Someone still owes money this round | 409 Conflict and the list of who owes |
| UC13 | Everyone has paid | 200 OK; the round becomes PaidOut and the next round starts |
| UC13 | It was the last round | The group becomes Completed |
| UC15 | Someone who isn't the treasurer tries | 403 Forbidden |
| UC15 | The group has already started | 409 Conflict |
| UC15 | Personal invite for someone already in the group | 409 Conflict |
| UC15 | Personal invite | 201 Created; it can only be used once |
| UC17 | The treasurer revokes an invite | 204 No Content; the invite stops working |
| UC18 | The token doesn't exist | 404 Not Found |
| UC19 | The invite is expired, revoked or used up | 410 Gone |
| UC19 | A personal invite is used by someone else | 403 Forbidden |
| UC19 | The user is already in the group | 409 Conflict |
| UC19 | Valid invite | 200 OK; the user joins as a Member |
| UC20 | Logged in | 200 OK with only my own, still-valid personal invites |

### Round states (State pattern)
`Collecting` -> (everyone has paid) -> `ReadyForPayout` -> (Treasurer pays out) -> `PaidOut`. Then the next round starts as `Collecting`

Each state is its own class (`CollectingState`, `ReadyForPayoutState`, `PaidOutState`) behind the `IRoundState` interface, and `RoundStateFactory` picks the right one. The services ask the state what is allowed instead of using lots of `if` statements.

### Database design
```mermaid
erDiagram
	USER ||--o{ MEMBERSHIP: "joins groups through"
	SAVINGS_GROUP ||--o{ MEMBERSHIP: "has members"
	SAVINGS_GROUP ||--o{ ROUND: "has"
	MEMBERSHIP ||--o{ ROUND: "receives pot in"
	ROUND ||--o{ CONTRIBUTION: "collects"
	MEMBERSHIP ||--o{ CONTRIBUTION: "pays"
	SAVINGS_GROUP ||--o{ INVITATION: "has"
	USER ||--o{ INVITATION: "creates"

	USER {
		int Id PK
		string FullName
		string Email "unique"
		string PhoneNumber
		string PasswordHash
		datetime CreatedAt
	}
	SAVINGS_GROUP {
		int Id PK
		string Name
		decimal ContributionAmount
		string Currency
		string Frequency "Weekly or Monthly"
		date StartDate
		string Status "Open, Active, Completed"
	}
	MEMBERSHIP {
		int Id PK
		int UserId FK
		int GroupId FK
		string Role "Treasurer or Member"
		int PayoutPosition
		datetime JoinedAt
	}
	ROUND {
		int Id PK
		int GroupId FK
		int RoundNumber
		int RecipientMembershipId FK
		date DueDate
		string State "Collecting, ReadyForPayout, PaidOut"
		datetime PaidOutAt
	}
	CONTRIBUTION {
		int Id PK
		int RoundId FK
		int MembershipId FK
		decimal Amount
		datetime PaidAt
	}
	INVITATION {
		int Id PK
		int GroupId FK
		int CreatedByUserId FK
		string Token "unique"
		string InvitedEmail "empty = shared link"
		datetime ExpiresAt
		int MaxUses
		int TimesUsed
		bool IsRevoked
	}
```
Users and Groups are **many-to-many** through Memberships, which also stores the role and payout position. Rules kept by the database:
- One membership per user per group (unique UserId + GroupId)
- One contribution per member per round (unique RoundId + MembershipId)
- Round numbers are unique within a group.
- Invitation tokens are unique

### Endpoints
| Method | Route | Who | Use case |
|---|---|---|---|
| POST | `/api/auth/register` | Visitor | UC1 |
| POST | `/api/auth/login` | Visitor | UC2 |
| GET | `/api/groups` | Member | UC4 |
| POST | `/api/groups` | Member | UC3 |
| GET | `/api/groups/{id}` | Member of group | UC4 |
| PUT | `/api/groups/{id}` | Treasurer | UC5 |
| DELETE | `/api/groups/{id}` | Treasurer | UC5 |
| POST | `/api/groups/{id}/members` | Treasurer | UC6 |
| DELETE | `/api/groups/{id}/members/{membershipId}` | Treasurer | UC6 |
| PUT | `/api/groups/{id}/payout-order` | Treasurer | UC8 |
| POST | `/api/groups/{id}/start` | Treasurer | UC9 |
| POST | `/api/groups/{id}/invitations` | Treasurer | UC15 |
| GET | `/api/groups/{id}/invitations` | Treasurer | UC16 |
| DELETE | `/api/invitations/{id}` | Treasurer | UC17 |
| GET | `/api/invitations/{token}` | Visitor | UC18 |
| POST | `/api/invitations/{token}/accept` | Member | UC19 |
| GET | `/api/me/invitations` | Member | UC20 |
| GET | `/api/groups/{id}/rounds` | Member of group | UC10 |
| GET | `/api/groups/{id}/rounds/current` | Member of group | UC10 |
| POST | `/api/rounds/{id}/contributions` | Treasurer | UC11 |
| PUT | `/api/contributions/{id}` | Treasurer | UC12 |
| DELETE | `/api/contributions/{id}` | Treasurer | UC12 |
| POST | `/api/rounds/{id}/payout` | Treasurer | UC13 |
| GET | `/api/groups/{id}/summary` | Member of group | UC14 |
| GET | `/api/me/contributions` | Member | UC14 |
| GET | `/scalar` | Anyone | API docs page |

### Architecture
The API is split into layers, and each layer has one job:

- **Controllers** – receive requests and send back responses
- **Services** – the rules (e.g. a member can't pay twice in the same round)
- **Repositories** – the only part that talks to the database
- **Database** – SQL Server, set up with Entity Framework (Code-First)

The API sends and receives **DTOs**, so the client never sees the database tables directly.

Other things used:
- **Interfaces + dependency injection** for every service and repository (Dependency Inversion)
- **Generic repository** (`Repository<T>`) for shared database code, with a specific repository per entity for its own queries. The DbContext works as the **unit of work**: one `SaveChanges` saves everything together
- **Global exception handler** (`IExceptionHandler`): services throw exceptions like `NotFoundException` or `GoneException`, and one place turns them into the right status code with a standard **ProblemDetails** JSON body
- **Options pattern** for the JWT settings

## Sample data
When the API starts, it creates the database (if needed) and adds sample data:

| Name | Email | Role |
|---|---|---|
| Amina Otieno | amina@example.com | Treasurer of *Family Savings* |
| Wanjiru Kamau | wanjiru@example.com | Member |
| Sean Murphy | sean@example.com | Member (also in *College Friends*) |
| Aoife Byrne | aoife@example.com | Treasurer of *College Friends* |

All sample users have the password **`Password123!`**

- **Family Savings** (€50 monthly) is active and on round 3. Amina and Wanjiru have paid; Sean and Aoife still owe.
- **College Friends** (€20 weekly) hasn't started yet. It has a shared invitation link with the token `Xk9fQ2mLp7RtW4vB`.

## How to run it locally
1. Clone the repository and open `SavingsCircle.sln` in Visual Studio.
2. Add a JWT key to **User Secrets** (right-click `SavingsCircle.API` → **Manage User Secrets**). It must be at least 32 characters:
   ```json
   { "Jwt:Key": "put-any-long-random-text-here-at-least-32-characters" }
   ```
3. The connection string in `appsettings.json` points to LocalDB. You don't need to run any commands: the API applies the migrations and adds the sample data when it starts.
4. Run with **Ctrl+F5** and open **https://localhost:7004/scalar** to see the docs.

## Testing

### Postman
The `postman` folder has:
- `SavingsCircle.postman_collection.json` - the tests, in use-case order (UC1–UC20)
- `Local.postman_environment.json` and `Azure.postman_environment.json` - pick one to run the same tests locally or against Azure

Import all three into Postman, pick an environment, then **Run collection**. The scripts log in, save the token and IDs into variables, and check the status codes from the acceptance criteria. The invitation tests register their own new users each run (joiner, stranger, invitee), so they can be run again and again.

### Unit tests (xUnit)
The `SavingsCircle.Tests` project tests the business rules with an in-memory database:
- `RoundStateTests` - what each round state allows
- `ContributionServiceTests` - paying, paying twice, wrong amount
- `RoundServiceTests` - paying out, the next round, the last round
- `MemberServiceTests` - adding members and starting a group
- `InvitationServiceTests` - joining with a link, expired/revoked/used-up links (410), wrong person (403), already a member (409), personal invites are single use

Run them from **Test Explorer** → **Run All**, or with `dotnet test`.

## Blazor client
`SavingsCircle.Client` is a small **Blazor WebAssembly** app that uses the API, to show it working with a real client and not only Postman. It runs in the browser and only talks to the API over HTTP with the JWT token, so the client and the service stay separate.

| Page | Address | What it does |
|---|---|---|
| Log in | `/` | Log in, or create an account (UC1, UC2) |
| My groups | `/groups` | My groups, a form to create a new group, and any personal invites waiting for me (UC3, UC4, UC20) |
| Group | `/groups/{id}` | The current round: who receives the pot, who has paid and who owes. The treasurer can record payments and pay out. Before the group starts, the treasurer can add or remove members, create shared links or personal invites, revoke them, start the group, or delete it. Shows a summary once it has started (UC5, UC6, UC9–UC11, UC13–UC17) |
| Join | `/join/{token}` | Opens an invitation link, shows the group, and joins it after logging in (UC18, UC19) |

All API calls go through one class, `ApiClient`, which adds the token and turns the API's ProblemDetails errors into readable messages.

**How to run it:** set `ApiBaseUrl` in `SavingsCircle.Client/wwwroot/appsettings.json` (the Azure URL, or `https://localhost:7004/` for a local API), then run the Client project. The API allows the client through **CORS** (any `localhost` origin).

Try an invitation: log out, open `/join/Xk9fQ2mLp7RtW4vB`, log in as `wanjiru@example.com` and press **Join**.


## Deployment (Azure)
- **API:** Azure Container Apps (France Central), published from Visual Studio as a container through Azure Container Registry
- **Database:** Azure SQL Database (free offer, serverless)
- **Secrets:** the database connection string and JWT key are stored as **Container App secrets** and passed in as environment variables (`ConnectionStrings__DefaultConnection`, `Jwt__Key`), so no passwords are in the code or on GitHub

Problems I ran into and how I fixed them:
| Problem | Fix |
|---|---|
| Azure for Students only allows certain regions | Used France Central |
| App Service had a quota of 0 in every region, and the quota request was rejected | Deployed to **Azure Container Apps** instead, which has its own quota |
| The API crashed on start: login failed | The password in the connection string still had `{ }` around it |
| The free database sleeps, so the first connection fails | `EnableRetryOnFailure()` in EF Core retries until it wakes up |
| My laptop was blocked by the SQL firewall | Added a firewall rule for my IP range |
| Container running but "replicas not ready" | The health probes were checking port 80 from the sample image; .NET containers listen on 8080 |
| Visual Studio uploads the image but can't update the app | After publishing, I pick the new image tag in the portal and save it as a new revision |

## Research and extras
| Extra | What and why |
|---|---|
| **Invitation links** (my lecturer's suggestion) | Shared links (like a WhatsApp group link) with an expiry, use limit and revoke, plus **personal invites** that only the invited email can use, once. Tokens come from `RandomNumberGenerator`, so they can't be guessed. Expired or cancelled links return **410 Gone** ("it existed but it's finished") instead of 404. |
| **State pattern** for rounds | From the patterns in class. Each round state decides what is allowed, so the rules are in one place for each state. |
| **Per-group roles** | You can be the treasurer of one group and a normal member of another, so the role is stored on the membership, not the user. |
| **Azure Container Apps** | Not covered in class. I researched it when App Service was blocked on my student subscription: containers, registries, secrets and health probes. |
| **Scalar API docs** | An interactive docs page generated from the code with OpenAPI, so it always matches the API. |
| **ProblemDetails errors** | Every error has the same JSON shape (RFC 9457), with a title, status and a clear message. |
| **Connection resiliency** | EF Core retries when the Azure database is waking up. |
| **Blazor client** | A small web app that uses my API, so it can be tried with buttons and pages instead of Postman. |

**Possible future improvements:** sending invitations by email (e.g. with SendGrid), editing the payout order and correcting payments in the client, and an EF Core concurrency token so two people can't use the last place on a link at exactly the same time.


## References
- Microsoft Learn - Create web APIs with ASP.NET Core: https://learn.microsoft.com/aspnet/core/web-api/
- Microsoft Learn - Entity Framework Core: https://learn.microsoft.com/ef/core/
- Microsoft Learn - Connection resiliency (EF Core): https://learn.microsoft.com/ef/core/miscellaneous/connection-resiliency
- Microsoft Learn - JWT bearer authentication: https://learn.microsoft.com/aspnet/core/security/authentication/configure-jwt-bearer-authentication
- Microsoft Learn - Safe storage of app secrets (User Secrets): https://learn.microsoft.com/aspnet/core/security/app-secrets
- Microsoft Learn - Options pattern: https://learn.microsoft.com/aspnet/core/fundamentals/configuration/options
- Microsoft Learn - Handle errors in ASP.NET Core (IExceptionHandler): https://learn.microsoft.com/aspnet/core/fundamentals/error-handling
- Microsoft Learn - OpenAPI in ASP.NET Core: https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview
- Microsoft Learn - RandomNumberGenerator: https://learn.microsoft.com/dotnet/api/system.security.cryptography.randomnumbergenerator
- Microsoft Learn - Testing with EF Core: https://learn.microsoft.com/ef/core/testing/
- Microsoft Learn - Azure Container Apps overview: https://learn.microsoft.com/azure/container-apps/overview
- Microsoft Learn - Manage secrets in Azure Container Apps: https://learn.microsoft.com/azure/container-apps/manage-secrets
- Microsoft Learn - Health probes in Azure Container Apps: https://learn.microsoft.com/azure/container-apps/health-probes
- Microsoft Learn - Azure SQL Database free offer: https://learn.microsoft.com/azure/azure-sql/database/free-offer
- Microsoft Learn - Containerize a .NET app with dotnet publish: https://learn.microsoft.com/dotnet/core/containers/sdk-publish
- RFC 9457 - Problem Details for HTTP APIs: https://www.rfc-editor.org/rfc/rfc9457
- RFC 9110 - HTTP Semantics (status codes): https://www.rfc-editor.org/rfc/rfc9110
- MDN - 410 Gone: https://developer.mozilla.org/en-US/docs/Web/HTTP/Status/410
- Refactoring Guru - State pattern: https://refactoring.guru/design-patterns/state
- Scalar: https://github.com/scalar/scalar
- xUnit: https://xunit.net/
- Postman - Write test scripts: https://learning.postman.com/docs/tests-and-scripts/write-scripts/test-scripts/
- Wikipedia - Rotating savings and credit association: https://en.wikipedia.org/wiki/Rotating_savings_and_credit_association
- Class notes and lab examples (SOA module, DkIT)