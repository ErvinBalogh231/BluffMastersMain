namespace BluffMasters.Services
{
    using System.Collections.Concurrent;

    public class UserConnectionService
    {
        // Maps username to a list of ConnectionIds (if user logged in from multiple devices)
        private static readonly ConcurrentDictionary<string, List<string>> _userConnections = new();

        // Add a connection for a user
        public void AddConnection(string username, string connectionId)
        {
            _userConnections.AddOrUpdate(
                username,
                new List<string> { connectionId },
                (key, existingList) =>
                {
                    existingList.Add(connectionId);
                    return existingList;
                });
        }

        // Remove a connection
        public void RemoveConnection(string username, string connectionId)
        {
            if (_userConnections.TryGetValue(username, out var connections))
            {
                connections.Remove(connectionId);
                if (connections.Count == 0)
                {
                    _userConnections.TryRemove(username, out _);
                }
            }
        }

        // Get all connections for a user
        public List<string> GetConnections(string username)
        {
            return _userConnections.TryGetValue(username, out var connections)
                ? connections
                : new List<string>();
        }

        public string GetUsername(string connectionId)
        {
            return _userConnections.FirstOrDefault(x => x.Value.Contains(connectionId)).Key;
        }
    }
}
