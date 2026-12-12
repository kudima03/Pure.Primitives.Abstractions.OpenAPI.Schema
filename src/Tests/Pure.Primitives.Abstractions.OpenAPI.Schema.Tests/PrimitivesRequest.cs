using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.DayOfWeek;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Abstractions.Time;

namespace Pure.Primitives.Abstractions.OpenAPI.Schema.Tests;

/// <summary>
/// A request body with one property of every primitive interface the transformer
/// replaces, each named after the C# type it wraps.
/// </summary>
public sealed record PrimitivesRequest(
    INumber<byte> Byte,
    INumber<sbyte> Sbyte,
    INumber<short> Short,
    INumber<ushort> Ushort,
    INumber<int> Int,
    INumber<uint> Uint,
    INumber<long> Long,
    INumber<ulong> Ulong,
    INumber<float> Float,
    INumber<double> Double,
    INumber<decimal> Decimal,
    INumber<nint> Nint,
    INumber<nuint> Nuint,
    INumber<int>? NullableInt,
    IString String,
    IBool Bool,
    IChar Char,
    IGuid Guid,
    IDate Date,
    ITime Time,
    IDateTime DateTime,
    IDayOfWeek DayOfWeek
);
