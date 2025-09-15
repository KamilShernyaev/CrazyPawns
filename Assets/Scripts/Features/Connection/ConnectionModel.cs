using Features.Connector;

namespace Features.Connection
{
    public class ConnectionModel
    {
        public ConnectorModel From { get; }
        public ConnectorModel To { get; }
        public ConnectionModel(ConnectorModel from, ConnectorModel to)
        {
            From = from;
            To = to;
        }
    }
}