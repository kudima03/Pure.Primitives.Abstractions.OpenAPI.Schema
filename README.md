# Pure.Primitives.Abstractions.OpenAPI.Schema

OpenAPI document transformer for the **Pure** ecosystem — replaces abstract primitive interface schemas with native OpenAPI type representations.

[![.NET build & test](https://github.com/kudima03/Pure.Primitives.Abstractions.OpenAPI.Schema/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Abstractions.OpenAPI.Schema/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.Primitives.Abstractions.OpenAPI.Schema/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Abstractions.OpenAPI.Schema/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.Primitives.Abstractions.OpenAPI.Schema)](https://www.nuget.org/packages/Pure.Primitives.Abstractions.OpenAPI.Schema)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

When ASP.NET Core generates an OpenAPI document for controllers or minimal API endpoints whose parameters or return types use [`Pure.Primitives.Abstractions`](https://github.com/kudima03/Pure.Primitives.Abstractions) interfaces (`IString`, `INumber<T>`, `IDate`, etc.), the resulting schema components do not describe the underlying primitives: each is an `object` wrapping the interface's properties (`INumber<int>` becomes an object with a `numberValue` property), or an unconstrained schema (`{}`) when a custom JSON converter is registered for the interface.

`Pure.Primitives.Abstractions.OpenAPI.Schema` provides `PrimitivesDocumentTransformer` — an `IOpenApiDocumentTransformer` that post-processes the generated document and replaces those abstract schema entries with the correct native OpenAPI types, so API consumers see standard primitive types in the spec.

## API

### `PrimitivesDocumentTransformer`

A sealed, stateless `IOpenApiDocumentTransformer`. Register it once; it applies the following schema replacements to `document.Components.Schemas`:

| Property type | Schema name | OpenAPI type | Format |
|---|---|---|---|
| `IString` | `IString` | `string` | — |
| `IBool` | `IBool` | `boolean` | — |
| `IChar` | `IChar` | `string` | *(maxLength: 1)* |
| `IGuid` | `IGuid` | `string` | `uuid` |
| `IDate` | `IDate` | `string` | `date` |
| `ITime` | `ITime` | `string` | `time` |
| `IDateTime` | `IDateTime` | `string` | `date-time` |
| `IDayOfWeek` | `IDayOfWeek` | `string` | *(enum: `Monday`, `Tuesday`, `Wednesday`, `Thursday`, `Friday`, `Saturday`, `Sunday`)* |
| `INumber<byte>` | `INumberOfbyte` | `integer` | `int32` |
| `INumber<sbyte>` | `INumberOfSByte` | `integer` | `int32` |
| `INumber<short>` | `INumberOfshort` | `integer` | `int32` |
| `INumber<ushort>` | `INumberOfushort` | `integer` | `int32` |
| `INumber<int>` | `INumberOfint` | `integer` | `int32` |
| `INumber<uint>` | `INumberOfuint` | `integer` | `int64` |
| `INumber<long>` | `INumberOflong` | `integer` | `int64` |
| `INumber<ulong>` | `INumberOfulong` | `integer` | `int64` |
| `INumber<nint>` | `INumberOfIntPtr` | `integer` | `int64` |
| `INumber<nuint>` | `INumberOfUIntPtr` | `integer` | `int64` |
| `INumber<float>` | `INumberOffloat` | `number` | `float` |
| `INumber<double>` | `INumberOfdouble` | `number` | `double` |
| `INumber<decimal>` | `INumberOfdecimal` | `number` | `double` |

Schema names are the default schema reference ids of `Microsoft.AspNetCore.OpenApi`. A non-generic interface keeps its name. A closed generic type is named `<Name>Of<Argument>`, where the argument is the C# keyword for the types the framework knows by keyword (`INumber<int>` → `INumberOfint`) and the CLR type name for the rest (`INumber<sbyte>` → `INumberOfSByte`, `INumber<nint>` → `INumberOfIntPtr`).

Schemas not in the table are left unchanged. The transformer finds schemas by these exact names, so an application that replaces `OpenApiOptions.CreateSchemaReferenceId` with its own naming is not covered.

`IString` is an `IEnumerable<IChar>`: with the default JSON options ASP.NET Core describes an `IString` property inline as an array of `IChar` and publishes no `IString` component, so there is nothing for the transformer to replace. The `IString` row applies when a JSON converter for `IString` is registered, as the converters of [`Pure.Primitives.Abstractions.Serialization.System`](https://github.com/kudima03/Pure.Primitives.Abstractions.Serialization.System) do.

## Target Frameworks

- .NET 10
- .NET 11

## Installation

```shell
dotnet add package Pure.Primitives.Abstractions.OpenAPI.Schema
```

## Usage

Register the transformer when configuring OpenAPI:

```csharp
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<PrimitivesDocumentTransformer>();
});
```

After this, the component schemas of the Pure primitive interfaces used in your endpoints are published as their native OpenAPI equivalents. For example, with the `Pure.Primitives.Abstractions.Serialization.System` converters registered, this endpoint

```csharp
app.MapPost("/orders", (Order order) => order);

public sealed record Order(INumber<int> Quantity, IDate Placed, IString Comment);
```

is described without the transformer as

```json
"IDate": { },
"INumberOfint": { },
"IString": { },
"Order": {
  "required": ["quantity", "placed", "comment"],
  "type": "object",
  "properties": {
    "quantity": { "$ref": "#/components/schemas/INumberOfint" },
    "placed": { "$ref": "#/components/schemas/IDate" },
    "comment": { "$ref": "#/components/schemas/IString" }
  }
}
```

and with it the three primitive components become

```json
"IDate": { "type": "string", "format": "date" },
"INumberOfint": { "type": "integer", "format": "int32" },
"IString": { "type": "string" }
```
