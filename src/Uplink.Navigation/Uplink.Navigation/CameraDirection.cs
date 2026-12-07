using System;
using Uplink.Contracts;

namespace Uplink.Navigation;

public static class CameraDirection
{
	public static Vec3 FromCameraAxes(Vec3 cameraSpace, double pitchDegrees, double rollDegrees, double yawDegrees)
	{
		double x = cameraSpace.X;
		double y = cameraSpace.Y;
		double z = cameraSpace.Z;
		double num = Math.Cos(pitchDegrees * (Math.PI / 180.0));
		double num2 = Math.Sin(pitchDegrees * (Math.PI / 180.0));
		double num3 = y * num - z * num2;
		z = y * num2 + z * num;
		y = num3;
		num = Math.Cos(rollDegrees * (Math.PI / 180.0));
		num2 = Math.Sin(rollDegrees * (Math.PI / 180.0));
		double num4 = x * num + z * num2;
		z = (0.0 - x) * num2 + z * num;
		double num5 = num4;
		num = Math.Cos(yawDegrees * (Math.PI / 180.0));
		num2 = Math.Sin(yawDegrees * (Math.PI / 180.0));
		num4 = num5 * num - y * num2;
		y = num5 * num2 + y * num;
		return new Vec3(num4, y, z);
	}

	public static Vec3 Forward(double pitchDegrees, double rollDegrees, double yawDegrees)
	{
		return FromCameraAxes(new Vec3(0.0, 1.0, 0.0), pitchDegrees, rollDegrees, yawDegrees);
	}

	public static LookDirection? Over(Vec3 localKm, double pitchDegrees, double rollDegrees, double yawDegrees, double rotationAngleDegrees)
	{
		Vec3 vec = Vec.Normalise(localKm);
		if (vec.Equals(default))
		{
			return null;
		}
		Vec3 a = Vec.RotateZ(Forward(pitchDegrees, rollDegrees, yawDegrees), rotationAngleDegrees);
		double num = Vec.Dot(a, vec);
		double horizonPitchDegrees = Math.Asin(Math.Clamp(num, -1.0, 1.0)) * 180.0 / Math.PI;
		Vec3 v = Vec.Sub(a, Vec.Scale(vec, num));
		double num2 = Vec.Length(v);
		if (num2 < 0.001)
		{
			return new LookDirection(0.0, horizonPitchDegrees);
		}
		v = Vec.Scale(v, 1.0 / num2);
		Vec3 vec2 = Vec.Normalise(new Vec3(0.0 - vec.Y, vec.X, 0.0));
		if (Vec.Length(vec2) < 1E-06)
		{
			return new LookDirection(0.0, horizonPitchDegrees);
		}
		return new LookDirection(Vec.Normalise360(Math.Atan2(x: Vec.Dot(v, new Vec3(vec.Y * vec2.Z - vec.Z * vec2.Y, vec.Z * vec2.X - vec.X * vec2.Z, vec.X * vec2.Y - vec.Y * vec2.X)), y: Vec.Dot(v, vec2)) * 180.0 / Math.PI), horizonPitchDegrees);
	}
}
