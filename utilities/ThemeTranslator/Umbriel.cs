namespace Rikai.Colorschemes;

public class Umbriel : ITheme
{
	public string FilePath { get; set; }
	public ColorScheme Scheme { get; set; }

	public Umbriel(ColorScheme scheme)
	{
		FilePath = Path.Combine("Umbriel", $"{scheme.Name}.toml");
		Scheme   = scheme;
	}

	public override string ToString()
	{
		string header = Scheme.Name == "Moonlight"
			? """
			# ┳┳┓      ┓•  ┓  
			# ┃┃┃┏┓┏┓┏┓┃┓┏┓┣┓╋     Rikai's Dark Colorscheme Settings
			# ┛ ┗┗┛┗┛┛┗┗┗┗┫┛┗┗
			#             ┛   
			"""
			: """
			# ┏┓┓   ┓•  ┓  
			# ┗┓┃┏┓┏┃┓┏┓┣┓╋     Rikai's Light Colorscheme Settings
			# ┗┛┛┗┗┫┗┗┗┫┛┗┗
			#      ┛   ┛   
			""";

		return header + "\n\n" +
			$"""
			[colors]
			background = "#{Scheme.Colors.Background}FF"
			text_primary = "#{Scheme.Colors.Text}FF"
			text_muted = "#{Scheme.Colors.TextFaded}FF"
			accent_primary = "#{Scheme.Accent.Primary}FF"
			accent_secondary = "#{Scheme.Accent.Secondary}FF"
			warning = "#{Scheme.Colors.Warning}FF"
			error = "#{Scheme.Colors.Error}FF"
			insert_hint = "#7FC8FF80"
			backdrop = "#00000000"
			shadow = "#0000007F"
			"""
			+ "\n\n" +
			$"""
			[colors.border]
			focused = "#{Scheme.Accent.Primary}FF"
			unfocused = "#{Scheme.Accent.Secondary}FF"
			outer = "#00000000"
			"""
			+ "\n\n" +
			"""
			[colors.overview]
			background_tint = "#00000000"
			workspace_background = "#00000000"
			badge = "#00000000"
			"""
			;
	}
}