using System;
using Features.Connector;

namespace Features.Connection
{
    public readonly struct ConnectorPair : IEquatable<ConnectorPair>
    {
        private readonly ConnectorModel _a;
        private readonly ConnectorModel _b;

        public ConnectorPair(ConnectorModel from, ConnectorModel to)
        {
            if (from == null || to == null)
                throw new ArgumentNullException();

            if (System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(from) <=
                System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(to))
            {
                _a = from;
                _b = to;
            }
            else
            {
                _a = to;
                _b = from;
            }
        }

        public bool Equals(ConnectorPair other) =>
            ReferenceEquals(_a, other._a) && ReferenceEquals(_b, other._b);

        public override bool Equals(object obj) => obj is ConnectorPair other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                var hashA = _a != null ? System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(_a) : 0;
                var hashB = _b != null ? System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(_b) : 0;
                return (hashA * 397) ^ hashB;
            }
        }
    }
}