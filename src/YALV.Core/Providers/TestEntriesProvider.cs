using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using YALV.Core.Domain;

namespace YALV.Core.Providers
{
    class TestEntriesProvider : AbstractEntriesProvider
    {
        private List<LogItem> _items;

        public override IEnumerable<LogItem> GetEntries(string dataSource, FilterParams filter)
        {
            if (_items == null)
            {
                _items = LoadItems(dataSource);
                _items.ForEach(x => x.Path = dataSource); // fix path property
            }
            return _items ?? Enumerable.Empty<LogItem>();
        }

        private List<LogItem> LoadItems(string path)
        {
            using (var fs = File.OpenRead(path))
            {
                var formatter = new BinaryFormatter();
                var obj = formatter.Deserialize(fs);
                if (obj is LogItem[] items)
                    return new List<LogItem>(items);
            }
            return null;
        }
    }
}