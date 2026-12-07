using System;

namespace Uplink.Ocr;

public static class ContainerStack
{
	public readonly record struct Assignment(int GlobalRow, int? LocalRow, int RootRow, int Depth)
	{
		public bool HasLocal => LocalRow.HasValue;
	}

	public static Assignment Resolve(int rootRow, int lineCount)
	{
		int val = Math.Max(0, lineCount - 1);
		int num = Math.Min(rootRow, val);
		int num2 = rootRow - 2;
		int? num3 = ((num2 > 1) ? new int?(num2) : ((int?)null));
		if (num3 >= num)
		{
			num3 = null;
		}
		return new Assignment(num, num3, rootRow, rootRow);
	}
}
