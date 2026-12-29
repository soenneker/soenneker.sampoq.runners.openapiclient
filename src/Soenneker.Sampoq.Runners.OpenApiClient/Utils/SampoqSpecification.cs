using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;

namespace Soenneker.Sampoq.Runners.OpenApiClient.Utils;

internal static class SampoqSpecification
{
    public static JsonObject PublicDataApi(JsonObject document)
    {
        // The same description also contains website and administrative paths.
        JsonObject paths = document["paths"]!.AsObject();
        foreach (string path in paths.Select(p => p.Key).ToArray())
        {
            if (!path.StartsWith("/v1/", StringComparison.Ordinal) &&
                path is not ("/datasets/supply-chain" or "/datasets/supply-chain.csv" or "/datasets/supply-chain.jsonl"))
                paths.Remove(path);
        }

        JsonObject schemas = document["components"]!["schemas"]!.AsObject();
        var used = new HashSet<string>(StringComparer.Ordinal);
        Visit(paths);
        foreach (string name in schemas.Select(s => s.Key).ToArray())
        {
            if (!used.Contains(name))
                schemas.Remove(name);
        }

        document["servers"] ??= new JsonArray(new JsonObject { ["url"] = "https://api.sampoq.com" });
        return document;

        void Visit(JsonNode? node)
        {
            if (node is JsonObject obj)
            {
                const string prefix = "#/components/schemas/";
                if (obj["$ref"]?.GetValue<string>() is string reference && reference.StartsWith(prefix, StringComparison.Ordinal))
                {
                    string name = reference[prefix.Length..];
                    if (used.Add(name))
                        Visit(schemas[name]);
                }

                foreach (var child in obj)
                    Visit(child.Value);
            }
            else if (node is JsonArray array)
            {
                foreach (JsonNode? child in array)
                    Visit(child);
            }
        }
    }
}
