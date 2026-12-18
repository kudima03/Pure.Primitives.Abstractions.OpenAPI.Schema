using Microsoft.OpenApi;

namespace Pure.Primitives.Abstractions.OpenAPI.Schema.Tests;

public sealed record PrimitivesDocumentTransformerTests
{
    internal static IEnumerable<string> DayNames =>
        ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

    private static OpenApiDocument BuildDocumentWithSchema(
        string name,
        JsonSchemaType type
    )
    {
        return new OpenApiDocument
        {
            Components = new OpenApiComponents
            {
                Schemas = new Dictionary<string, IOpenApiSchema>
                {
                    [name] = new OpenApiSchema { Type = type },
                },
            },
        };
    }

    private static IOpenApiSchema Schema(OpenApiDocument document, string name)
    {
        return document.Components!.Schemas![name];
    }

    [Fact]
    public async Task IStringIsReplacedWithNativeStringSchema()
    {
        OpenApiDocument document = BuildDocumentWithSchema(
            "IString",
            JsonSchemaType.Object
        );

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );

        Assert.Equal(JsonSchemaType.String, Schema(document, "IString").Type);
        Assert.Null(Schema(document, "IString").Format);
    }

    [Fact]
    public async Task IBoolIsReplacedWithNativeBooleanSchema()
    {
        OpenApiDocument document = BuildDocumentWithSchema(
            "IBool",
            JsonSchemaType.Object
        );

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );

        Assert.Equal(JsonSchemaType.Boolean, Schema(document, "IBool").Type);
    }

    [Fact]
    public async Task IGuidIsReplacedWithStringUuidSchema()
    {
        OpenApiDocument document = BuildDocumentWithSchema(
            "IGuid",
            JsonSchemaType.Object
        );

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );

        Assert.Equal(JsonSchemaType.String, Schema(document, "IGuid").Type);
        Assert.Equal("uuid", Schema(document, "IGuid").Format);
    }

    [Fact]
    public async Task IDateIsReplacedWithStringDateSchema()
    {
        OpenApiDocument document = BuildDocumentWithSchema(
            "IDate",
            JsonSchemaType.Object
        );

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );

        Assert.Equal(JsonSchemaType.String, Schema(document, "IDate").Type);
        Assert.Equal("date", Schema(document, "IDate").Format);
    }

    [Fact]
    public async Task ITimeIsReplacedWithStringTimeSchema()
    {
        OpenApiDocument document = BuildDocumentWithSchema(
            "ITime",
            JsonSchemaType.Object
        );

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );

        Assert.Equal(JsonSchemaType.String, Schema(document, "ITime").Type);
        Assert.Equal("time", Schema(document, "ITime").Format);
    }

    [Fact]
    public async Task IDateTimeIsReplacedWithStringDateTimeSchema()
    {
        OpenApiDocument document = BuildDocumentWithSchema(
            "IDateTime",
            JsonSchemaType.Object
        );

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );

        Assert.Equal(JsonSchemaType.String, Schema(document, "IDateTime").Type);
        Assert.Equal("date-time", Schema(document, "IDateTime").Format);
    }

    [Fact]
    public async Task IDayOfWeekIsReplacedWithStringEnumSchema()
    {
        OpenApiDocument document = BuildDocumentWithSchema(
            "IDayOfWeek",
            JsonSchemaType.Object
        );

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );

        Assert.Equal(JsonSchemaType.String, Schema(document, "IDayOfWeek").Type);
        Assert.Equal(
            DayNames,
            Schema(document, "IDayOfWeek").Enum!.Select(name => name!.GetValue<string>())
        );
    }

    [Fact]
    public async Task ICharIsReplacedWithStringSingleCharSchema()
    {
        OpenApiDocument document = BuildDocumentWithSchema(
            "IChar",
            JsonSchemaType.Object
        );

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );

        Assert.Equal(JsonSchemaType.String, Schema(document, "IChar").Type);
        Assert.Equal(1, Schema(document, "IChar").MaxLength);
    }

    public static TheoryData<string, JsonSchemaType, string> NumberVariants()
    {
        return new()
        {
            { "INumberOfbyte", JsonSchemaType.Integer, "int32" },
            { "INumberOfSByte", JsonSchemaType.Integer, "int32" },
            { "INumberOfshort", JsonSchemaType.Integer, "int32" },
            { "INumberOfushort", JsonSchemaType.Integer, "int32" },
            { "INumberOfint", JsonSchemaType.Integer, "int32" },
            { "INumberOfuint", JsonSchemaType.Integer, "int64" },
            { "INumberOflong", JsonSchemaType.Integer, "int64" },
            { "INumberOfulong", JsonSchemaType.Integer, "int64" },
            { "INumberOffloat", JsonSchemaType.Number, "float" },
            { "INumberOfdouble", JsonSchemaType.Number, "double" },
            { "INumberOfdecimal", JsonSchemaType.Number, "double" },
            { "INumberOfIntPtr", JsonSchemaType.Integer, "int64" },
            { "INumberOfUIntPtr", JsonSchemaType.Integer, "int64" },
        };
    }

    [Theory]
    [MemberData(nameof(NumberVariants))]
    public async Task INumberVariantsAreReplacedWithNativeNumericSchemas(
        string schemaName,
        JsonSchemaType expectedType,
        string expectedFormat
    )
    {
        OpenApiDocument document = BuildDocumentWithSchema(
            schemaName,
            JsonSchemaType.Object
        );

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );

        Assert.Equal(expectedType, Schema(document, schemaName).Type);
        Assert.Equal(expectedFormat, Schema(document, schemaName).Format);
    }

    [Fact]
    public async Task UnrelatedSchemaIsNotModified()
    {
        OpenApiDocument document = BuildDocumentWithSchema(
            "MyCustomType",
            JsonSchemaType.Object
        );

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );

        Assert.Equal(JsonSchemaType.Object, Schema(document, "MyCustomType").Type);
    }

    [Fact]
    public async Task NullComponentsDoesNotThrow()
    {
        OpenApiDocument document = new();

        await new PrimitivesDocumentTransformer().TransformAsync(
            document,
            null!,
            CancellationToken.None
        );
    }
}
