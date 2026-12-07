namespace Uplink.Ocr;

public sealed class Lit : Token
{
	public string Text { get; }

	public Lit(string text, string name = "")
	{
		Text = text;
		Name = name;
	}
}
