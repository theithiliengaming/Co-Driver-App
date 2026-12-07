using System.Threading.Tasks;

namespace Uplink.MapEditor;

public interface IMapFiles
{
	Task<(string Name, byte[] Bytes)?> OpenAsync(string title, string extension);

	Task<bool> SaveAsync(string title, string suggestedName, byte[] bytes);
}
