// (c) 2023 Roland Boon

using System.Collections.Generic;

using BoonOrg.Identification;
using BoonOrg.Functions;

namespace Bfcs.Expressions.Domain.Mappings
{
    internal sealed class StringArrayMapping : IParameterTextMap<string[]>
    {
        public StringArrayMapping()
        {
        }

        public bool TryMap(IIdentifiable item, IIdentifiableContainer container, out string[] variable)
        {
            variable = null;
            return false;
        }

        public bool TryMap(string text, IIdentifiableContainer container, out IIdentifiable variable)
        {
            variable = null;
            return false;
        }

        public bool TryMap(string text, IIdentifiableContainer container, out string[] variable)
        {
            variable = null;
            if (string.IsNullOrEmpty(text) ||
                !text.StartsWith(@"[") ||
                !text.EndsWith(@"]"))
            {
                return false;
            }

            var strings = new List<string>();

            int i = 1;
            while (i < text.Length)
            {
                var index = text.IndexOf(',', i);
                if (index == -1)
                {
                    index = text.IndexOf(']', i);
                }

                strings.Add(text.Substring(i, index - i).Trim());

                i = index + 1;
            }

            variable = strings.ToArray();
            return true;
        }
    }
}
