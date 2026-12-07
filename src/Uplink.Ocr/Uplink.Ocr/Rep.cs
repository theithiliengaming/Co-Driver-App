namespace Uplink.Ocr;

public sealed class Rep : Token
{
	public string Chars { get; }

	public int Lo { get; }

	public int Hi { get; }

	public Rep(string chars, int lo, int hi, string name = "")
	{
		Chars = chars;
		Lo = lo;
		Hi = hi;
		Name = name;
	}
}
