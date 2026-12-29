using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Soenneker.Sampoq.Runners.OpenApiClient.Utils;

namespace Soenneker.Sampoq.Runners.OpenApiClient.Tests;

public sealed class SampoqOpenApiClientRunnerTests
{
    [Test]
    public async Task KeepsPublicRoutesAndTheirTransitiveModels()
    {
        JsonObject document = JsonNode.Parse("""
            {
              "paths": {
                "/v1/companies": {"get":{"$ref":"#/components/schemas/Page"}},
                "/datasets/supply-chain.csv": {},
                "/admin": {"get":{"$ref":"#/components/schemas/Admin"}}
              },
              "components":{"schemas":{
                "Page":{"items":{"$ref":"#/components/schemas/Company"}},
                "Company":{"type":"object"},
                "Admin":{"type":"object"}
              }}
            }
            """)!.AsObject();
        SampoqSpecification.PublicDataApi(document);
        await Assert.That(document["paths"]!["/admin"]).IsNull();
        await Assert.That(document["paths"]!["/datasets/supply-chain.csv"]).IsNotNull();
        await Assert.That(document["components"]!["schemas"]!["Company"]).IsNotNull();
        await Assert.That(document["components"]!["schemas"]!["Admin"]).IsNull();
    }
}
