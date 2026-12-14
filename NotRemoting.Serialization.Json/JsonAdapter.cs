using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ExtremeJsonEncoders;
using NotRemoting.Serialization.Json.ArgTypes;
using InterleavedBinaryJson;
#if !NETSTANDARD2_0
using TupleAsJsonArray;
#endif

namespace NotRemoting.Serialization.Json;

public class JsonAdapter : ISerializerAdapter
{
	public string Name => "Json";

	public bool InterleavedBinaryJson { get; set; }

	public JsonSerializerOptions Options { get; }

	public JsonAdapter() : this(CreateDefaultOptions())
	{ }

	public JsonAdapter(JsonSerializerOptions options)
	{
		Options = options;			
	}

	public static JsonSerializerOptions CreateDefaultOptions()
	{
		return new JsonSerializerOptions()
		{
			// Match default behaviour of BF, Messagepack, Memorypack, Protobuf.
			IncludeFields = true,

			ReferenceHandler = ReferenceHandler.Preserve,
			Converters =
			{
#if !NETSTANDARD2_0
				new TupleConverterFactory()
#endif
			},
			Encoder = MinimalJsonEncoder.Shared
		};
	}

	public void Serialize(Stream stream, object?[] graph, Type[] types)
	{
		void serialize<T>(Stream s, T o, JsonSerializerOptions opt)
		{
			if (this.InterleavedBinaryJson)
				BinaryJsonSerializer.Serialize(s, o, opt);
			else
				JsonSerializer.Serialize(s, o, opt);
		}

		if (types.Length > 1)
		{
			Type t = GetArgsType(types);
			var ins = (IArgs)Activator.CreateInstance(t)!;
			ins.Set(graph);
			object o = ins;
			serialize(stream, o, Options);
		}
		else
		{
			serialize(stream, graph[0], Options);
		}
	}

	public object?[] Deserialize(Stream stream, Type[] types)
	{
		object? deserialize(Stream s, Type t, JsonSerializerOptions opt)
		{
			if (this.InterleavedBinaryJson)
				return BinaryJsonSerializer.Deserialize(s, t, opt);
			else
				return JsonSerializer.Deserialize(s, t, opt);
		}

		object?[] res;

		if (types.Length > 1)
		{
			Type t = GetArgsType(types);
			var objects = (IArgs)deserialize(stream, t, Options)!;
			res = objects.Get();
		}
		else
		{
			res = [deserialize(stream, types[0], Options)];
		}

		return res;
	}

	private static Type GetArgsType(Type[] types)
	{
		var type = types.Length switch
		{
			1 => typeof(Args<>).MakeGenericType(types),
			2 => typeof(Args<,>).MakeGenericType(types),
			3 => typeof(Args<,,>).MakeGenericType(types),
			4 => typeof(Args<,,,>).MakeGenericType(types),
			5 => typeof(Args<,,,,>).MakeGenericType(types),
			6 => typeof(Args<,,,,,>).MakeGenericType(types),
			7 => typeof(Args<,,,,,,>).MakeGenericType(types),
			8 => typeof(Args<,,,,,,,>).MakeGenericType(types),
			9 => typeof(Args<,,,,,,,,>).MakeGenericType(types),
			10 => typeof(Args<,,,,,,,,,>).MakeGenericType(types),
			11 => typeof(Args<,,,,,,,,,,>).MakeGenericType(types),
			12 => typeof(Args<,,,,,,,,,,,>).MakeGenericType(types),
			13 => typeof(Args<,,,,,,,,,,,,>).MakeGenericType(types),
			14 => typeof(Args<,,,,,,,,,,,,,>).MakeGenericType(types),
			15 => typeof(Args<,,,,,,,,,,,,,,>).MakeGenericType(types),
			16 => typeof(Args<,,,,,,,,,,,,,,,>).MakeGenericType(types),
			17 => typeof(Args<,,,,,,,,,,,,,,,,>).MakeGenericType(types),
			18 => typeof(Args<,,,,,,,,,,,,,,,,,>).MakeGenericType(types),
			19 => typeof(Args<,,,,,,,,,,,,,,,,,,>).MakeGenericType(types),
			20 => typeof(Args<,,,,,,,,,,,,,,,,,,,>).MakeGenericType(types),
			_ => throw new NotImplementedException("Too many arguments")
		};
		return type;
	}
}

