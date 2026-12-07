using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Uplink.Contracts;
using Uplink.Protocol;
using Uplink.Recording;

namespace Uplink.Link;

public sealed class RunLibrary(string runsRoot)
{
	public string RunsRoot { get; } = runsRoot;

	public RunCatalogue Catalogue(string uuid, DateTime nowUtc)
	{
		List<RunSummary> runs = RunScanner.Scan(RunsRoot, RunVisibility.Public).Select((RunInfo run) => new RunSummary
		{
			RunId = run.RunId,
			Container = run.Container,
			FirstUtcMicros = ProtocolTime.ToMicros(run.FirstSampleUtc),
			LastUtcMicros = ProtocolTime.ToMicros(run.LastSampleUtc),
			Samples = run.Samples,
			Bytes = run.Bytes,
			Files = run.Files,
			FileList = RunLayout.FilesOf(RunsRoot, RunVisibility.Public, run.RunId)
				.Select(path => new RunFileInfo { Name = Path.GetFileName(path), Bytes = SizeOf(path) })
				.ToList()
		}).ToList();
		return new RunCatalogue
		{
			Uuid = uuid,
			Runs = runs,
			SentUtcMicros = ProtocolTime.ToMicros(nowUtc)
		};
	}

	public IEnumerable<SnapshotChunk> Serve(SnapshotRequest request, ClockQuality clock)
	{
		DateTime from = ProtocolTime.FromMicros(request.FromUtcMicros);
		DateTime to = ProtocolTime.FromMicros(request.ToUtcMicros);
		string runId = request.RunId;
		if (runId != null && runId.Length > 0)
		{
			if (!RunLayout.IsSafeRunId(runId))
			{
				yield return Error(request, "'" + runId + "' is not a valid run id");
				yield break;
			}
			RunInfo runInfo = RunScanner.Describe(RunsRoot, RunVisibility.Public, runId);
			if ((object)runInfo == null)
			{
				yield return Error(request, "no public run named '" + runId + "'");
				yield break;
			}
			foreach (SnapshotChunk item in Chunks(request, runId, runInfo.Samples, clock, from, to))
			{
				yield return item;
			}
			yield break;
		}
		long total = 0L;
		List<RunInfo> list = (from r in RunScanner.Scan(RunsRoot, RunVisibility.Public)
			where r.FirstSampleUtc <= to && r.LastSampleUtc >= @from
			select r).ToList();
		if (list.Count == 0)
		{
			yield return Error(request, "no public run covers that range");
			yield break;
		}
		foreach (RunInfo item2 in list)
		{
			total += item2.Samples;
		}
		foreach (RunInfo item3 in list)
		{
			foreach (SnapshotChunk item4 in Chunks(request, item3.RunId, total, clock, from, to))
			{
				yield return item4;
			}
		}
	}

	private IEnumerable<SnapshotChunk> Chunks(SnapshotRequest request, string runId, long total, ClockQuality clock, DateTime from, DateTime to)
	{
		CsvRunReader csvRunReader = new CsvRunReader();
		List<PositionUpdate> batch = new List<PositionUpdate>(200);
		int sequence = 0;
		foreach (PositionSample item in csvRunReader.ReadRange(RunsRoot, RunVisibility.Public, runId, from, to))
		{
			PositionUpdate positionUpdate = ToUpdate(item, request, clock);
			if ((object)positionUpdate != null)
			{
				batch.Add(positionUpdate);
				if (batch.Count >= 200)
				{
					yield return Chunk(request, runId, sequence++, final: false, new _003C_003Ez__ReadOnlyArray<PositionUpdate>(batch.ToArray()), total);
					batch.Clear();
				}
			}
		}
		yield return Chunk(request, runId, sequence, final: true, new _003C_003Ez__ReadOnlyArray<PositionUpdate>(batch.ToArray()), total);
	}

	private static PositionUpdate? ToUpdate(PositionSample sample, SnapshotRequest request, ClockQuality clock)
	{
		Vec3? vec = ((request.Set == CoordinateSet.Local) ? sample.Local : sample.Global);
		if (vec.HasValue)
		{
			Vec3 valueOrDefault = vec.GetValueOrDefault();
			return new PositionUpdate
			{
				Uuid = request.Uuid,
				TUtcMicros = ProtocolTime.ToMicros(sample.TimestampUtc),
				Set = request.Set,
				X = valueOrDefault.X,
				Y = valueOrDefault.Y,
				Z = valueOrDefault.Z,
				Pitch = sample.Pitch,
				Yaw = sample.Yaw,
				Roll = sample.Roll,
				Container = null,
				Clock = clock
			};
		}
		return null;
	}

	private static SnapshotChunk Chunk(SnapshotRequest request, string runId, int sequence, bool final, IReadOnlyList<PositionUpdate> samples, long total)
	{
		return new SnapshotChunk
		{
			RequestId = request.RequestId,
			Uuid = request.Uuid,
			RunId = runId,
			Sequence = sequence,
			Final = final,
			Samples = samples,
			TotalSamples = total
		};
	}

	public RunFileChunk ReadFile(RunFileRequest request)
	{
		if (!RunLayout.IsSafeRunId(request.RunId))
		{
			return FileError(request, "'" + request.RunId + "' is not a valid run id");
		}
		string text = RunLayout.FilesOf(RunsRoot, RunVisibility.Public, request.RunId).FirstOrDefault((string p) => string.Equals(Path.GetFileName(p), request.FileName, StringComparison.Ordinal));
		if (text == null)
		{
			return FileError(request, $"no public run '{request.RunId}' with a file called '{request.FileName}'");
		}
		try
		{
			using FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			long length = fileStream.Length;
			if (request.Offset >= length)
			{
				return new RunFileChunk
				{
					RequestId = request.RequestId,
					Uuid = request.Uuid,
					RunId = request.RunId,
					FileName = request.FileName,
					Offset = request.Offset,
					Data = "",
					TotalBytes = length
				};
			}
			int num = (int)Math.Min(Math.Clamp(request.MaxBytes, 1, 32768), length - request.Offset);
			byte[] array = new byte[num];
			fileStream.Seek(request.Offset, SeekOrigin.Begin);
			fileStream.ReadExactly(array, 0, num);
			return new RunFileChunk
			{
				RequestId = request.RequestId,
				Uuid = request.Uuid,
				RunId = request.RunId,
				FileName = request.FileName,
				Offset = request.Offset,
				Data = Convert.ToBase64String(array),
				TotalBytes = length
			};
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			return FileError(request, ex.Message);
		}
	}

	private static long SizeOf(string path)
	{
		try
		{
			return new FileInfo(path).Length;
		}
		catch (IOException)
		{
			return 0L;
		}
	}

	private static RunFileChunk FileError(RunFileRequest request, string message)
	{
		return new RunFileChunk
		{
			RequestId = request.RequestId,
			Uuid = request.Uuid,
			RunId = request.RunId,
			FileName = request.FileName,
			Offset = request.Offset,
			TotalBytes = 0L,
			Error = message
		};
	}

	private static SnapshotChunk Error(SnapshotRequest request, string message)
	{
		return new SnapshotChunk
		{
			RequestId = request.RequestId,
			Uuid = request.Uuid,
			RunId = request.RunId,
			Sequence = 0,
			Final = true,
			Samples = Array.Empty<PositionUpdate>(),
			Error = message
		};
	}
}
