using System;
using System.Threading.Tasks;
using Uplink.Protocol;

namespace Uplink.Panel.ViewModels;

public interface IMapSharing
{
	string Self { get; }

	PartitionAssignment? Membership { get; }

	Task<MapUploadAnswer> ShareAsync(byte[] package, string lobby);

	Task<MapUploadAnswer> UnshareAsync(Guid mapId, string lobby);
}
