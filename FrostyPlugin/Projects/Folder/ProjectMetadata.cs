using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;

namespace Frosty.Core.Projects
{
    // Metadata documents are flat, closed mappings. An event reader never resolves a tag
    // or constructs a CLR object requested by the document.
    internal sealed class ProjectMetadata
    {
        internal const int MaxBytes = 16 * 1024 * 1024;
        private static readonly UTF8Encoding Utf8 = new(false, true);
        private readonly Dictionary<string, (object Value, Mark Start)> m_fields = new(StringComparer.Ordinal);

        public static ProjectMetadata Parse(byte[] bytes)
        {
            if (bytes.Length > MaxBytes)
                throw new InvalidDataException("Metadata exceeds 16 MiB.");

            try
            {
                return ParseMapping(new Parser(new StringReader(Utf8.GetString(bytes))));
            }
            catch (YamlException ex)
            {
                throw ProjectYaml.SyntaxError(ex);
            }
            catch (DecoderFallbackException ex)
            {
                throw new InvalidDataException($"Invalid YAML encoding at byte {ex.Index}. Save the file as UTF-8.", ex);
            }
        }

        private static ProjectMetadata ParseMapping(IParser parser)
        {
            T Node<T>() where T : NodeEvent
            {
                T item = parser.Consume<T>();
                if (!item.Anchor.IsEmpty || !item.Tag.IsEmpty)
                    throw ProjectYaml.Error(item.Start, "Tags and anchors are forbidden.");
                if (item is Scalar scalar)
                    ProjectYaml.CheckScalar(scalar);
                return item;
            }

            var result = new ProjectMetadata();
            parser.Consume<StreamStart>();
            parser.Consume<DocumentStart>();
            Node<MappingStart>();
            while (!parser.TryConsume<MappingEnd>(out _))
            {
                var token = Node<Scalar>();
                string key = token.Value;
                if (key.Length > 4096)
                    throw ProjectYaml.Error(token.Start, "Metadata key is too long.");
                if (key is "" or "<<" || result.m_fields.ContainsKey(key) || result.m_fields.Count >= 64)
                    throw ProjectYaml.Error(token.Start, $"Duplicate or invalid metadata key '{key}'.");
                if (parser.Accept<SequenceStart>(out _))
                {
                    Node<SequenceStart>();
                    var values = new List<string>();
                    while (!parser.TryConsume<SequenceEnd>(out _))
                        values.Add(Node<Scalar>().Value);
                    result.m_fields.Add(key, (values, token.Start));
                }
                else
                {
                    result.m_fields.Add(key, (Node<Scalar>().Value, token.Start));
                }
            }
            parser.Consume<DocumentEnd>();
            parser.Consume<StreamEnd>();
            return result;
        }

        // Compare parsed mappings so an unchanged external edit keeps comments, spacing and key order.
        public bool SameFields(ProjectMetadata other)
        {
            if (m_fields.Count != other.m_fields.Count)
                return false;
            foreach (var (key, field) in m_fields)
            {
                if (!other.m_fields.TryGetValue(key, out var otherField))
                    return false;
                if (field.Value is List<string> values && otherField.Value is List<string> items)
                {
                    if (!values.SequenceEqual(items))
                        return false;
                }
                else if (!field.Value.Equals(otherField.Value))
                    return false;
            }
            return true;
        }

        public void Finish()
        {
            if (m_fields.Count != 0)
                throw ProjectYaml.Error(m_fields.First().Value.Start, "Unknown fields: " + string.Join(", ", m_fields.Keys.Take(5)));
        }

        private T Take<T>(string key, out Mark start)
        {
            if (!m_fields.Remove(key, out var field))
                throw new InvalidDataException($"Missing required field '{key}'.");
            start = field.Start;
            return field.Value is T item ? item : throw ProjectYaml.Error(start, $"Malformed field '{key}'.");
        }

        public string Text(string key) => Take<string>(key, out _);
        public string Optional(string key) => m_fields.ContainsKey(key) ? Text(key) : null;
        public List<string> OptionalList(string key) => m_fields.ContainsKey(key) ? List(key) : new();
        public List<string> List(string key) => Take<List<string>>(key, out _);
        public bool Flag(string key) => Take<string>(key, out var start) switch
        {
            "true" => true,
            "false" => false,
            _ => throw ProjectYaml.Error(start, $"Expected true or false for '{key}'.")
        };

        public T Number<T>(string key) where T : IParsable<T> =>
            T.TryParse(Take<string>(key, out var start), CultureInfo.InvariantCulture, out T value)
                ? value : throw ProjectYaml.Error(start, $"Invalid {typeof(T).Name} for '{key}'.");

        public void Add(string key, object value)
        {
            m_fields.Add(key, (value ?? throw new InvalidDataException($"Missing required field '{key}'."), Mark.Empty));
        }

        public byte[] Encode()
        {
            using var writer = new StringWriter(CultureInfo.InvariantCulture) { NewLine = "\n" };
            var emitter = new Emitter(writer, EmitterSettings.Default.WithNewLine("\n").WithBestWidth(int.MaxValue));
            void Quoted(string value) => emitter.Emit(new Scalar(AnchorName.Empty, TagName.Empty,
                value, ScalarStyle.DoubleQuoted, false, true));
            emitter.Emit(new StreamStart());
            emitter.Emit(new DocumentStart());
            emitter.Emit(new MappingStart());
            foreach (var (name, field) in m_fields)
            {
                emitter.Emit(new Scalar(name));
                switch (field.Value)
                {
                    case IEnumerable<string> items:
                        emitter.Emit(new SequenceStart(AnchorName.Empty, TagName.Empty, true, SequenceStyle.Block));
                        foreach (string item in items)
                            Quoted(item);
                        emitter.Emit(new SequenceEnd());
                        break;
                    case bool b:
                        emitter.Emit(new Scalar(b ? "true" : "false"));
                        break;
                    case int or uint:
                        emitter.Emit(new Scalar(Convert.ToString(field.Value, CultureInfo.InvariantCulture)));
                        break;
                    default:
                        Quoted(Convert.ToString(field.Value, CultureInfo.InvariantCulture));
                        break;
                }
            }
            emitter.Emit(new MappingEnd());
            emitter.Emit(new DocumentEnd(true));
            emitter.Emit(new StreamEnd());
            byte[] bytes = Utf8.GetBytes(writer.ToString());
            if (bytes.Length > MaxBytes)
                throw new InvalidDataException("Metadata exceeds 16 MiB.");
            return bytes;
        }
    }
}
