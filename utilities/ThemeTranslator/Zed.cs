namespace Rikai.Colorschemes;

public class Zed : ITheme
{
	public string FilePath { get; set; }
	public ColorScheme Scheme { get; set; }

	public Zed(ColorScheme scheme)
	{
		FilePath = Path.Combine("Zed", "themes", $"{scheme.Name}.json");
		Scheme   = scheme;
	}

	public override string ToString()
	{
		string colors = $$"""
			{
			  "$schema": "https://zed.dev/schema/themes/v0.2.0.json",
			  "name": "{{Scheme.Name}}",
			  "author": "Rikaisuru",
			  "themes": [
			    {
			      "name": "{{Scheme.Name}}",
			      "appearance": "{{(Scheme.IsDark ? "dark" : "light")}}",
			      "style": {
			        "border": "#{{Scheme.Colors.BackgroundEdges}}",
			        "border.variant": "#{{Scheme.Colors.BackgroundEdges}}",
			        "border.focused": "#{{Scheme.Colors.HighlightHigh}}",
			        "border.selected": "#{{Scheme.Colors.Highlight}}",
			        "border.transparent": "#00000000",
			        "border.disabled": "#{{Scheme.Colors.BackgroundEdges}}80",

			        "elevated_surface.background": "#{{Scheme.Colors.BackgroundEdges}}",
			        "surface.background": "#{{Scheme.Colors.BackgroundEdges}}",
			        "background": "#{{Scheme.Colors.Background}}",

			        "element.background": "#{{Scheme.Colors.BackgroundOverlay}}",
			        "element.hover": "#{{Scheme.Ui.HoverBackground}}",
			        "element.active": "#{{Scheme.Ui.PressedBackground}}",
			        "element.selected": "#{{Scheme.Ui.SelectionBackground}}",
			        "element.disabled": "#{{Scheme.Ui.InactiveBackground}}",

			        "drop_target.background": "#{{Scheme.Colors.Highlight}}80",

			        "ghost_element.background": "#00000000",
			        "ghost_element.hover": "#{{Scheme.Ui.HoverBackground}}",
			        "ghost_element.active": "#{{Scheme.Ui.PressedBackground}}",
			        "ghost_element.selected": "#{{Scheme.Ui.SelectionBackground}}",
			        "ghost_element.disabled": "#{{Scheme.Ui.InactiveBackground}}",

			        "text": "#{{Scheme.Colors.Text}}",
			        "text.muted": "#{{Scheme.Colors.TextFaded}}",
			        "text.placeholder": "#{{Scheme.Colors.TextInactive}}",
			        "text.disabled": "#{{Scheme.Colors.TextHidden}}",
			        "text.accent": "#{{Scheme.Colors.String}}",

			        "icon": "#{{Scheme.Colors.Text}}",
			        "icon.muted": "#{{Scheme.Colors.TextFaded}}",
			        "icon.disabled": "#{{Scheme.Colors.TextInactive}}",
			        "icon.placeholder": "#{{Scheme.Colors.TextHidden}}",
			        "icon.accent": "#{{Scheme.Colors.String}}",

			        "status_bar.background": "#{{Scheme.Colors.BackgroundEdges}}",
			        "title_bar.background": "#{{Scheme.Colors.BackgroundEdges}}",
			        "title_bar.inactive_background": "#{{Scheme.Colors.Background}}",
			        "toolbar.background": "#{{Scheme.Colors.Background}}",
			        "tab_bar.background": "#{{Scheme.Colors.BackgroundEdges}}",
			        "tab.inactive_background": "#{{Scheme.Colors.BackgroundEdges}}",
			        "tab.active_background": "#{{Scheme.Colors.Background}}",
			        "search.match_background": "#{{Scheme.Ui.MatchBackground}}",

			        "panel.background": "#{{Scheme.Colors.BackgroundEdges}}",
			        "panel.focused_border": "#{{Scheme.Colors.HighlightHigh}}",
			        "pane.focused_border": "#{{Scheme.Colors.HighlightHigh}}",

			        "scrollbar.thumb.background": "#{{Scheme.Colors.TextInactive}}60",
			        "scrollbar.thumb.hover_background": "#{{Scheme.Colors.TextFaded}}80",
			        "scrollbar.thumb.border": "#{{Scheme.Colors.BackgroundEdges}}",
			        "scrollbar.track.background": "#00000000",
			        "scrollbar.track.border": "#{{Scheme.Colors.BackgroundEdges}}",

			        "editor.foreground": "#{{Scheme.Colors.Text}}",
			        "editor.background": "#{{Scheme.Colors.Background}}",
			        "editor.gutter.background": "#{{Scheme.Colors.Background}}",
			        "editor.subheader.background": "#{{Scheme.Colors.BackgroundEdges}}",
			        "editor.active_line.background": "#{{Scheme.Colors.BackgroundEdges}}66",
			        "editor.highlighted_line.background": "#{{Scheme.Colors.BackgroundOverlay}}80",
			        "editor.line_number": "#{{Scheme.Colors.TextInactive}}",
			        "editor.active_line_number": "#{{Scheme.Colors.String}}",
			        "editor.invisible": "#{{Scheme.Colors.BackgroundOverlay}}",
			        "editor.wrap_guide": "#{{Scheme.Colors.BackgroundEdges}}",
			        "editor.active_wrap_guide": "#{{Scheme.Colors.BackgroundOverlay}}",
			        "editor.document_highlight.read_background": "#{{Scheme.Colors.Highlight}}66",
			        "editor.document_highlight.write_background": "#{{Scheme.Colors.HighlightHigh}}66",

			        "terminal.background": "#{{Scheme.Console.Black}}",
			        "terminal.foreground": "#{{Scheme.Console.White}}",
			        "terminal.bright_foreground": "#{{Scheme.Console.White}}",
			        "terminal.dim_foreground": "#{{Scheme.Console.WhiteAlt}}",
			        "terminal.ansi.black": "#{{Scheme.Console.Black}}",
			        "terminal.ansi.bright_black": "#{{Scheme.Console.BlackAlt}}",
			        "terminal.ansi.red": "#{{Scheme.Console.Red}}",
			        "terminal.ansi.bright_red": "#{{Scheme.Console.RedAlt}}",
			        "terminal.ansi.green": "#{{Scheme.Console.Green}}",
			        "terminal.ansi.bright_green": "#{{Scheme.Console.GreenAlt}}",
			        "terminal.ansi.yellow": "#{{Scheme.Console.Yellow}}",
			        "terminal.ansi.bright_yellow": "#{{Scheme.Console.YellowAlt}}",
			        "terminal.ansi.blue": "#{{Scheme.Console.Blue}}",
			        "terminal.ansi.bright_blue": "#{{Scheme.Console.BlueAlt}}",
			        "terminal.ansi.magenta": "#{{Scheme.Console.Magenta}}",
			        "terminal.ansi.bright_magenta": "#{{Scheme.Console.MagentaAlt}}",
			        "terminal.ansi.cyan": "#{{Scheme.Console.Cyan}}",
			        "terminal.ansi.bright_cyan": "#{{Scheme.Console.CyanAlt}}",
			        "terminal.ansi.white": "#{{Scheme.Console.White}}",
			        "terminal.ansi.bright_white": "#{{Scheme.Console.WhiteAlt}}",

			        "link_text.hover": "#{{Scheme.Colors.Method}}",

			        "conflict": "#{{Scheme.Diff.Conflict}}",
			        "conflict.background": "#{{Scheme.Diff.Conflict}}26",
			        "conflict.border": "#{{Scheme.Diff.Conflict}}",
			        "created": "#{{Scheme.Diff.Added}}",
			        "created.background": "#{{Scheme.Diff.AddedBackground}}",
			        "created.border": "#{{Scheme.Diff.Added}}",
			        "deleted": "#{{Scheme.Diff.Deleted}}",
			        "deleted.background": "#{{Scheme.Diff.DeletedBackground}}",
			        "deleted.border": "#{{Scheme.Diff.Deleted}}",
			        "error": "#{{Scheme.Colors.Error}}",
			        "error.background": "#{{Scheme.Colors.Error}}26",
			        "error.border": "#{{Scheme.Colors.Error}}",
			        "hidden": "#{{Scheme.Colors.TextHidden}}",
			        "hidden.background": "#{{Scheme.Colors.TextHidden}}26",
			        "hidden.border": "#{{Scheme.Colors.TextHidden}}",
			        "hint": "#{{Scheme.Colors.Method}}",
			        "hint.background": "#{{Scheme.Colors.Method}}26",
			        "hint.border": "#{{Scheme.Colors.Method}}",
			        "ignored": "#{{Scheme.Diff.Ignored}}",
			        "ignored.background": "#{{Scheme.Diff.Ignored}}26",
			        "ignored.border": "#{{Scheme.Diff.Ignored}}",
			        "info": "#{{Scheme.Colors.String}}",
			        "info.background": "#{{Scheme.Colors.String}}26",
			        "info.border": "#{{Scheme.Colors.String}}",
			        "modified": "#{{Scheme.Diff.Modified}}",
			        "modified.background": "#{{Scheme.Diff.Modified}}26",
			        "modified.border": "#{{Scheme.Diff.Modified}}",
			        "predictive": "#{{Scheme.Colors.TextHidden}}",
			        "predictive.background": "#{{Scheme.Colors.BackgroundEdges}}",
			        "predictive.border": "#{{Scheme.Colors.BackgroundOverlay}}",
			        "renamed": "#{{Scheme.Colors.Field}}",
			        "renamed.background": "#{{Scheme.Colors.Field}}26",
			        "renamed.border": "#{{Scheme.Colors.Field}}",
			        "success": "#{{Scheme.Base8.Green}}",
			        "success.background": "#{{Scheme.Base8.Green}}26",
			        "success.border": "#{{Scheme.Base8.Green}}",
			        "unreachable": "#{{Scheme.Colors.TextInactive}}",
			        "unreachable.background": "#{{Scheme.Colors.TextInactive}}26",
			        "unreachable.border": "#{{Scheme.Colors.TextInactive}}",
			        "warning": "#{{Scheme.Colors.Info}}",
			        "warning.background": "#{{Scheme.Colors.Info}}26",
			        "warning.border": "#{{Scheme.Colors.Info}}",

			        "players": [
			          {
			            "cursor": "#{{Scheme.Colors.Text}}",
			            "background": "#{{Scheme.Ui.SelectionBackground}}",
			            "selection": "#{{Scheme.Ui.SelectionBackground}}99"
			          },
			          {
			            "cursor": "#{{Scheme.Colors.String}}",
			            "background": "#{{Scheme.Colors.String}}",
			            "selection": "#{{Scheme.Colors.String}}3d"
			          },
			          {
			            "cursor": "#{{Scheme.Colors.Class}}",
			            "background": "#{{Scheme.Colors.Class}}",
			            "selection": "#{{Scheme.Colors.Class}}3d"
			          },
			          {
			            "cursor": "#{{Scheme.Colors.Method}}",
			            "background": "#{{Scheme.Colors.Method}}",
			            "selection": "#{{Scheme.Colors.Method}}3d"
			          },
			          {
			            "cursor": "#{{Scheme.Colors.Numeral}}",
			            "background": "#{{Scheme.Colors.Numeral}}",
			            "selection": "#{{Scheme.Colors.Numeral}}3d"
			          },
			          {
			            "cursor": "#{{Scheme.Colors.Info}}",
			            "background": "#{{Scheme.Colors.Info}}",
			            "selection": "#{{Scheme.Colors.Info}}3d"
			          }
			        ],

			        "syntax": {
			          "attribute": {
			            "color": "#{{Scheme.Colors.Keyword}}"
			          },
			          "boolean": {
			            "color": "#{{Scheme.Colors.Info}}"
			          },
			          "comment": {
			            "color": "#{{Scheme.Colors.TextFaded}}"
			          },
			          "comment.doc": {
			            "color": "#{{Scheme.Colors.TextFaded}}"
			          },
			          "constant": {
			            "color": "#{{Scheme.Colors.Info}}"
			          },
			          "constructor": {
			            "color": "#{{Scheme.Colors.Method}}"
			          },
			          "embedded": {
			            "color": "#{{Scheme.Colors.Text}}"
			          },
			          "emphasis": {
			            "color": "#{{Scheme.Colors.String}}",
			            "font_style": "italic"
			          },
			          "emphasis.strong": {
			            "color": "#{{Scheme.Colors.String}}",
			            "font_weight": 700
			          },
			          "enum": {
			            "color": "#{{Scheme.Colors.Method}}"
			          },
			          "function": {
			            "color": "#{{Scheme.Colors.Field}}"
			          },
			          "hint": {
			            "color": "#{{Scheme.Colors.Method}}"
			          },
			          "keyword": {
			            "color": "#{{Scheme.Colors.Keyword}}"
			          },
			          "label": {
			            "color": "#{{Scheme.Colors.Method}}"
			          },
			          "link_text": {
			            "color": "#{{Scheme.Colors.Method}}"
			          },
			          "link_uri": {
			            "color": "#{{Scheme.Colors.Method}}"
			          },
			          "number": {
			            "color": "#{{Scheme.Colors.Numeral}}"
			          },
			          "operator": {
			            "color": "#{{Scheme.Colors.Class}}"
			          },
			          "predictive": {
			            "color": "#{{Scheme.Colors.TextHidden}}"
			          },
			          "preproc": {
			            "color": "#{{Scheme.Colors.Keyword}}"
			          },
			          "primary": {
			            "color": "#{{Scheme.Colors.Text}}"
			          },
			          "property": {
			            "color": "#{{Scheme.Colors.Method}}"
			          },
			          "punctuation": {
			            "color": "#{{Scheme.Colors.TextFaded}}"
			          },
			          "punctuation.bracket": {
			            "color": "#{{Scheme.Colors.TextFaded}}"
			          },
			          "punctuation.delimiter": {
			            "color": "#{{Scheme.Colors.TextFaded}}"
			          },
			          "punctuation.list_marker": {
			            "color": "#{{Scheme.Colors.TextFaded}}"
			          },
			          "punctuation.special": {
			            "color": "#{{Scheme.Colors.Class}}"
			          },
			          "string": {
			            "color": "#{{Scheme.Colors.String}}"
			          },
			          "string.escape": {
			            "color": "#{{Scheme.Colors.Keyword}}"
			          },
			          "string.regex": {
			            "color": "#{{Scheme.Colors.String}}"
			          },
			          "string.special": {
			            "color": "#{{Scheme.Colors.Keyword}}"
			          },
			          "string.special.symbol": {
			            "color": "#{{Scheme.Colors.Info}}"
			          },
			          "tag": {
			            "color": "#{{Scheme.Colors.Method}}"
			          },
			          "text.literal": {
			            "color": "#{{Scheme.Colors.Class}}"
			          },
			          "title": {
			            "color": "#{{Scheme.Colors.Text}}",
			            "font_weight": 700
			          },
			          "type": {
			            "color": "#{{Scheme.Colors.Keyword}}"
			          },
			          "variable": {
			            "color": "#{{Scheme.Colors.Text}}"
			          },
			          "variable.special": {
			            "color": "#{{Scheme.Colors.Text}}"
			          },
			          "variant": {
			            "color": "#{{Scheme.Colors.Method}}"
			          }
			        }
			      }
			    }
			  ]
			}
			""";
		return colors;
	}
}
