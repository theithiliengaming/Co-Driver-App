using System.IO.Compression;
using Uplink.Contracts.Plugins;

// uplink-plugin-sign: the Interstellar Uplink plugin kit's signing tool.
//
//   keygen <folder>                      Makes a signing key: <folder>/plugin-signing-key.pem (PRIVATE - never commit it,
//                                        keep it offline and as the GitHub secret UPLINK_PLUGIN_KEY) and
//                                        <folder>/plugin-signing-key.pub.txt (the public key, for PluginTrust.Interstellar).
//   sign <plugin folder> [signer]        Signs a plugin folder with the key in UPLINK_PLUGIN_KEY (the PEM text) or the file
//                                        named by UPLINK_PLUGIN_KEY_FILE. Writes plugin.sig.
//   verify <plugin folder> <public key>… Checks plugin.json and plugin.sig against the public keys given.
//   pack <plugin folder> <out file>      Checks the manifest and that it's signed, then zips it as a .uplink-plugin file.

static int Fail(string message) { Console.Error.WriteLine(message); return 1; }

if (args.Length == 0) return Fail("uplink-plugin-sign keygen <folder> | sign <plugin folder> [signer] | verify <plugin folder> <public key>... | pack <plugin folder> <out.uplink-plugin>");

switch (args[0])
{
	case "keygen" when args.Length == 2:
	{
		string pem = Path.Combine(args[1], "plugin-signing-key.pem"), pub = Path.Combine(args[1], "plugin-signing-key.pub.txt");
		if (File.Exists(pem)) return Fail(pem + " is there already: a new key would orphan every plugin signed with it.");
		Directory.CreateDirectory(args[1]);
		var (privatePem, publicKey) = PluginSignature.NewKey();
		File.WriteAllText(pem, privatePem);
		File.WriteAllText(pub, publicKey + "\n");
		if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(pem, UnixFileMode.UserRead | UnixFileMode.UserWrite);
		Console.WriteLine("Private key: " + pem + "  (keep it secret: never in a repo, an issue or a chat)");
		Console.WriteLine("Public key (" + PluginSignature.KeyIdOf(Convert.FromBase64String(publicKey)) + "): " + publicKey);
		Console.WriteLine("Add the public key to PluginTrust.Interstellar, and the private key's text as the GitHub secret UPLINK_PLUGIN_KEY.");
		return 0;
	}
	case "sign" when args.Length is 2 or 3:
	{
		string? pem = Environment.GetEnvironmentVariable("UPLINK_PLUGIN_KEY");
		if (string.IsNullOrWhiteSpace(pem) && Environment.GetEnvironmentVariable("UPLINK_PLUGIN_KEY_FILE") is { Length: > 0 } file) pem = File.ReadAllText(file);
		if (string.IsNullOrWhiteSpace(pem)) return Fail("No key: set UPLINK_PLUGIN_KEY to the private key's PEM text, or UPLINK_PLUGIN_KEY_FILE to its file.");
		string manifest = Path.Combine(args[1], PluginManifest.FileName);
		if (!File.Exists(manifest)) return Fail("No plugin.json in " + args[1]);
		if (PluginManifest.Read(File.ReadAllText(manifest), out string? problem) is not { } m) return Fail("plugin.json: " + problem);
		PluginSignature.Signed s = PluginSignature.Sign(args[1], pem, args.Length == 3 ? args[2] : "Interstellar eSports");
		Console.WriteLine($"Signed {m.Id} {m.Version}: {s.Files.Count} files, key {s.KeyId}, by {s.Signer}");
		return 0;
	}
	case "verify" when args.Length >= 3:
	{
		PluginSignature.Check c = PluginSignature.Verify(args[1], args[2..]);
		Console.WriteLine(c.Ok ? $"Good: signed by {c.Signer} (key {c.KeyId})" : "Refused: " + c.Problem);
		return c.Ok ? 0 : 1;
	}
	case "pack" when args.Length == 3:
	{
		string manifest = Path.Combine(args[1], PluginManifest.FileName);
		if (!File.Exists(manifest)) return Fail("No plugin.json in " + args[1]);
		if (PluginManifest.Read(File.ReadAllText(manifest), out string? problem) is not { } m) return Fail("plugin.json: " + problem);
		if (!File.Exists(Path.Combine(args[1], PluginSignature.FileName))) return Fail("Not signed yet: run sign first.");
		if (File.Exists(args[2])) File.Delete(args[2]);
		ZipFile.CreateFromDirectory(args[1], args[2], CompressionLevel.Optimal, includeBaseDirectory: false);
		Console.WriteLine($"Packed {m.Id} {m.Version} as {args[2]}");
		return 0;
	}
	default:
		return Fail("Unknown command. Run it with no arguments for help.");
}
