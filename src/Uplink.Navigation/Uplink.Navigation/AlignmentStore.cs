using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Uplink.Navigation;

public sealed class AlignmentStore
{
	private readonly string _path;

	private readonly Dictionary<string, MeasuredAlignment> _byContainer = new Dictionary<string, MeasuredAlignment>(StringComparer.Ordinal);

	private readonly object _gate = new object();

	private string? LastLoadError { get; set; }

	public AlignmentStore(string? path = null)
	{
		_path = path ?? Path.Combine(Uplink.Contracts.UserData.Folder, "nav-corrections.json");
	}

	public void Load()
	{
		LastLoadError = null;
		lock (_gate)
		{
			_byContainer.Clear();
			try
			{
				if (!File.Exists(_path))
				{
					return;
				}
				foreach (MeasuredAlignmentDto item in JsonSerializer.Deserialize(File.ReadAllText(_path), AlignmentJsonContext.Default.AlignmentFileDto)?.Containers ?? new List<MeasuredAlignmentDto>())
				{
					MeasuredAlignment measuredAlignment = item.ToAlignment();
					if ((object)measuredAlignment != null)
					{
						_byContainer[measuredAlignment.Container] = measuredAlignment;
					}
				}
			}
			catch (Exception ex) when ((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
			{
				LastLoadError = "could not read " + Path.GetFileName(_path) + ": " + ex.Message;
			}
		}
	}

	public bool Record(MeasuredAlignment measured, out string? error)
	{
		lock (_gate)
		{
			if (_byContainer.TryGetValue(measured.Container, out MeasuredAlignment value) && value.Samples > measured.Samples && value.DataVersion == measured.DataVersion)
			{
				error = null;
				return true;
			}
			_byContainer[measured.Container] = measured;
			return Flush(out error);
		}
	}

	private bool Flush(out string? error)
	{
		error = null;
		try
		{
			AlignmentFile value = new AlignmentFile
			{
				Containers = _byContainer.Values.OrderBy((MeasuredAlignment a) => a.Container, StringComparer.Ordinal).ToList()
			};
			File.WriteAllText(_path, JsonSerializer.Serialize(value, AlignmentJsonContext.Default.AlignmentFile));
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			error = ex.Message;
			return false;
		}
	}
}
