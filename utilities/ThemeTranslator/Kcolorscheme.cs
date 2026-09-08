namespace Rikai.Colorschemes;

public class Kcolorscheme : ITheme
{
	public string FilePath { get; set; }
	public ColorScheme Scheme { get; set; }

	public Kcolorscheme(ColorScheme scheme)
	{
		FilePath = Path.Combine("Kcolorscheme", $"{scheme.Name}.colors");
		Console.WriteLine(FilePath);
		Scheme = scheme;
	}

	public override string ToString()
	{
		// Background Grayscale
		string bg           = Scheme.Colors.Background.ToRgb();
		string bgAlternate  = Scheme.Colors.Background.AdjustHsv(deltaV: -0.05).ToRgb();
		string bgEdges      = Scheme.Colors.BackgroundEdges.ToRgb();
		string bgOverlay    = Scheme.Colors.BackgroundOverlay.ToRgb();
		string textFaded    = Scheme.Colors.TextFaded.ToRgb();
		string textInactive = Scheme.Colors.TextInactive.ToRgb();
		string text         = Scheme.Colors.Text.ToRgb();

		// Accents & Functional Colors
		string accent     = Scheme.Accent.Primary.ToRgb();   // Main focus/brand color
		string accentAlt  = Scheme.Accent.Secondary.ToRgb(); // Lighter selection bg
		string hoverBlue  = "255,0,255";
		string activeBlue = "0,255,0";
		string linkBlue   = "41,128,185";

		// Window Manager Specific
		const string WmActiveBlend   = "86,86,86";
		const string WmActiveFg      = "66,66,66";
		const string WmInactiveBlend = "102,102,102";


		// Status Colors
		const string NegativeRed   = "218,68,83";
		const string PositiveGreen = "39,174,96";
		const string NeutralOrange = "246,116,0";
		const string VisitedGray   = "127,140,141";

		// Special Contexts (Selection & Tooltips)
		const string SelectionLink  = "253,188,75"; // Yellow text on selection
		const string SelectionFgDim = "135,163,239";
		const string TooltipBg      = "33,33,33";

		// --------------------------------------------------------------------------------
		// 2. KCOLORSCHEME GENERATION
		// --------------------------------------------------------------------------------
		return $"""
			[ColorEffects:Disabled]
			Color={textInactive}
			ColorAmount=0
			ColorEffect=0
			ContrastAmount=0.65
			ContrastEffect=1
			IntensityAmount=0.1
			IntensityEffect=2

			[ColorEffects:Inactive]
			ChangeSelectionColor=true
			Color={textInactive}
			ColorAmount=0.025
			ColorEffect=2
			ContrastAmount=0.1
			ContrastEffect=2
			Enable=false
			IntensityAmount=0
			IntensityEffect=0

			[Colors:Button]
			BackgroundAlternate={bgAlternate}
			BackgroundNormal={bgEdges}
			DecorationFocus={accent}
			DecorationHover={hoverBlue}
			ForegroundActive={activeBlue}
			ForegroundInactive={textFaded}
			ForegroundLink={linkBlue}
			ForegroundNegative={NegativeRed}
			ForegroundNeutral={NeutralOrange}
			ForegroundNormal={text}
			ForegroundPositive={PositiveGreen}
			ForegroundVisited={VisitedGray}

			[Colors:Selection]
			BackgroundAlternate={accentAlt}
			BackgroundNormal={accent}
			DecorationFocus={bg}
			DecorationHover={hoverBlue}
			ForegroundActive=252,252,252
			ForegroundInactive={SelectionFgDim}
			ForegroundLink={SelectionLink}
			ForegroundNegative={NegativeRed}
			ForegroundNeutral={NeutralOrange}
			ForegroundNormal={bg}
			ForegroundPositive={PositiveGreen}
			ForegroundVisited=127,160,239

			[Colors:Complementary]
			BackgroundAlternate={bgAlternate}
			BackgroundNormal={bg}
			DecorationFocus={accent}
			DecorationHover={hoverBlue}
			ForegroundActive={activeBlue}
			ForegroundInactive={textFaded}
			ForegroundLink={linkBlue}
			ForegroundNegative={NegativeRed}
			ForegroundNeutral={NeutralOrange}
			ForegroundNormal={text}
			ForegroundPositive={PositiveGreen}
			ForegroundVisited={VisitedGray}

			[Colors:Tooltip]
			BackgroundAlternate={bgAlternate}
			BackgroundNormal={bg}
			DecorationFocus={accent}
			DecorationHover={hoverBlue}
			ForegroundActive={activeBlue}
			ForegroundInactive={textFaded}
			ForegroundLink={linkBlue}
			ForegroundNegative={NegativeRed}
			ForegroundNeutral={NeutralOrange}
			ForegroundNormal={text}
			ForegroundPositive={PositiveGreen}
			ForegroundVisited={VisitedGray}

			[Colors:View]
			BackgroundAlternate={bgAlternate}
			BackgroundNormal={bg}
			DecorationFocus={accent}
			DecorationHover={hoverBlue}
			ForegroundActive={accent}
			ForegroundInactive={textFaded}
			ForegroundLink={accent}
			ForegroundNegative={NegativeRed}
			ForegroundNeutral={NeutralOrange}
			ForegroundNormal={text}
			ForegroundPositive={PositiveGreen}
			ForegroundVisited={VisitedGray}

			[Colors:Window]
			BackgroundAlternate={bgAlternate}
			BackgroundNormal={bg}
			DecorationFocus={accent}
			DecorationHover={hoverBlue}
			ForegroundActive={activeBlue}
			ForegroundInactive={textFaded}
			ForegroundLink={linkBlue}
			ForegroundNegative={NegativeRed}
			ForegroundNeutral={NeutralOrange}
			ForegroundNormal={text}
			ForegroundPositive={PositiveGreen}
			ForegroundVisited={VisitedGray}

			[Colors:Header]
			BackgroundAlternate={bgAlternate}
			BackgroundNormal={bg}
			DecorationFocus={accent}
			DecorationHover={hoverBlue}
			ForegroundActive={activeBlue}
			ForegroundInactive={textFaded}
			ForegroundLink={linkBlue}
			ForegroundNegative={NegativeRed}
			ForegroundNeutral={NeutralOrange}
			ForegroundNormal={text}
			ForegroundPositive={PositiveGreen}
			ForegroundVisited={VisitedGray}

			[Colors:Header][TextInactive]
			BackgroundAlternate={bgAlternate}
			BackgroundNormal={bg}
			DecorationFocus={accent},150
			DecorationHover={hoverBlue}
			ForegroundActive={activeBlue},150
			ForegroundInactive={textFaded},150
			ForegroundLink={linkBlue}
			ForegroundNegative={NegativeRed}
			ForegroundNeutral={NeutralOrange}
			ForegroundNormal={text},150
			ForegroundPositive={PositiveGreen}
			ForegroundVisited={VisitedGray}

			[General]
			ColorScheme={Scheme.Name}
			Name={Scheme.Name}
			shadeSortColumn=false

			[KDE]
			contrast=4

			[WM]
			activeBackground={bg}
			activeBlend={WmActiveBlend}
			activeForeground={WmActiveFg}
			inactiveBackground={bgEdges}
			inactiveBlend={WmInactiveBlend}
			inactiveForeground={textFaded}
			""";
	}
}