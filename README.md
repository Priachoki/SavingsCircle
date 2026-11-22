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
| UC7| Treasurer | Create	 an invitation link; a user joins with it |
| UC8| Treasurer | Set the payout order |
| UC9| Treasurer | Start the group which creates the first round |
| UC10| Member | See the current round: who has paid, who owes, whose turn it is |
| UC11| Treasurer | Record a member's contribution |
| UC12| Treasurer | Correct or delete a contribution |
| UC13| Treasurer | Pay out the round to the recipient |
| UC14| Member | View my payment history and the group's summary |

### Acceptance criteria
| Use case | Given / When | Then |
|---|---|---|---|
| UC1 | The email is already registered | 409 Conflict |
| UC2 | Correct email and password | 200 OK with a JWT token |
| UC2 | Incorrect email or password | 401 Unauthorized |
| UC3 | Logged in, valid name and amount > 0 | 201 Created; the creator is the Treasurer |
| UC4 | No token sent | 401 Unauthorized |
| UC5 | A member (not a Treasurer) tries to update | 403 Forbidden |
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