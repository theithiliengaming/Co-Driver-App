using System;

namespace Uplink.Ocr;

public sealed class LayoutTracker
{
	private ContainerStack.Assignment _assignment;

	private double? _lastGlobalMagnitude;

	private int _disagreeing;

	private int _blindBackoff;

	public LayoutState State { get; private set; }

	public ContainerStack.Assignment Assignment => _assignment;

	public bool Trustworthy => State == LayoutState.Stable;

	private string LastDisagreement { get; set; } = "";

	public int Resolves { get; private set; }

	public void Resolved(ContainerStack.Assignment assignment)
	{
		_assignment = assignment;
		State = LayoutState.Stable;
		_disagreeing = 0;
		_blindBackoff = 0;
		_lastGlobalMagnitude = null;
		Resolves++;
	}

	public void CouldNotResolve(ContainerStack.Assignment assumed)
	{
		_assignment = assumed;
		State = LayoutState.Blind;
		_disagreeing = 0;
		_blindBackoff = 0;
		_lastGlobalMagnitude = null;
	}

	public bool ShouldResolve(double? globalKm, bool localParsed, bool? globalRowStillCarriesRoot = null)
	{
		if (State == LayoutState.Resolving)
		{
			return true;
		}
		if (State == LayoutState.Blind)
		{
			if (++_blindBackoff < 30)
			{
				return false;
			}
			_blindBackoff = 0;
			State = LayoutState.Resolving;
			return true;
		}
		if ((!globalRowStillCarriesRoot) ?? false)
		{
			LastDisagreement = "the global row no longer carries Root Pos:";
			State = LayoutState.Resolving;
			_disagreeing = 0;
			return true;
		}
		if (!Disagrees(globalKm, localParsed, globalRowStillCarriesRoot))
		{
			_lastGlobalMagnitude = globalKm ?? _lastGlobalMagnitude;
			if (State == LayoutState.Suspect)
			{
				State = LayoutState.Stable;
			}
			_disagreeing = 0;
			return false;
		}
		_disagreeing++;
		if (State == LayoutState.Stable)
		{
			State = LayoutState.Suspect;
		}
		if (_disagreeing < 3)
		{
			return false;
		}
		State = LayoutState.Resolving;
		return true;
	}

	private bool Disagrees(double? globalKm, bool localParsed, bool? globalRowStillCarriesRoot)
	{
		LastDisagreement = "";
		if ((!globalRowStillCarriesRoot) ?? false)
		{
			LastDisagreement = "the global row no longer carries Root Pos:";
			return true;
		}
		if (!globalKm.HasValue)
		{
			LastDisagreement = "the global row did not parse";
			return true;
		}
		if (_assignment.HasLocal && !localParsed)
		{
			LastDisagreement = "the local row did not parse";
			return true;
		}
		double? lastGlobalMagnitude = _lastGlobalMagnitude;
		if (lastGlobalMagnitude.HasValue)
		{
			double valueOrDefault = lastGlobalMagnitude.GetValueOrDefault();
			if (Math.Abs(globalKm.Value - valueOrDefault) > 200000.0)
			{
				LastDisagreement = $"global moved {Math.Abs(globalKm.Value - valueOrDefault):0} km in one frame";
				return true;
			}
		}
		return false;
	}
}
