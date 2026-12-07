namespace Uplink.Ocr;

public sealed class Free : Token
{
	public int Lo { get; }

	public int Hi { get; }

	public float Penalty { get; }

	public Free(int lo, int hi, float penalty = 0.07f, string name = "")
	{
		Lo = lo;
		Hi = hi;
		Penalty = penalty;
		Name = name;
	}
}
