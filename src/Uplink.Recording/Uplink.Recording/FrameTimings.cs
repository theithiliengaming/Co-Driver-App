using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Uplink.Recording;

public sealed class FrameTimings
{
	public readonly struct Stats(int Count, double Mean, double P50, double P95, double P99, double Max) : IEquatable<Stats>
	{
		[CompilerGenerated]
		private readonly int Count__BackingField = Count;

		[CompilerGenerated]
		private readonly double Mean__BackingField = Mean;

		[CompilerGenerated]
		private readonly double P50__BackingField = P50;

		[CompilerGenerated]
		private readonly double P95__BackingField = P95;

		[CompilerGenerated]
		private readonly double P99__BackingField = P99;

		[CompilerGenerated]
		private readonly double Max__BackingField = Max;

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return Count__BackingField;
			}
		}

		public double Mean
		{
			[CompilerGenerated]
			get
			{
				return Mean__BackingField;
			}
		}

		public double P50
		{
			[CompilerGenerated]
			get
			{
				return P50__BackingField;
			}
		}

		public double P95
		{
			[CompilerGenerated]
			get
			{
				return P95__BackingField;
			}
		}

		public double P99
		{
			[CompilerGenerated]
			get
			{
				return P99__BackingField;
			}
		}

		public double Max
		{
			[CompilerGenerated]
			get
			{
				return Max__BackingField;
			}
		}

		public override string ToString()
		{
			return $"p50={P50,7:0.000} p95={P95,7:0.000} p99={P99,7:0.000} max={Max,7:0.000} mean={Mean,7:0.000}";
		}

		[CompilerGenerated]
		public static bool operator !=(Stats left, Stats right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Stats left, Stats right)
		{
			return left.Equals(right);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<int>.Default.GetHashCode(Count__BackingField) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Mean__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(P50__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(P95__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(P99__BackingField)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Max__BackingField);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is Stats)
			{
				return Equals((Stats)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Stats other)
		{
			if (EqualityComparer<int>.Default.Equals(Count__BackingField, other.Count__BackingField) && EqualityComparer<double>.Default.Equals(Mean__BackingField, other.Mean__BackingField) && EqualityComparer<double>.Default.Equals(P50__BackingField, other.P50__BackingField) && EqualityComparer<double>.Default.Equals(P95__BackingField, other.P95__BackingField) && EqualityComparer<double>.Default.Equals(P99__BackingField, other.P99__BackingField))
			{
				return EqualityComparer<double>.Default.Equals(Max__BackingField, other.Max__BackingField);
			}
			return false;
		}
	}

	private readonly List<double> _total = new List<double>();

	private readonly List<double> _capture = new List<double>();

	private readonly List<double> _extract = new List<double>();

	private readonly List<double> _background = new List<double>();

	private readonly List<double> _decode = new List<double>();

	private readonly List<double> _write = new List<double>();

	private readonly object _gate = new object();

	public long Frames { get; private set; }

	public long Dropped { get; private set; }

	public long DroppedLate { get; private set; }

	public long DroppedCaptureFailed { get; private set; }

	public long DroppedQueueFull { get; private set; }

	public long Unparsed { get; private set; }

	public Stats Total => Summarise(_total);

	public Stats Capture => Summarise(_capture);

	public Stats Extract => Summarise(_extract);

	public Stats Background => Summarise(_background);

	public Stats Decode => Summarise(_decode);

	public Stats Write => Summarise(_write);

	public void Add(double captureMs, double extractMs, double backgroundMs, double decodeMs, double writeMs, bool parsed)
	{
		lock (_gate)
		{
			_capture.Add(captureMs);
			_extract.Add(extractMs);
			_background.Add(backgroundMs);
			_decode.Add(decodeMs);
			_write.Add(writeMs);
			_total.Add(captureMs + extractMs + backgroundMs + decodeMs + writeMs);
			Frames++;
			if (!parsed)
			{
				Unparsed++;
			}
		}
	}

	public void AddDropped(DropReason reason, int count = 1)
	{
		lock (_gate)
		{
			Dropped += count;
			switch (reason)
			{
			case DropReason.Late:
				DroppedLate += count;
				break;
			case DropReason.CaptureFailed:
				DroppedCaptureFailed += count;
				break;
			case DropReason.QueueFull:
				DroppedQueueFull += count;
				break;
			}
		}
	}

	public (Stats Capture, Stats Decode) Recent(int frames)
	{
		lock (_gate)
		{
			return (Capture: SummariseTail(_capture, frames), Decode: SummariseTail(_decode, frames));
		}
	}

	private static Stats SummariseTail(List<double> values, int frames)
	{
		int num = Math.Min(frames, values.Count);
		if (num == 0)
		{
			return default;
		}
		double[] array = new double[num];
		values.CopyTo(values.Count - num, array, 0, num);
		Array.Sort(array);
		return new Stats(num, array.Average(), Quantile(array, 0.5), Quantile(array, 0.95), Quantile(array, 0.99), array[^1]);
	}

	private Stats Summarise(List<double> values)
	{
		lock (_gate)
		{
			if (values.Count == 0)
			{
				return default;
			}
			double[] array = values.ToArray();
			Array.Sort(array);
			return new Stats(array.Length, array.Average(), Quantile(array, 0.5), Quantile(array, 0.95), Quantile(array, 0.99), array[^1]);
		}
	}

	private static double Quantile(double[] sorted, double q)
	{
		int value = (int)Math.Ceiling(q * (double)sorted.Length) - 1;
		return sorted[Math.Clamp(value, 0, sorted.Length - 1)];
	}

	public string Report(double budgetMs)
	{
		Stats total = Total;
		if (total.Count == 0)
		{
			return "no frames recorded";
		}
		List<string> list = new List<string>
		{
			$"frames={Frames} dropped={Dropped} (late {DroppedLate}, capture failed {DroppedCaptureFailed}, decode behind {DroppedQueueFull}) unparsed={Unparsed}  budget={budgetMs:0.0} ms",
			$"  {"total",-11} {total}",
			$"  {"capture",-11} {Capture}",
			$"  {"extract",-11} {Extract}",
			$"  {"background",-11} {Background}",
			$"  {"decode",-11} {Decode}",
			$"  {"write",-11} {Write}"
		};
		int num = 0;
		lock (_gate)
		{
			num = Enumerable.Count(_total, (double v) => v > budgetMs);
		}
		double value = 100.0 * (double)num / (double)total.Count;
		list.Add($"  over budget: {num}/{total.Count} frames ({value:0.00} %), headroom at p99 = {budgetMs / Math.Max(total.P99, 1E-09):0.0}x");
		return string.Join("\r\n", list);
	}
}
