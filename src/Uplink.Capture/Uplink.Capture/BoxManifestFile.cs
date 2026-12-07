using System;
using System.IO;
using System.Text.Json;

namespace Uplink.Capture;

public static class BoxManifestFile
{
	public static void Save(string folder, BoxCaptureManifest manifest)
	{
		File.WriteAllText(Path.Combine(folder, "manifest.json"), JsonSerializer.Serialize(manifest, BoxManifestJsonContext.Default.BoxCaptureManifest));
	}

	public static bool TryLoad(string folder, out BoxCaptureManifest manifest, out string? problem)
	{
		manifest = new BoxCaptureManifest();
		string text = Path.Combine(folder, "manifest.json");
		if (!File.Exists(text))
		{
			problem = $"no {"manifest.json"} in {folder} - this is not a box capture";
			return false;
		}
		try
		{
			BoxCaptureManifestDto boxCaptureManifestDto = JsonSerializer.Deserialize(File.ReadAllText(text), BoxManifestJsonContext.Default.BoxCaptureManifestDto);
			if ((object)boxCaptureManifestDto == null)
			{
				problem = text + " is empty";
				return false;
			}
			manifest = boxCaptureManifestDto.ApplyTo(new BoxCaptureManifest());
			problem = null;
			return true;
		}
		catch (Exception ex) when ((ex is JsonException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			problem = "could not read " + text + ": " + ex.Message;
			return false;
		}
	}
}
