using System;
using Uplink.Contracts;

namespace Uplink.Navigation;

public static class ScreenProjection
{
	public static double FocalLength(double fovDegrees, int screenWidth, int screenHeight, FovAxis axis = FovAxis.Vertical)
	{
		return axis switch
		{
			FovAxis.Horizontal => screenWidth, 
			FovAxis.Diagonal => Math.Sqrt((double)screenWidth * (double)screenWidth + (double)screenHeight * (double)screenHeight), 
			_ => screenHeight, 
		} / 2.0 / Math.Tan(fovDegrees * Math.PI / 360.0);
	}

	public static Vec3 ToCameraAxes(Vec3 worldDelta, double pitchDegrees, double rollDegrees, double yawDegrees)
	{
		double num = (0.0 - pitchDegrees) * (Math.PI / 180.0);
		double num2 = (0.0 - rollDegrees) * (Math.PI / 180.0);
		double num3 = (0.0 - yawDegrees) * (Math.PI / 180.0);
		double x = worldDelta.X;
		double y = worldDelta.Y;
		double z = worldDelta.Z;
		double num4 = Math.Cos(num3);
		double num5 = Math.Sin(num3);
		double num6 = x * num4 - y * num5;
		y = x * num5 + y * num4;
		x = num6;
		num4 = Math.Cos(num2);
		num5 = Math.Sin(num2);
		num6 = x * num4 + z * num5;
		z = (0.0 - x) * num5 + z * num4;
		x = num6;
		num4 = Math.Cos(num);
		num5 = Math.Sin(num);
		double num7 = y * num4 - z * num5;
		z = y * num5 + z * num4;
		y = num7;
		return new Vec3(x, y, z);
	}

	public static ScreenPoint Project(Vec3 cameraGlobalKm, Vec3 targetGlobalKm, double pitchDegrees, double rollDegrees, double yawDegrees, double fovDegrees, int screenWidth, int screenHeight, FovAxis axis = FovAxis.Vertical)
	{
		if (screenWidth <= 0 || screenHeight <= 0 || fovDegrees <= 0.0 || fovDegrees >= 180.0)
		{
			return new ScreenPoint(0.0 / 0.0, 0.0 / 0.0, 0.0, OnScreen: false);
		}
		Vec3 vec = ToCameraAxes(Vec.Sub(targetGlobalKm, cameraGlobalKm), pitchDegrees, rollDegrees, yawDegrees);
		double y = vec.Y;
		double z = vec.Z;
		double x = vec.X;
		if (y <= 0.0)
		{
			return new ScreenPoint(0.0 / 0.0, 0.0 / 0.0, y, OnScreen: false);
		}
		double num = FocalLength(fovDegrees, screenWidth, screenHeight, axis);
		double num2 = x / y * num + (double)screenWidth / 2.0;
		double num3 = (0.0 - z / y) * num + (double)screenHeight / 2.0;
		bool onScreen = num2 >= 0.0 && num2 <= (double)screenWidth && num3 >= 0.0 && num3 <= (double)screenHeight;
		return new ScreenPoint(num2, num3, y, onScreen);
	}
}
