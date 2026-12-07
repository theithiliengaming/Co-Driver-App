using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Uplink.Ocr;
using Uplink.Recording;

namespace Uplink.Capture;

public sealed class PreparedSession : IEquatable<PreparedSession>
{
	[CompilerGenerated]
	private readonly IRoiCapture Capture__BackingField;

	[CompilerGenerated]
	private readonly IFrameDecoder Decoder__BackingField;

	[CompilerGenerated]
	private readonly RecorderOptions Options__BackingField;

	[CompilerGenerated]
	private readonly Func<RunRequest, CsvRunWriter> NewRunWriter__BackingField;

	[CompilerGenerated]
	private readonly Func<BoxCaptureRequest, PreparedBoxes>? NewBoxWriter__BackingField;

	[CompilerGenerated]
	private readonly string? RunRefusal__BackingField;

	[CompilerGenerated]
	private readonly string? HudNote__BackingField;

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(PreparedSession);
		}
	}

	public required IRoiCapture Capture
	{
		[CompilerGenerated]
		get
		{
			return Capture__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Capture__BackingField = value;
		}
	}

	public required IFrameDecoder Decoder
	{
		[CompilerGenerated]
		get
		{
			return Decoder__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Decoder__BackingField = value;
		}
	}

	public required RecorderOptions Options
	{
		[CompilerGenerated]
		get
		{
			return Options__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Options__BackingField = value;
		}
	}

	public required Func<RunRequest, CsvRunWriter> NewRunWriter
	{
		[CompilerGenerated]
		get
		{
			return NewRunWriter__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NewRunWriter__BackingField = value;
		}
	}

	public Func<BoxCaptureRequest, PreparedBoxes>? NewBoxWriter
	{
		[CompilerGenerated]
		get
		{
			return NewBoxWriter__BackingField;
		}
		[CompilerGenerated]
		init
		{
			NewBoxWriter__BackingField = value;
		}
	}

	public string? RunRefusal
	{
		[CompilerGenerated]
		get
		{
			return RunRefusal__BackingField;
		}
		[CompilerGenerated]
		init
		{
			RunRefusal__BackingField = value;
		}
	}

	public string? HudNote
	{
		[CompilerGenerated]
		get
		{
			return HudNote__BackingField;
		}
		[CompilerGenerated]
		init
		{
			HudNote__BackingField = value;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PreparedSession");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Capture = ");
		builder.Append(Capture);
		builder.Append(", Decoder = ");
		builder.Append(Decoder);
		builder.Append(", Options = ");
		builder.Append(Options);
		builder.Append(", NewRunWriter = ");
		builder.Append(NewRunWriter);
		builder.Append(", NewBoxWriter = ");
		builder.Append(NewBoxWriter);
		builder.Append(", RunRefusal = ");
		builder.Append((object?)RunRefusal);
		builder.Append(", HudNote = ");
		builder.Append((object?)HudNote);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PreparedSession? left, PreparedSession? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PreparedSession? left, PreparedSession? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295 + EqualityComparer<IRoiCapture>.Default.GetHashCode(Capture__BackingField)) * -1521134295 + EqualityComparer<IFrameDecoder>.Default.GetHashCode(Decoder__BackingField)) * -1521134295 + EqualityComparer<RecorderOptions>.Default.GetHashCode(Options__BackingField)) * -1521134295 + EqualityComparer<Func<RunRequest, CsvRunWriter>>.Default.GetHashCode(NewRunWriter__BackingField)) * -1521134295 + EqualityComparer<Func<BoxCaptureRequest, PreparedBoxes>>.Default.GetHashCode(NewBoxWriter__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RunRefusal__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(HudNote__BackingField);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PreparedSession);
	}

	[CompilerGenerated]
	public bool Equals(PreparedSession? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EqualityContract == other.EqualityContract && EqualityComparer<IRoiCapture>.Default.Equals(Capture__BackingField, other.Capture__BackingField) && EqualityComparer<IFrameDecoder>.Default.Equals(Decoder__BackingField, other.Decoder__BackingField) && EqualityComparer<RecorderOptions>.Default.Equals(Options__BackingField, other.Options__BackingField) && EqualityComparer<Func<RunRequest, CsvRunWriter>>.Default.Equals(NewRunWriter__BackingField, other.NewRunWriter__BackingField) && EqualityComparer<Func<BoxCaptureRequest, PreparedBoxes>>.Default.Equals(NewBoxWriter__BackingField, other.NewBoxWriter__BackingField) && EqualityComparer<string>.Default.Equals(RunRefusal__BackingField, other.RunRefusal__BackingField))
			{
				return EqualityComparer<string>.Default.Equals(HudNote__BackingField, other.HudNote__BackingField);
			}
			return false;
		}
		return true;
	}
}
