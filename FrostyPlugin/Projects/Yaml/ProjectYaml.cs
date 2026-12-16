using System;
using System.IO;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;

namespace Frosty.Core.Projects
{
    internal static class ProjectYaml
    {
        internal static InvalidDataException Error(Mark mark, string reason, Exception cause = null) =>
            new($"Invalid YAML at line {mark.Line}, column {mark.Column}. {reason}", cause);

        internal static InvalidDataException SyntaxError(YamlException error)
        {
            // A tab in indentation can be reported from the start of the preceding scalar.
            if (error.Message.Contains("tab character", StringComparison.OrdinalIgnoreCase))
                return Error(error.End, "Use spaces instead of tabs for indentation.", error);
            return Error(error.Start, error.Message, error);
        }

        internal static void CheckScalar(Scalar scalar)
        {
            if (scalar.Style == ScalarStyle.Plain && scalar.Value.Length == 0)
                throw Error(scalar.Start, "Missing value. Use \"\" for an empty string or [] for an empty list.");
        }
    }
}
