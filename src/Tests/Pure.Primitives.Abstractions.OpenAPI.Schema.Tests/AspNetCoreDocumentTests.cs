using System.Text.Json.Nodes;

namespace Pure.Primitives.Abstractions.OpenAPI.Schema.Tests;

public sealed record AspNetCoreDocumentTests
{
    private static JsonObject Schemas(JsonObject document)
    {
        return document["components"]!["schemas"]!.AsObject();
    }

    private static JsonNode Property(JsonObject schemas, string property)
    {
        return schemas["PrimitivesRequest"]!["properties"]![property]!;
    }

    private static JsonObject Referenced(JsonObject schemas, JsonNode reference)
    {
        string path = reference["$ref"]!.GetValue<string>();

        return schemas[path[(path.LastIndexOf('/') + 1)..]]!.AsObject();
    }

    public static TheoryData<string, string, string?> Primitives()
    {
        return new()
        {
            { "byte", "integer", "int32" },
            { "sbyte", "integer", "int32" },
            { "short", "integer", "int32" },
            { "ushort", "integer", "int32" },
            { "int", "integer", "int32" },
            { "uint", "integer", "int64" },
            { "long", "integer", "int64" },
            { "ulong", "integer", "int64" },
            { "float", "number", "float" },
            { "double", "number", "double" },
            { "decimal", "number", "double" },
            { "nint", "integer", "int64" },
            { "nuint", "integer", "int64" },
            { "bool", "boolean", null },
            { "char", "string", null },
            { "guid", "string", "uuid" },
            { "date", "string", "date" },
            { "time", "string", "time" },
            { "dateTime", "string", "date-time" },
            { "dayOfWeek", "string", null },
        };
    }

    [Theory]
    [MemberData(nameof(Primitives))]
    public async Task GeneratedPropertyIsPublishedAsNativeSchema(
        string property,
        string expectedType,
        string? expectedFormat
    )
    {
        JsonObject schemas = Schemas(await new OpenApiApplication(false).DocumentAsync());
        JsonObject schema = Referenced(schemas, Property(schemas, property));

        Assert.Equal(expectedType, schema["type"]?.GetValue<string>());
        Assert.Equal(expectedFormat, schema["format"]?.GetValue<string>());
        Assert.False(schema.ContainsKey("properties"));
    }

    [Theory]
    [MemberData(nameof(Primitives))]
    [InlineData("string", "string", null)]
    public async Task ConvertedPropertyIsPublishedAsNativeSchema(
        string property,
        string expectedType,
        string? expectedFormat
    )
    {
        JsonObject schemas = Schemas(await new OpenApiApplication(true).DocumentAsync());
        JsonObject schema = Referenced(schemas, Property(schemas, property));

        Assert.Equal(expectedType, schema["type"]?.GetValue<string>());
        Assert.Equal(expectedFormat, schema["format"]?.GetValue<string>());
        Assert.False(schema.ContainsKey("properties"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GeneratedCharIsPublishedAsSingleCharString(bool converted)
    {
        JsonObject schemas = Schemas(
            await new OpenApiApplication(converted).DocumentAsync()
        );

        Assert.Equal(
            1,
            Referenced(schemas, Property(schemas, "char"))["maxLength"]!.GetValue<int>()
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GeneratedDayOfWeekIsPublishedAsEnumOfDayNames(bool converted)
    {
        JsonObject schemas = Schemas(
            await new OpenApiApplication(converted).DocumentAsync()
        );

        Assert.Equal(
            PrimitivesDocumentTransformerTests.DayNames,
            Referenced(schemas, Property(schemas, "dayOfWeek"))["enum"]!
                .AsArray()
                .Select(name => name!.GetValue<string>())
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GeneratedNullableNumberReferencesTheNativeSchema(bool converted)
    {
        JsonObject schemas = Schemas(
            await new OpenApiApplication(converted).DocumentAsync()
        );
        JsonNode reference = Property(schemas, "nullableInt")["oneOf"]!
            .AsArray()
            .Single(option => option!["$ref"] is not null)!;

        Assert.Equal(
            "integer",
            Referenced(schemas, reference)["type"]!.GetValue<string>()
        );
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GeneratedNumberSchemasHaveTheNamesTheTransformerReplaces(
        bool converted
    )
    {
        JsonObject schemas = Schemas(
            await new OpenApiApplication(converted).DocumentAsync()
        );

        Assert.Equal(
            PrimitivesDocumentTransformerTests
                .NumberVariants()
                .Select(variant => (string)variant[0])
                .Order(StringComparer.Ordinal),
            schemas
                .Select(schema => schema.Key)
                .Where(name => name.StartsWith("INumber", StringComparison.Ordinal))
                .Order(StringComparer.Ordinal)
        );
    }

    [Fact]
    public async Task GeneratedStringWithoutConverterIsAnArrayOfChars()
    {
        JsonObject schemas = Schemas(await new OpenApiApplication(false).DocumentAsync());
        JsonNode value = Property(schemas, "string");

        Assert.False(schemas.ContainsKey("IString"));
        Assert.Equal("array", value["type"]!.GetValue<string>());
        Assert.Equal(
            "#/components/schemas/IChar",
            value["items"]!["$ref"]!.GetValue<string>()
        );
    }
}
