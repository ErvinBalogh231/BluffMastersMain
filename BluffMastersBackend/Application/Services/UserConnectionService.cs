namespace BluffMasters.Application.Services
{
    using System.Collections.Concurrent;

    // Class is used to map usernames to ConnectionIds (which used by signalR)
    public class UserConnectionService
    {
        private static readonly ConcurrentDictionary<string, List<string>> _userConnections = new();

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

        // It needs because one username can establish multiple connection IDs (i.e. from multiple devices)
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
