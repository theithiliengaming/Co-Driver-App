using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Uplink.Protocol;

public static class MapTransfers
{
	public static async Task<(byte[]? Package, string Revision, string? Error)> FetchAsync(Func<MapPackageRequest, CancellationToken, Task<MapPackageChunk?>> ask, Guid mapId, string revision, string lobby, CancellationToken token = default(CancellationToken))
	{
		for (int attempt = 0; attempt < 2; attempt++)
		{
			using MemoryStream into = new MemoryStream();
			long num = -1L;
			string held = revision;
			string changed = null;
			while (num < 0 || into.Length < num)
			{
				MapPackageChunk mapPackageChunk = await ask(new MapPackageRequest
				{
					RequestId = Guid.NewGuid().ToString("N"),
					MapId = mapId,
					Revision = held,
					Lobby = lobby,
					Offset = into.Length
				}, token).ConfigureAwait(continueOnCapturedContext: false);
				if ((object)mapPackageChunk == null)
				{
					return (Package: null, Revision: "", Error: "the Core did not answer");
				}
				string error = mapPackageChunk.Error;
				if (error != null)
				{
					string revision2 = mapPackageChunk.Revision;
					if (revision2 != null && revision2.Length > 0 && revision2 != held && attempt == 0)
					{
						changed = revision2;
						break;
					}
					return (Package: null, Revision: "", Error: error);
				}
				if (mapPackageChunk.TotalBytes > 33554432)
				{
					return (Package: null, Revision: "", Error: $"the map is over {32L} MB");
				}
				if (mapPackageChunk.Offset != into.Length)
				{
					return (Package: null, Revision: "", Error: "the Core answered for another range");
				}
				byte[] array = Convert.FromBase64String(mapPackageChunk.Data);
				if (array.Length == 0 && into.Length < mapPackageChunk.TotalBytes)
				{
					return (Package: null, Revision: "", Error: "the Core sent an empty range");
				}
				into.Write(array);
				num = mapPackageChunk.TotalBytes;
				held = mapPackageChunk.Revision;
			}
			if (changed != null)
			{
				revision = changed;
				continue;
			}
			return (Package: into.ToArray(), Revision: held, Error: null);
		}
		return (Package: null, Revision: "", Error: "the map kept changing while it was being fetched");
	}

	public static async Task<MapUploadAnswer> PutAsync(Func<MapUpload, CancellationToken, Task<MapUploadAnswer?>> send, byte[] package, string lobby, CancellationToken token = default(CancellationToken))
	{
		string uploadId = Guid.NewGuid().ToString("N");
		if (package.Length == 0)
		{
			return Failed("the package is empty");
		}
		if ((long)package.Length > 33554432L)
		{
			return Failed($"a map package is at most {32L} MB");
		}
		long num = 0L;
		for (int sent = 0; sent < package.Length / 196608 + 8; sent++)
		{
			int length = (int)Math.Min(196608L, package.Length - num);
			MapUploadAnswer mapUploadAnswer = await send(new MapUpload
			{
				RequestId = Guid.NewGuid().ToString("N"),
				UploadId = uploadId,
				Lobby = lobby,
				Offset = num,
				TotalBytes = package.Length,
				Data = Convert.ToBase64String(package, (int)num, length)
			}, token).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)mapUploadAnswer == null)
			{
				return Failed("the Core did not answer");
			}
			if (mapUploadAnswer.Error != null || mapUploadAnswer.Done)
			{
				return mapUploadAnswer;
			}
			num = mapUploadAnswer.Received;
			if (num >= package.Length)
			{
				return Failed("the Core took every byte and said nothing about the map");
			}
		}
		return Failed("the Core did not take the package");
		MapUploadAnswer Failed(string why)
		{
			return new MapUploadAnswer
			{
				RequestId = "",
				UploadId = uploadId,
				Error = why
			};
		}
	}

	public static async Task<MapUploadAnswer> RemoveAsync(Func<MapUpload, CancellationToken, Task<MapUploadAnswer?>> send, Guid mapId, string lobby, CancellationToken token = default(CancellationToken))
	{
		string uploadId = Guid.NewGuid().ToString("N");
		return (await send(new MapUpload
		{
			RequestId = Guid.NewGuid().ToString("N"),
			UploadId = uploadId,
			Lobby = lobby,
			Remove = mapId
		}, token).ConfigureAwait(continueOnCapturedContext: false)) ?? new MapUploadAnswer
		{
			RequestId = "",
			UploadId = uploadId,
			Error = "the Core did not answer"
		};
	}
}
