using System;
using System.Collections.Generic;
using YALV.Core.Domain;

namespace YALV.Core.Providers
{
    public static class EntriesProviderFactory
    {
        private static UdpEntriesProvider udpEntriesProvider;
        private static Dictionary<string, TestEntriesProvider> _testProviders = new Dictionary<string, TestEntriesProvider>();

        public static AbstractEntriesProvider GetProvider(string dataSource, EntriesProviderType type = EntriesProviderType.Xml)
        {
            if (dataSource.EndsWith(".bin"))
            {
                if (!_testProviders.TryGetValue(dataSource, out var provider))
                    provider = new TestEntriesProvider();
                return provider;
            }
            if (Uri.TryCreate(dataSource, UriKind.Absolute, out var uri) && uri.Scheme.Equals("udp", StringComparison.OrdinalIgnoreCase)) {
                return udpEntriesProvider ?? (udpEntriesProvider = new UdpEntriesProvider());
            }
            switch (type)
            {
                case EntriesProviderType.Xml:
                    return new XmlEntriesProvider();

                case EntriesProviderType.Sqlite:
                    return new SqliteEntriesProvider();

                case EntriesProviderType.MsSqlServer:
                    return new MsSqlServerEntriesProvider();

                default:
                    var message = String.Format((string) "Type {0} not supported", (object) type);
                    throw new NotImplementedException(message);
            }
        }
    }
}