using System;
using System.Collections.Generic;
using System.Linq;

namespace ColonistBarExtended.Options
{
    // Registry of every IPawnBarOption in this assembly, discovered by reflection so adding an option is just adding a class.
    public static class PawnBarOptions
    {
        public static readonly List<IPawnBarOption> All = typeof(IPawnBarOption).Assembly.GetTypes()
            .Where(t => typeof(IPawnBarOption).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .Select(t => (IPawnBarOption)Activator.CreateInstance(t))
            .OrderBy(o => o.Label)
            .ToList();
    }
}
