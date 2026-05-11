In SignalR, groups are named collections of connections used to broadcast messages to a specific 
subset of connected clients. They are a powerful way to organize users, such as by chat room, 
team, or interest (e.g., a specific stock ticker).

Key Characteristics

Dynamic Creation: You don't need to manually create or delete groups. A group is automatically created when 
                  you add the first connection and destroyed when the last connection is removed.
                  Transient Membership: Group membership is not persisted. If a client disconnects, they are automatically removed and must rejoin upon reconnecting.
Scalability:      SignalR does not maintain a server-side list of groups or their members. This "stateless" approach allows applications to scale efficiently across multiple servers.

No Inspection API: There is no built-in API to get a list of groups or count the members within a group.

Managing Group Membership

You manage group membership within your Hub class using the Groups property. For detailed implementation, 
you can follow the official guide on Microsoft Learn to manage users and groups in SignalR.

Adding a Connection:
await Groups.AddToGroupAsync(Context.ConnectionId, "GroupName");
Removing a Connection:
await Groups.RemoveFromGroupAsync(Context.ConnectionId, "GroupName");
Sending to a Group:
await Clients.Group("GroupName").SendAsync("MethodName", message);

Use Cases & Patterns

Chat Applications: Each "room" can be represented as a unique group.
Single-User Groups: You can create a group named after a specific user ID to reach all of that user's devices (phone, desktop, etc.) simultaneously.
Security Note: Groups are not a security feature. If you need to restrict access, you must use authentication and authorization before allowing a user to join a group.