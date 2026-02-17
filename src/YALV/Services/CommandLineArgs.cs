using System.Collections.Generic;
using System.Linq;

namespace YALV
{
    class CommandLineArgs : ICommandLineArgs
    {
        public string[] Args { get; }

        public CommandLineArgs(IEnumerable<string> args, params string[] argsList)
        {
            Args = args.Concat(argsList).ToArray();
        }
    }
}