using System;

namespace Uplink.Navigation.Terrain;

/// <summary>
/// How the 3D mesh fills the ground between your points (v1.5.4, the sliders in Maps ▸ 3D (Terrain) ▸ Mesh). Measured ground
/// and feature lines are never moved; these only shape what's filled in between.
/// </summary>
public sealed record MeshShaping
{
	/// <summary>The settings the mesh used before v1.5.4 (feature lines followed closely).</summary>
	public static readonly MeshShaping Default = new();

	/// <summary>How closely the mesh follows feature lines (ridges, valleys, draws...): 0 to 1.</summary>
	public double Follow { get; init; } = 0.7;
	/// <summary>Sharp ↔ smooth: how far each point's height reaches (1 smooth and broad, 4 sharp and local).</summary>
	public double Power { get; init; } = 2;
	/// <summary>Sides of measured ground a gap needs before it's filled: 4 only inside, 2 out toward the edges too.</summary>
	public int SidesNeeded { get; init; } = 3;
	/// <summary>Passes of smoothing over the filled ground: 0 to 5.</summary>
	public int SmoothPasses { get; init; }

	/// <summary>The same, kept within the sliders' ranges.</summary>
	public MeshShaping Clamped() => this with
	{
		Follow = double.IsFinite(Follow) ? Math.Clamp(Follow, 0, 1) : 0.7,
		Power = double.IsFinite(Power) ? Math.Clamp(Power, 1, 4) : 2,
		SidesNeeded = Math.Clamp(SidesNeeded, 2, 4),
		SmoothPasses = Math.Clamp(SmoothPasses, 0, 5)
	};
}
