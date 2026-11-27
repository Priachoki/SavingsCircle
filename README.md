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
| UC7| Treasurer | Create an invitation link; a user joins with it |
| UC8| Treasurer | Set the payout order |
| UC9| Treasurer | Start the group which creates the first round |
| UC10| Member | See the current round: who has paid, who owes, whose turn it is |
| UC11| Treasurer | Record a member's contribution |
| UC12| Treasurer | Correct or delete a contribution |
| UC13| Treasurer | Pay out the round to the recipient |
| UC14| Member | View my payment history and the group's summary |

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
| UC7 | The link is expired, revoked or used up | 410 Gone |
| UC9 | The group has fewer than 2 members | 400 Bad Request |
| UC10 | A user who isn't in the group asks | 403 Forbidden |
| UC11 | The member already paid this round | 409 Conflict |
| UC11 | The amount isn't the group's contribution amount | 400 Bad Request |
| UC11 | The round is already paid out | 409 Conflict |
| UC13 | Someone still owes money this round | 409 Conflict and the list of who owes |
| UC13 | Everyone has paid | 200 OK; the round becomes PaidOut and the next round starts |
| UC13 | It was the last round | The group becomes Completed |

### Round states (State pattern)
`Collecting` -> (everyone has paid) -> `ReadyForPayout` -> (Treasurer pays out) -> `PaidOut`. Then the next round starts as `Collecting`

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
| POST | `/api/groups/{id}/invitations` | Treasurer | UC7 |
| GET | `/api/invitations/{token}` | Visitor | UC7 |
| POST | `/api/invitations/{token}/accept` | Member | UC7 |
| DELETE | `/api/invitations/{id}` | Treasurer | UC7 |
| GET | `/api/groups/{id}/rounds` | Member of group | UC10 |
| GET | `/api/groups/{id}/rounds/current` | Member of group | UC10 |
| POST | `/api/rounds/{id}/contributions` | Treasurer | UC11 |
| PUT | `/api/contributions/{id}` | Treasurer | UC12 |
| DELETE | `/api/contributions/{id}` | Treasurer | UC12 |
| POST | `/api/rounds/{id}/payout` | Treasurer | UC13 |
| GET | `/api/groups/{id}/summary` | Member of group | UC14 |
| GET | `/api/me/contributions` | Member | UC14 |

### Architecture
The API is split into layers, and each layer has one job:

- **Controllers** – receive requests and send back responses
- **Services** – the rules (e.g. a member can't pay twice in the same round)
- **Repositories** – the only part that talks to the database
- **Database** – SQL Server, set up with Entity Framework (Code-First)

The API sends and receives **DTOs**, so the client never sees the database tables directly.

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
- **College Friends** (€20 weekly) hasn't started yet.