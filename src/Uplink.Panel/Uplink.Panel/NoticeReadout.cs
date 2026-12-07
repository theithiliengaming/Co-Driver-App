using Uplink.Protocol;

namespace Uplink.Panel;

public readonly record struct NoticeReadout(bool Showing, string Text, NoticeKind Kind, bool NeedsAnswer);
