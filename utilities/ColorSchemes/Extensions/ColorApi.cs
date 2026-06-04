using Wacton.Unicolour;

namespace Rikai.Colorschemes;

public static class ColorApi
{
	public static string AdjustHsv(this string hex, double deltaS = 0, double deltaV = 0)
	{
		var color = new Unicolour($"#{hex}");

		// Grab existing HSB values
		double currentH = color.Hsb.H;
		double currentS = color.Hsb.S;
		double currentB = color.Hsb.B;

		// Create new color with clamped values
		var newColor = new Unicolour(
			ColourSpace.Hsb,
			currentH,
			Math.Clamp(currentS + deltaS, 0, 1),
			Math.Clamp(currentB + deltaV, 0, 1)
		);

		return newColor.Hex.TrimStart('#');
	}

	/// <summary>
	/// Adjusts the alpha of a color and flattens it over a background, returning a 6-hex.
	/// </summary>
	public static string AdjustAlphaAndFlatten(this string foregroundHex, double deltaAlpha,
		string backgroundHex = "FFFFFF")
	{
		var fg = new Unicolour(foregroundHex);
		var bg = new Unicolour(backgroundHex);

		// Calculate the new alpha
		double newAlpha = Math.Clamp(fg.Alpha.A + deltaAlpha, 0, 1);

		// Apply the new alpha to the foreground color
		var transparentFg = new Unicolour(
			ColourSpace.Rgb,
			fg.Rgb.R,
			fg.Rgb.G,
			fg.Rgb.B,
			newAlpha
		);

		// Blend over the background
		Unicolour result = transparentFg.Blend(bg, BlendMode.Normal);

		// Return the solid 6-character hex
		return result.Hex.TrimStart('#');
	}

	public static string FlattenAlpha(this string hex8, string backgroundHex = "FFFFFF")
	{
		var foreground = new Unicolour(hex8);
		var background = new Unicolour(backgroundHex);

		// Blend the foreground over the background
		Unicolour result = foreground.Blend(background, BlendMode.Normal);

		// Because the background is solid, the result is solid.
		// .Hex automatically returns a 6-character string here.
		return result.Hex.TrimStart('#');
	}

	public static string ToRgb(this string hex)
	{
		if (string.IsNullOrWhiteSpace(hex))
			throw new ArgumentException("Hex string cannot be null or empty.");

		// Remove the '#' if it exists
		hex = hex.StartsWith("#") ? hex.Substring(1) : hex;

		// Expand shorthand hex (e.g., "F00" -> "FF0000")
		if (hex.Length == 3)
		{
			hex = $"{hex[0]}{hex[0]}{hex[1]}{hex[1]}{hex[2]}{hex[2]}";
		}

		// Ensure we have a valid 6-character hex string at this point
		if (hex.Length != 6)
		{
			throw new ArgumentException("Invalid hex format. Expected 3 or 6 characters.");
		}

		// Parse the red, green, and blue components from base 16
		int r = Convert.ToInt32(hex.Substring(0, 2), 16);
		int g = Convert.ToInt32(hex.Substring(2, 2), 16);
		int b = Convert.ToInt32(hex.Substring(4, 2), 16);

		// Format and return as "rrr,ggg,bbb"
		return $"{r},{g},{b}";
	}
}