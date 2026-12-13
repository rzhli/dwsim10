//    The welcome screen of the cross-platform interface: the sidebar, the Start page with the cards of the
//    welcome catalog, the recent files, the examples and cases, and the Learn page.
//    Copyright 2026 Daniel Wagner Oliveira de Medeiros
//
//    This file is part of DWSIM.
//
//    DWSIM is free software: you can redistribute it and/or modify
//    it under the terms of the GNU General Public License as published by
//    the Free Software Foundation, either version 3 of the License, or
//    (at your option) any later version.
//
//    DWSIM is distributed in the hope that it will be useful,
//    but WITHOUT ANY WARRANTY; without even the implied warranty of
//    MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//    GNU General Public License for more details.
//
//    You should have received a copy of the GNU General Public License
//    along with DWSIM.  If not, see <http://www.gnu.org/licenses/>.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using DWSIM.Localization;
using DWSIM.SharedClasses;
using DWSIM.SharedClasses.Welcome;
using DWSIM.UI.Shared.Avalonia;

namespace DWSIM.UI.Desktop.Avalonia;

public partial class MainWindow
{
    internal enum WelcomePageKind { Start, Recent, Examples, Learn }

    internal const string PatreonJoinUrl = "https://www.patreon.com/join/dwsim";

    private WelcomePageKind _welcomePage = WelcomePageKind.Start;
    private readonly List<(WelcomePageKind Page, Border Item, TextBlock Text)> _welcomeNav = new();
    private AvaloniaWelcomeContext? _welcomeContext;
    private TextBlock? _membershipLine;
    private TextBlock? _editionLine;

    // the examples page: what the chips select, and the lists it shows
    private string? _exIndustry;
    private string? _exStudy;
    private int _exSource; // 0 all, 1 installed samples, 2 Case Library
    private List<string>? _samples;
    private List<CaseLibraryFlowsheet>? _cases;
    private string? _casesNote;
    private bool _casesLoading = true;
    private WrapPanel? _examplesGrid;
    private TextBlock? _examplesNote;
    private Border? _selectedTile;

    private static readonly Dictionary<string, Bitmap?> PreviewCache = new(StringComparer.OrdinalIgnoreCase);
    private static readonly SemaphoreSlim PreviewGate = new(3);
    private static readonly System.Net.Http.HttpClient PreviewHttp = new() { Timeout = TimeSpan.FromSeconds(20) };

    private static double Px(double points) => UiScale.Font(points * 4.0 / 3.0);
    private static double S(double size) => UiScale.Size(size);

    /// <summary>
    /// Loads the assemblies of the unit-operation folder, which a flowsheet otherwise loads only when it starts, so that
    /// the welcome screen finds the card handlers inside them (the flare and the fire water cards of the Pipe Network).
    /// </summary>
    private static void PreloadUnitOperations()
    {
        try
        {
            var dir = Path.Combine(Path.GetDirectoryName(typeof(DWSIM.SharedClasses.Utility).Assembly.Location) ?? AppContext.BaseDirectory, "unitops");
            if (!Directory.Exists(dir)) return;
            var loaded = new HashSet<string>(AppDomain.CurrentDomain.GetAssemblies().Where(a => !a.IsDynamic).Select(a => a.GetName().Name ?? ""), StringComparer.OrdinalIgnoreCase);
            foreach (var file in Directory.GetFiles(dir, "*.dll", SearchOption.TopDirectoryOnly))
            {
                if (loaded.Contains(Path.GetFileNameWithoutExtension(file))) continue;
                try { System.Reflection.Assembly.LoadFrom(file); }
                catch (Exception ex) { Console.WriteLine("Loading the unit operations for the welcome screen: " + ex.Message); }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Loading the unit operations for the welcome screen: " + ex.Message);
        }
    }

    private void InitializeWelcome()
    {
        // the sidebar and the details panel grow with the scaling of the interface, as their texts do
        WelcomeRoot.ColumnDefinitions[0].Width = new GridLength(S(232));
        WelcomeDetails.Width = S(380);
        DetailsTitle.FontSize = UiScale.Font(20);
        DetailsComments.LineHeight = UiScale.Font(18);
        _welcomeContext = new AvaloniaWelcomeContext(this);
        AvaloniaWelcomeHandlers.Register(this);
        // the extensions open the New Simulation wizard of this interface through the global settings
        DWSIM.GlobalSettings.Settings.ShowNewSimulationWizard = (owner, flowsheet) =>
            flowsheet is DWSIM.Interfaces.IFlowsheet fs ? NewSimulationActions.RunAsync(owner as Window ?? this, fs, false) : Task.CompletedTask;
        // and their own wizards, from a menu of the flowsheet
        DWSIM.GlobalSettings.Settings.ShowWelcomeWizard = (owner, wizard) =>
            wizard is DWSIM.Interfaces.WelcomeWizard w ? WelcomeWizardWindow.RunAsync(owner as Window ?? this, w) : Task.FromResult(false);
        PreloadUnitOperations();

        WelcomeSidebar.Child = BuildWelcomeSidebar();
        Utility.UserAccessLevelChanged += OnUserAccessLevelChanged;
        Closed += (_, _) => Utility.UserAccessLevelChanged -= OnUserAccessLevelChanged;

        ShowWelcomePage(WelcomePageKind.Start);
        LoadCaseLibraryFlowsheets();
    }

    private void OnUserAccessLevelChanged(object? sender, EventArgs e)
    {
        Dispatcher.UIThread.Post(() =>
        {
            UpdateMembershipLine();
            if (_welcomePage == WelcomePageKind.Start) ShowWelcomePage(WelcomePageKind.Start);
        });
    }

    /// <summary>Shows a page of the welcome screen. The details panel shows only on the pages that list files.</summary>
    internal void ShowWelcomePage(WelcomePageKind page)
    {
        _welcomePage = page;
        _selectedTile = null;
        _examplesGrid = null;
        _examplesNote = null;
        foreach (var (p, item, text) in _welcomeNav)
        {
            var selected = p == page;
            item.Background = selected ? Brush("#2B3746") : Brushes.Transparent;
            item.BorderBrush = selected ? Brush("#3B82F6") : Brushes.Transparent;
            text.Foreground = selected ? Brushes.White : Brush("#D6DCE4");
            text.FontWeight = selected ? FontWeight.SemiBold : FontWeight.Normal;
        }

        ClearDetails();
        WelcomeDetails.IsVisible = page == WelcomePageKind.Recent || page == WelcomePageKind.Examples;
        WelcomePage.Content = page switch
        {
            WelcomePageKind.Recent => BuildRecentPage(),
            WelcomePageKind.Examples => BuildExamplesPage(),
            WelcomePageKind.Learn => BuildLearnPage(),
            _ => BuildStartPage()
        };
        WelcomePageScroll.Offset = default;
    }

    /// <summary>Shows the Examples and Cases page with the given kind of study selected.</summary>
    internal void ShowExamples(string? study)
    {
        _exIndustry = null;
        _exStudy = study;
        _exSource = 0;
        ShowWelcomePage(WelcomePageKind.Examples);
    }

    private void RefreshWelcomeRecentFiles()
    {
        if (_welcomeNav.Count == 0) return;
        if (_welcomePage == WelcomePageKind.Start || _welcomePage == WelcomePageKind.Recent)
            ShowWelcomePage(_welcomePage);
    }

    // -------------------------------------------------------------------------
    // Sidebar
    // -------------------------------------------------------------------------

    private Control BuildWelcomeSidebar()
    {
        var root = new DockPanel { LastChildFill = false };

        // the logo, the name and the version
        var top = new StackPanel { Margin = new Thickness(20, 20, 20, 0), Spacing = 6 };
        var nameRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
        nameRow.Children.Add(LogoImage());
        // the name of the product, and in the Patreon Edition its full name on two lines, centred on the logo
        var name = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        name.Children.Add(new TextBlock
        {
            Text = "DWSIM",
            FontSize = Px(15),
            FontWeight = FontWeight.SemiBold,
            Foreground = Brushes.White
        });
        _editionLine = new TextBlock
        {
            Text = "Patreon Edition",
            FontSize = Px(10.5),
            FontWeight = FontWeight.SemiBold,
            Foreground = Brushes.White,
            IsVisible = false
        };
        name.Children.Add(_editionLine);
        nameRow.Children.Add(name);
        top.Children.Add(nameRow);
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        top.Children.Add(new TextBlock
        {
            Text = L10n.T("Version {0}", version != null ? version.ToString(3) : ""),
            FontSize = Px(8.5),
            Foreground = Brush("#9AA5B4")
        });
        DockPanel.SetDock(top, global::Avalonia.Controls.Dock.Top);
        root.Children.Add(top);

        var nav = new StackPanel { Margin = new Thickness(0, 24, 0, 0) };
        nav.Children.Add(NavItem(WelcomePageKind.Start, L10n.T("Start Page"), Glyphs.Home));
        nav.Children.Add(NavItem(WelcomePageKind.Recent, L10n.T("Recent Files"), Glyphs.Clock));
        nav.Children.Add(NavItem(WelcomePageKind.Examples, L10n.T("Examples and Cases"), Glyphs.Grid));
        nav.Children.Add(NavItem(WelcomePageKind.Learn, L10n.T("Learn"), Glyphs.Book));
        DockPanel.SetDock(nav, global::Avalonia.Controls.Dock.Top);
        root.Children.Add(nav);

        // the membership, and the comparison of the levels
        var bottom = new StackPanel { Margin = new Thickness(20), Spacing = 4 };
        _membershipLine = new TextBlock { FontSize = Px(9), Foreground = Brush("#9AA5B4"), TextWrapping = TextWrapping.Wrap };
        bottom.Children.Add(_membershipLine);
        var compare = LinkButton(L10n.T("Compare membership levels"), Brush("#7FB2FF"), Px(9));
        compare.Click += (_, _) => ShowLevelComparison();
        bottom.Children.Add(compare);
        DockPanel.SetDock(bottom, global::Avalonia.Controls.Dock.Bottom);
        root.Children.Add(bottom);
        UpdateMembershipLine();

        return root;
    }

    private void UpdateMembershipLine()
    {
        if (_editionLine != null) _editionLine.IsVisible = WelcomeCatalog.IsPatreonEdition();
        if (_membershipLine == null) return;
        if (Utility.UserAccessLevel == null)
        {
            _membershipLine.IsVisible = false;
            return;
        }
        var level = Utility.GetUserAccessLevel();
        _membershipLine.Text = level > 0 ? L10n.T("Level {0} Supporter", level) : L10n.T("Free edition");
        _membershipLine.IsVisible = true;
    }

    /// <summary>Shows the comparison of the membership levels, or the Patreon page in the open edition.</summary>
    internal void ShowLevelComparison()
    {
        var show = Utility.ShowLevelComparison;
        if (show != null)
        {
            try { show(this); return; }
            catch { }
        }
        OpenUrl(PatreonJoinUrl);
    }

    private Control NavItem(WelcomePageKind page, string text, string glyph)
    {
        var label = new TextBlock
        {
            Text = text,
            FontSize = Px(10),
            Foreground = Brush("#D6DCE4"),
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 12, VerticalAlignment = VerticalAlignment.Center };
        row.Children.Add(StrokeIcon(glyph, 18, Brush("#D6DCE4")));
        row.Children.Add(label);
        var item = new Border
        {
            Height = S(40),
            Padding = new Thickness(17, 0, 12, 0),
            BorderThickness = new Thickness(3, 0, 0, 0),
            BorderBrush = Brushes.Transparent,
            Background = Brushes.Transparent,
            Cursor = new Cursor(StandardCursorType.Hand),
            Child = row
        };
        item.PointerEntered += (_, _) => { if (_welcomePage != page) item.Background = Brush("#253141"); };
        item.PointerExited += (_, _) => { if (_welcomePage != page) item.Background = Brushes.Transparent; };
        item.PointerReleased += (_, e) => { if (e.InitialPressMouseButton == MouseButton.Left) ShowWelcomePage(page); };
        _welcomeNav.Add((page, item, label));
        return item;
    }

    private static Control LogoImage()
    {
        try
        {
            using var s = AssetLoader.Open(new Uri("avares://DWSIM.UI.Desktop.Avalonia/Assets/dwsim.ico"));
            return new Image { Source = new Bitmap(s), Width = S(36), Height = S(36), VerticalAlignment = VerticalAlignment.Center };
        }
        catch
        {
            return new Border { Width = S(36), Height = S(36), CornerRadius = new CornerRadius(8), Background = Brush("#3B82F6") };
        }
    }

    // -------------------------------------------------------------------------
    // Page header
    // -------------------------------------------------------------------------

    private Control PageHeader(string title, string subtitle, Control? right = null)
    {
        var panel = new StackPanel { Spacing = 4, Margin = new Thickness(0, 0, 0, 20) };
        // the title and the controls on its right share one row, so their vertical centres line up
        var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        var titleBlock = new TextBlock
        {
            Text = title,
            FontSize = Px(20),
            FontWeight = FontWeight.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap
        };
        Dyn(titleBlock, TextBlock.ForegroundProperty, "WelcomeTitleForeground");
        row.Children.Add(titleBlock);
        if (right != null)
        {
            right.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(right, 1);
            row.Children.Add(right);
        }
        panel.Children.Add(row);
        var sub = new TextBlock { Text = subtitle, FontSize = Px(10.5), TextWrapping = TextWrapping.Wrap };
        Dyn(sub, TextBlock.ForegroundProperty, "WelcomeSubtitleForeground");
        panel.Children.Add(sub);
        return panel;
    }

    private static TextBlock SectionLabel(string text, double points)
    {
        var tb = new TextBlock { Text = text, FontSize = Px(points), FontWeight = FontWeight.SemiBold, VerticalAlignment = VerticalAlignment.Center };
        Dyn(tb, TextBlock.ForegroundProperty, "WelcomeTitleForeground");
        return tb;
    }

    // -------------------------------------------------------------------------
    // Start page
    // -------------------------------------------------------------------------

    private Control BuildStartPage()
    {
        var page = new StackPanel();

        var open = new Button { Content = L10n.T("Open..."), Padding = new Thickness(16, 6), Cursor = new Cursor(StandardCursorType.Hand) };
        open.Classes.Add("dialog");
        open.Click += async (_, _) => await OpenFileDialogAsync();
        var welcome = WelcomeCatalog.IsPatreonEdition() ? L10n.T("Welcome to DWSIM Patreon Edition") : L10n.T("Welcome to DWSIM");
        page.Children.Add(PageHeader(welcome, L10n.T("What do you want to do?"), open));

        // the recent files, in one row
        var recent = RecentFilesManager.Load();
        if (recent.Count > 0)
        {
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), Margin = new Thickness(0, 0, 0, 10) };
            row.Children.Add(SectionLabel(L10n.T("Recent Files"), 11));
            var all = LinkButton(L10n.T("See all"), null, Px(9.5));
            all.VerticalAlignment = VerticalAlignment.Center;
            all.Click += (_, _) => ShowWelcomePage(WelcomePageKind.Recent);
            Grid.SetColumn(all, 2);
            row.Children.Add(all);
            page.Children.Add(row);

            var strip = new FitRowPanel { Spacing = S(14), ClipToBounds = true };
            foreach (var path in recent.Take(6))
            {
                var p = path;
                strip.Children.Add(RecentTile(p, () => OpenFlowsheetFile(p), null));
            }
            page.Children.Add(strip);
        }

        // the cards, by group
        var cards = WelcomeCatalog.Cards();
        var host = DWSIM.SharedClasses.Welcome.WelcomeHost.Avalonia;
        bool first = true;
        foreach (var group in WelcomeGroup.Order)
        {
            var visible = cards.Where(c => c.Group == group)
                               .Select(c => (Card: c, State: WelcomeCatalog.GetState(c, host)))
                               .Where(x => x.State != WelcomeCardState.Hidden).ToList();
            if (visible.Count == 0) continue;
            var title = SectionLabel(WelcomeGroup.Title(group), 12.5);
            title.Margin = new Thickness(0, first && recent.Count == 0 ? 0 : 26, 0, 10);
            first = false;
            page.Children.Add(title);
            var wrap = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = S(16), LineSpacing = S(16) };
            foreach (var (card, state) in visible)
                wrap.Children.Add(CardControl(card, state));
            page.Children.Add(wrap);
        }
        return page;
    }

    private Control CardControl(WelcomeCard card, WelcomeCardState state)
    {
        var picture = new Panel { Height = S(162) };
        var file = WelcomeCatalog.PicturePath(card, RenderScaling);
        Bitmap? bmp = null;
        if (file != null)
        {
            try { bmp = new Bitmap(file); } catch { }
        }
        if (bmp != null)
            picture.Children.Add(new Image { Source = bmp, Stretch = Stretch.UniformToFill });
        else
            picture.Children.Add(Placeholder(card));

        var titleBlock = new TextBlock
        {
            Text = card.Title,
            FontSize = Px(11),
            FontWeight = FontWeight.SemiBold,
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        Dyn(titleBlock, TextBlock.ForegroundProperty, "WelcomeTitleForeground");
        var desc = new TextBlock
        {
            Text = card.Description,
            FontSize = Px(9),
            TextWrapping = TextWrapping.Wrap,
            TextTrimming = TextTrimming.CharacterEllipsis,
            MaxLines = 3,
            LineHeight = Px(9) * 1.35
        };
        Dyn(desc, TextBlock.ForegroundProperty, "WelcomeTextForeground");
        var text = new StackPanel { Margin = new Thickness(14), Spacing = 6 };
        text.Children.Add(titleBlock);
        text.Children.Add(desc);
        ToolTip.SetTip(text, card.Description);

        if (state == WelcomeCardState.NeedsPatreonEdition)
        {
            picture.Opacity = 0.6;
            text.Opacity = 0.6;
        }

        var grid = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
        grid.Children.Add(picture);
        Grid.SetRow(text, 1);
        grid.Children.Add(text);

        var badge = CardBadge(card, state);
        if (badge != null) grid.Children.Add(badge);

        var border = new Border
        {
            Width = S(288),
            Height = S(262),
            CornerRadius = new CornerRadius(10),
            BorderThickness = new Thickness(1),
            ClipToBounds = true,
            Cursor = new Cursor(StandardCursorType.Hand),
            Child = grid,
            Tag = card.Id
        };
        Dyn(border, Border.BackgroundProperty, "WelcomeCardBackground");
        Dyn(border, Border.BorderBrushProperty, "WelcomeCardBorder");
        HoverEffect(border, shadow: true);
        border.PointerReleased += (_, e) =>
        {
            if (e.InitialPressMouseButton == MouseButton.Left) OnWelcomeCardClicked(card);
        };
        return border;
    }

    private static Control? CardBadge(WelcomeCard card, WelcomeCardState state)
    {
        string text;
        IBrush back;
        bool locked = false;
        switch (state)
        {
            case WelcomeCardState.Available when card.RequiredLevel > 0:
                text = L10n.T("L{0}", card.RequiredLevel);
                back = Brush("#2563EB");
                break;
            case WelcomeCardState.Locked:
                text = L10n.T("L{0}", card.RequiredLevel);
                back = Brush("#D97706");
                locked = true;
                break;
            case WelcomeCardState.NeedsPatreonEdition:
                text = L10n.T("Patreon Edition");
                back = Brush("#6B7280");
                break;
            default:
                return null;
        }
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4, VerticalAlignment = VerticalAlignment.Center };
        if (locked) row.Children.Add(FillIcon(Glyphs.Lock, 11, Brushes.White));
        row.Children.Add(new TextBlock
        {
            Text = text,
            FontSize = Px(8.5),
            FontWeight = FontWeight.SemiBold,
            Foreground = Brushes.White,
            VerticalAlignment = VerticalAlignment.Center
        });
        return new Border
        {
            Height = S(22),
            CornerRadius = new CornerRadius(11),
            Padding = new Thickness(8, 0),
            Background = back,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(10),
            Child = row
        };
    }

    private static Control Placeholder(WelcomeCard card)
    {
        var (top, bottom) = card.Group switch
        {
            WelcomeGroup.SafetyRelief => ("#B91C1C", "#F97316"),
            WelcomeGroup.FlowProduction => ("#0E7490", "#22D3EE"),
            WelcomeGroup.Operation => ("#6D28D9", "#A78BFA"),
            WelcomeGroup.Data => ("#047857", "#34D399"),
            _ => ("#1D4ED8", "#60A5FA")
        };
        var gradient = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops = { new GradientStop(Color.Parse(top), 0), new GradientStop(Color.Parse(bottom), 1) }
        };
        var (glyph, filled) = Glyphs.ForCard(card.Id);
        var icon = filled ? FillIcon(glyph, 48, Brushes.White) : StrokeIcon(glyph, 48, Brushes.White, 2.2);
        icon.Opacity = 0.85;
        icon.HorizontalAlignment = HorizontalAlignment.Center;
        icon.VerticalAlignment = VerticalAlignment.Center;
        return new Border { Background = gradient, Child = icon };
    }

    private async void OnWelcomeCardClicked(WelcomeCard card)
    {
        var host = DWSIM.SharedClasses.Welcome.WelcomeHost.Avalonia;
        switch (WelcomeCatalog.GetState(card, host))
        {
            case WelcomeCardState.Available:
                var handler = WelcomeCatalog.GetHandler(card.Id, host);
                if (handler == null || _welcomeContext == null) return;
                try
                {
                    await handler.RunAsync(_welcomeContext);
                }
                catch (Exception ex)
                {
                    await ConfirmAsync(card.Title, L10n.T("The action of this card failed: {0}", ex.Message), okOnly: true);
                }
                break;
            case WelcomeCardState.Locked:
                ShowLevelComparison();
                break;
            case WelcomeCardState.NeedsPatreonEdition:
                OpenUrl(PatreonJoinUrl);
                break;
        }
    }

    // -------------------------------------------------------------------------
    // Recent Files page
    // -------------------------------------------------------------------------

    private Control BuildRecentPage()
    {
        var page = new StackPanel();
        page.Children.Add(PageHeader(L10n.T("Recent Files"), L10n.T("Simulations you opened recently")));
        var recent = RecentFilesManager.Load();
        if (recent.Count == 0)
        {
            var none = new TextBlock { Text = L10n.T("You haven't opened any simulation yet."), FontSize = Px(9.5) };
            Dyn(none, TextBlock.ForegroundProperty, "WelcomeMutedForeground");
            page.Children.Add(none);
            return page;
        }
        var wrap = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = S(14), LineSpacing = S(14) };
        foreach (var path in recent)
        {
            var p = path;
            Border? tile = null;
            tile = (Border)RecentTile(p, () => OpenFlowsheetFile(p), () =>
            {
                SelectTile(tile!);
                SetOpenButton(L10n.T("Open"), () => OpenFlowsheetFile(p));
                ShowDetails(Path.GetFileNameWithoutExtension(p), () => FlowsheetFileInfo.Read(p));
            });
            wrap.Children.Add(tile);
        }
        page.Children.Add(wrap);
        return page;
    }

    /// <summary>
    /// A tile of a recent file. Without <paramref name="select"/>, a click opens the file; with it, a click
    /// selects the tile and a double click opens the file.
    /// </summary>
    private Control RecentTile(string path, Action open, Action? select)
    {
        var date = "";
        try { date = L10n.T("modified {0}", File.GetLastWriteTime(path).ToShortDateString()); } catch { }
        return Tile(S(196), S(110), Path.GetFileNameWithoutExtension(path), 1, date, null,
                    Path.GetExtension(path), () => LoadFilePreview(path), open, select, path);
    }

    // -------------------------------------------------------------------------
    // Examples and Cases page
    // -------------------------------------------------------------------------

    private Control BuildExamplesPage()
    {
        var page = new StackPanel();
        page.Children.Add(PageHeader(L10n.T("Examples and Cases"), L10n.T("Samples installed with DWSIM and cases of the online Case Library")));

        var industries = new List<(string Text, string? Value)> { (L10n.T("All industries"), null) };
        industries.AddRange(PaletteIndustry.Order.Select(i => (L10n.T(i), (string?)i)));
        page.Children.Add(ChipRow(industries, () => _exIndustry, v => _exIndustry = v));

        var studies = new List<(string Text, string? Value)> { (L10n.T("All studies"), null) };
        studies.AddRange(StudyType.Order.Select(s => (StudyType.Title(s), (string?)s)));
        var studyRow = ChipRow(studies, () => _exStudy, v => _exStudy = v);
        studyRow.Margin = new Thickness(0, 8, 0, 0);
        page.Children.Add(studyRow);

        var sources = new List<(string Text, string? Value)>
        {
            (L10n.T("All"), "0"), (L10n.T("Installed samples"), "1"), (L10n.T("Case Library"), "2")
        };
        var sourceChips = ChipRow(sources, () => _exSource.ToString(), v => _exSource = int.Parse(v ?? "0"));
        var links = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16, VerticalAlignment = VerticalAlignment.Center };
        var repo = LinkButton(L10n.T("Browse the repository"), null, Px(9));
        repo.Click += (_, _) => OpenUrl("https://github.com/DanWBR/dwsim-case-library");
        var contribute = LinkButton(L10n.T("Contribute a case"), null, Px(9));
        contribute.Click += (_, _) => OpenUrl("https://github.com/DanWBR/dwsim-case-library/blob/main/CONTRIBUTING.md");
        links.Children.Add(repo);
        links.Children.Add(contribute);
        // the chips and the links share one row, so their vertical centres line up; the links go under the
        // chips when the page is too narrow for both
        var sourceRow = new SplitRowPanel { Gap = S(24), Margin = new Thickness(0, 8, 0, 0) };
        sourceRow.Children.Add(sourceChips);
        sourceRow.Children.Add(links);
        page.Children.Add(sourceRow);

        _examplesNote = new TextBlock { FontSize = Px(8.5), Margin = new Thickness(0, 14, 0, 0), TextWrapping = TextWrapping.Wrap, IsVisible = false };
        Dyn(_examplesNote, TextBlock.ForegroundProperty, "WelcomeMutedForeground");
        page.Children.Add(_examplesNote);

        _examplesGrid = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = S(14), LineSpacing = S(14), Margin = new Thickness(0, 14, 0, 0) };
        page.Children.Add(_examplesGrid);
        FillExamples();
        return page;
    }

    private WrapPanel ChipRow(List<(string Text, string? Value)> items, Func<string?> get, Action<string?> set)
    {
        var row = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = S(6), LineSpacing = S(6) };
        var chips = new List<(Border Chip, TextBlock Text, string? Value)>();
        void Paint()
        {
            foreach (var (chip, text, value) in chips)
            {
                var selected = value == get();
                if (selected)
                {
                    chip.Background = Brush("#2563EB");
                    chip.BorderBrush = Brush("#2563EB");
                    text.Foreground = Brushes.White;
                }
                else
                {
                    Dyn(chip, Border.BackgroundProperty, "WelcomeCardBackground");
                    Dyn(chip, Border.BorderBrushProperty, "WelcomeChipBorder");
                    Dyn(text, TextBlock.ForegroundProperty, "WelcomeChipForeground");
                }
            }
        }
        foreach (var (label, value) in items)
        {
            var text = new TextBlock { Text = label, FontSize = Px(9), VerticalAlignment = VerticalAlignment.Center };
            var chip = new Border
            {
                Height = S(28),
                Padding = new Thickness(14, 0),
                CornerRadius = new CornerRadius(14),
                BorderThickness = new Thickness(1),
                Cursor = new Cursor(StandardCursorType.Hand),
                Child = text
            };
            var v = value;
            chip.PointerReleased += (_, e) =>
            {
                if (e.InitialPressMouseButton != MouseButton.Left) return;
                set(v);
                Paint();
                FillExamples();
            };
            chips.Add((chip, text, value));
            row.Children.Add(chip);
        }
        Paint();
        return row;
    }

    private void FillExamples()
    {
        if (_examplesGrid == null) return;
        _examplesGrid.Children.Clear();
        _selectedTile = null;
        ClearDetails();

        var notes = new List<string>();
        int count = 0;

        if (_exSource != 2)
        {
            _samples ??= SafeListSamples();
            foreach (var file in _samples)
            {
                var info = WelcomeExamples.ForSample(file);
                if (!Matches(info)) continue;
                _examplesGrid.Children.Add(SampleTile(file, info));
                count++;
            }
        }

        if (_exSource != 1)
        {
            if (_casesLoading) notes.Add(L10n.T("Loading the cases of the DWSIM Case Library..."));
            else if (_casesNote != null) notes.Add(_casesNote);
            foreach (var c in _cases ?? new List<CaseLibraryFlowsheet>())
            {
                var info = WelcomeExamples.ForCase(c.Path);
                if (!Matches(info)) continue;
                _examplesGrid.Children.Add(CaseTile(c, info));
                count++;
            }
        }

        if (count == 0 && !(_casesLoading && _exSource == 2))
            notes.Add(L10n.T("There aren't any examples for this selection."));
        if (_examplesNote != null)
        {
            _examplesNote.Text = string.Join("  ", notes);
            _examplesNote.IsVisible = notes.Count > 0;
        }
    }

    private bool Matches(ExampleInfo info) =>
        (_exIndustry == null || info.IsIn(_exIndustry)) && (_exStudy == null || info.Study == _exStudy);

    /// <summary>The samples, the simulations first, then the depressurization cases and the regression cases, which don't have a picture.</summary>
    private static List<string> SafeListSamples()
    {
        try
        {
            return WelcomeExamples.ListSamples()
                .OrderBy(f => Path.GetExtension(f).ToLowerInvariant() switch { ".dwrsd" => 2, ".dwdep" => 1, _ => 0 })
                .ToList();
        }
        catch { return new List<string>(); }
    }

    private static string TagLine(ExampleInfo info, bool caseLibrary)
    {
        var parts = new List<string>();
        if (!string.IsNullOrEmpty(info.Industry)) parts.Add(L10n.T(info.Industry));
        parts.Add(StudyType.Title(info.Study));
        if (caseLibrary) parts.Add(L10n.T("Case Library"));
        return string.Join(" · ", parts);
    }

    private Control SampleTile(string file, ExampleInfo info)
    {
        var ext = Path.GetExtension(file).ToLowerInvariant();
        // a depressurization case shows the picture and the details of the simulation it opens with
        var shown = ext == ".dwdep" ? WelcomeExamples.DepressurizationFlowsheet(file) ?? file : file;
        Border? tile = null;
        Action open = () => OpenSample(file);
        tile = Tile(S(232), S(130), Path.GetFileNameWithoutExtension(file), 2, TagLine(info, false), null,
                    ext, () => LoadFilePreview(shown), open, () =>
                    {
                        SelectTile(tile!);
                        SetOpenButton(L10n.T("Open"), open);
                        ShowDetails(Path.GetFileNameWithoutExtension(file), () => FlowsheetFileInfo.Read(shown));
                    }, file);
        return tile;
    }

    private Control CaseTile(CaseLibraryFlowsheet c, ExampleInfo info)
    {
        var missing = c.MissingComponents.Count > 0;
        Border? tile = null;
        Action open = () => OpenCaseLibraryFlowsheet(c);
        tile = Tile(S(232), S(130), c.Title, 2,
                    missing ? L10n.T("Needs DWSIM Patreon Edition") : TagLine(info, true),
                    missing ? Brush("#B45309") : null,
                    Path.GetExtension(c.DownloadUrl), () => LoadUrlPreview(c.PreviewUrl), open, () =>
                    {
                        SelectTile(tile!);
                        SetOpenButton(L10n.T("Download and Open"), open);
                        ShowDetails(c.Title, () => FlowsheetFileInfo.ReadCaseLibrary(c));
                    }, null);
        return tile;
    }

    /// <summary>Opens a sample: a simulation as a document, a depressurization case with its simulation and the tool, a regression case in the regression tool.</summary>
    private async void OpenSample(string file)
    {
        switch (Path.GetExtension(file).ToLowerInvariant())
        {
            case ".dwdep":
                var sim = WelcomeExamples.DepressurizationFlowsheet(file);
                if (sim == null)
                {
                    await ConfirmAsync(L10n.T("Depressurization Study"), L10n.T("The simulation of this depressurization case wasn't found next to it."), okOnly: true);
                    return;
                }
                var view = await OpenFlowsheetFileAsync(sim);
                view?.ShowDepressurization();
                break;
            case ".dwrsd":
                var regression = AddDocument("");
                await regression.NewWithoutWizardAsync();
                regression.ShowDataRegression(file);
                break;
            default:
                OpenFlowsheetFile(file);
                break;
        }
    }

    /// <summary>
    /// Reads the index of the Case Library in the background. The Examples and Cases page shows the cases
    /// when the index arrives.
    /// </summary>
    private async void LoadCaseLibraryFlowsheets()
    {
        _casesLoading = true;
        try
        {
            // the list, or the copy from last time when the Case Library cannot be reached (note says so)
            string? note = null;
            var list = await Task.Run(() => CaseLibraryFlowsheets.GetCaseLibraryFlowsheets(ref note));
            _cases = list ?? new List<CaseLibraryFlowsheet>();
            _casesNote = _cases.Count == 0 ? L10n.T("The DWSIM Case Library didn't return any cases.") : note;
        }
        catch (Exception ex)
        {
            _cases = new List<CaseLibraryFlowsheet>();
            // the message names what failed and why
            _casesNote = ex.Message;
        }
        _casesLoading = false;
        if (_welcomePage == WelcomePageKind.Examples && _examplesGrid != null && WelcomeRoot.IsVisible) FillExamples();
    }

    // -------------------------------------------------------------------------
    // Learn page
    // -------------------------------------------------------------------------

    private Control BuildLearnPage()
    {
        var page = new StackPanel();
        page.Children.Add(PageHeader(L10n.T("Learn"), L10n.T("Guides, tutorials and references")));
        var wrap = new WrapPanel { Orientation = Orientation.Horizontal, ItemSpacing = S(14), LineSpacing = S(14) };
        wrap.Children.Add(LearnTile(Glyphs.Document, L10n.T("User Guide (PDF)"), L10n.T("The complete guide, in the language of the interface when it is available."), OpenUserGuidePdf));
        wrap.Children.Add(LearnTile(Glyphs.Globe, L10n.T("User Guide (HTML)"), L10n.T("The same guide as pages you can search."), OpenUserGuide));
        wrap.Children.Add(LearnTile(Glyphs.Play, L10n.T("Online Tutorials"), L10n.T("Step-by-step tutorials, from the basics to complete plants."), () => OpenUrl("https://dwsim.org/tutorials/")));
        wrap.Children.Add(LearnTile(Glyphs.Code, L10n.T("API Documentation"), L10n.T("Classes and methods for automation and scripting."), () => OpenUrl("https://dwsim.org/help/api/")));
        wrap.Children.Add(LearnTile(Glyphs.Book, L10n.T("Literature"), L10n.T("Papers and books that use or describe DWSIM."), () => OpenUrl("https://dwsim.org/wiki/index.php?title=Literature")));
        wrap.Children.Add(LearnTile(Glyphs.Heart, L10n.T("Support the Project"), L10n.T("Become a patron and help keep DWSIM free and open source."), () => OpenUrl(PatreonJoinUrl)));
        page.Children.Add(wrap);
        return page;
    }

    private Control LearnTile(string glyph, string title, string description, Action open)
    {
        var circle = new Border
        {
            Width = S(44),
            Height = S(44),
            CornerRadius = new CornerRadius(22),
            VerticalAlignment = VerticalAlignment.Center,
            Child = new Panel { Children = { StrokeIcon(glyph, 24, Brush("#2563EB"), 1.8) } }
        };
        Dyn(circle, Border.BackgroundProperty, "WelcomeIconCircle");
        if (circle.Child is Panel pnl) foreach (var c in pnl.Children) { c.HorizontalAlignment = HorizontalAlignment.Center; c.VerticalAlignment = VerticalAlignment.Center; }

        var t = new TextBlock { Text = title, FontSize = Px(10.5), FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
        Dyn(t, TextBlock.ForegroundProperty, "WelcomeTitleForeground");
        var d = new TextBlock { Text = description, FontSize = Px(9), TextWrapping = TextWrapping.Wrap, TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 2 };
        Dyn(d, TextBlock.ForegroundProperty, "WelcomeMutedForeground");
        ToolTip.SetTip(d, description);
        var texts = new StackPanel { Spacing = 3, VerticalAlignment = VerticalAlignment.Center };
        texts.Children.Add(t);
        texts.Children.Add(d);

        var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), Margin = new Thickness(16, 0) };
        grid.Children.Add(circle);
        texts.Margin = new Thickness(14, 0, 0, 0);
        Grid.SetColumn(texts, 1);
        grid.Children.Add(texts);

        var border = new Border
        {
            Width = S(360),
            Height = S(76),
            CornerRadius = new CornerRadius(10),
            BorderThickness = new Thickness(1),
            Cursor = new Cursor(StandardCursorType.Hand),
            Child = grid
        };
        Dyn(border, Border.BackgroundProperty, "WelcomeCardBackground");
        Dyn(border, Border.BorderBrushProperty, "WelcomeCardBorder");
        HoverEffect(border, shadow: false);
        border.PointerReleased += (_, e) => { if (e.InitialPressMouseButton == MouseButton.Left) open(); };
        return border;
    }

    // -------------------------------------------------------------------------
    // Tiles
    // -------------------------------------------------------------------------

    /// <summary>
    /// A tile with a picture on top, read in the background once the tile scrolls into view, and a title and a
    /// line of text under it. Without <paramref name="select"/>, a click runs <paramref name="open"/>; with it, a
    /// click selects and a double click opens.
    /// </summary>
    private Border Tile(double width, double pictureHeight, string title, int titleLines, string line, IBrush? lineBrush,
                        string extension, Func<Task<Bitmap?>> loadPreview, Action open, Action? select, string? toolTip)
    {
        var thumbText = new TextBlock
        {
            Text = extension.TrimStart('.').ToUpperInvariant(),
            FontSize = Px(14),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        Dyn(thumbText, TextBlock.ForegroundProperty, "WelcomeThumbForeground");
        var thumb = new Border { Height = pictureHeight, Child = thumbText };
        Dyn(thumb, Border.BackgroundProperty, "WelcomeThumbBackground");

        var titleBlock = new TextBlock
        {
            Text = title,
            FontSize = Px(9.5),
            FontWeight = FontWeight.SemiBold,
            TextWrapping = titleLines > 1 ? TextWrapping.Wrap : TextWrapping.NoWrap,
            TextTrimming = TextTrimming.CharacterEllipsis,
            MaxLines = titleLines
        };
        Dyn(titleBlock, TextBlock.ForegroundProperty, "WelcomeTileTitleForeground");
        // the names of the files and the cases are their own titles: a sample named like an interface
        // text ("Gibbs Reactor (Reaktoro)") must not be translated
        UiTranslator.SetNoTranslate(titleBlock, true);
        var lineBlock = new TextBlock { Text = line, FontSize = Px(8.5), TextTrimming = TextTrimming.CharacterEllipsis };
        if (lineBrush != null) lineBlock.Foreground = lineBrush;
        else Dyn(lineBlock, TextBlock.ForegroundProperty, "WelcomeMutedForeground");

        var text = new StackPanel { Margin = new Thickness(10, 6, 10, 6), Spacing = 2 };
        text.Children.Add(titleBlock);
        text.Children.Add(lineBlock);

        var grid = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
        grid.Children.Add(thumb);
        Grid.SetRow(text, 1);
        grid.Children.Add(text);

        var border = new Border
        {
            Width = width,
            Height = width == S(196) ? S(152) : S(196),
            CornerRadius = new CornerRadius(8),
            BorderThickness = new Thickness(1),
            ClipToBounds = true,
            Cursor = new Cursor(StandardCursorType.Hand),
            Child = grid
        };
        if (toolTip != null) ToolTip.SetTip(border, toolTip);
        Dyn(border, Border.BackgroundProperty, "WelcomeCardBackground");
        Dyn(border, Border.BorderBrushProperty, "WelcomeCardBorder");
        HoverEffect(border, shadow: false);

        border.PointerReleased += (_, e) =>
        {
            if (e.InitialPressMouseButton != MouseButton.Left) return;
            if (select == null) open(); else select();
        };
        if (select != null) border.DoubleTapped += (_, _) => open();

        // the picture is read when the tile first shows on the screen
        bool started = false;
        border.EffectiveViewportChanged += async (_, e) =>
        {
            if (started || e.EffectiveViewport.Width <= 0 || e.EffectiveViewport.Height <= 0) return;
            if (!e.EffectiveViewport.Intersects(new Rect(border.Bounds.Size))) return;
            started = true;
            var bmp = await loadPreview();
            if (bmp == null) return;
            thumb.Background = Brushes.White;
            thumb.Child = new Image { Source = bmp, Stretch = Stretch.Uniform, Margin = new Thickness(4) };
        };
        return border;
    }

    private void SelectTile(Border tile)
    {
        if (_selectedTile != null) _selectedTile.BoxShadow = default;
        _selectedTile = tile;
        tile.BoxShadow = BoxShadows.Parse("0 0 0 2 #3B82F6");
    }

    private void HoverEffect(Border border, bool shadow)
    {
        border.PointerEntered += (_, _) =>
        {
            border.BorderBrush = Brush("#3B82F6");
            if (shadow && !ReferenceEquals(border, _selectedTile)) border.BoxShadow = BoxShadows.Parse("0 4 14 0 #26000000");
        };
        border.PointerExited += (_, _) =>
        {
            Dyn(border, Border.BorderBrushProperty, "WelcomeCardBorder");
            if (shadow && !ReferenceEquals(border, _selectedTile)) border.BoxShadow = default;
        };
    }

    private static async Task<Bitmap?> LoadFilePreview(string path)
    {
        lock (PreviewCache)
            if (PreviewCache.TryGetValue(path, out var cached)) return cached;
        await PreviewGate.WaitAsync();
        try
        {
            var bmp = await Task.Run(() =>
            {
                try
                {
                    var png = FlowsheetFileInfo.Read(path).Preview;
                    if (png == null) return null;
                    using var ms = new MemoryStream(png);
                    return Bitmap.DecodeToWidth(ms, 480);
                }
                catch { return null; }
            });
            lock (PreviewCache) PreviewCache[path] = bmp;
            return bmp;
        }
        finally { PreviewGate.Release(); }
    }

    private static async Task<Bitmap?> LoadUrlPreview(string url)
    {
        if (string.IsNullOrEmpty(url)) return null;
        lock (PreviewCache)
            if (PreviewCache.TryGetValue(url, out var cached)) return cached;
        await PreviewGate.WaitAsync();
        try
        {
            Bitmap? bmp = null;
            try
            {
                var png = await PreviewHttp.GetByteArrayAsync(url);
                using var ms = new MemoryStream(png);
                bmp = Bitmap.DecodeToWidth(ms, 480);
                lock (PreviewCache) PreviewCache[url] = bmp;
            }
            catch { }
            return bmp;
        }
        finally { PreviewGate.Release(); }
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------

    private static Button LinkButton(string text, IBrush? foreground, double fontSize)
    {
        var b = new Button { Content = text, FontSize = fontSize, Cursor = new Cursor(StandardCursorType.Hand) };
        b.Classes.Add("link");
        if (foreground != null) b.Foreground = foreground;
        else Dyn(b, Button.ForegroundProperty, "WelcomeLinkForeground");
        return b;
    }

    private static IBrush Brush(string hex) => new SolidColorBrush(Color.Parse(hex));

    /// <summary>Binds a property to a brush of the theme, so that it follows the light or dark variant.</summary>
    private static void Dyn(Control control, AvaloniaProperty property, string key)
    {
        control[!property] = control.GetResourceObservable(key).ToBinding();
    }

    private static Control StrokeIcon(string data, double size, IBrush brush, double thickness = 1.8)
    {
        return new global::Avalonia.Controls.Shapes.Path
        {
            Data = Geometry.Parse(data),
            Stroke = brush,
            StrokeThickness = thickness,
            StrokeLineCap = PenLineCap.Round,
            StrokeJoin = PenLineJoin.Round,
            Width = S(size),
            Height = S(size),
            Stretch = Stretch.Uniform,
            VerticalAlignment = VerticalAlignment.Center
        };
    }

    private static Control FillIcon(string data, double size, IBrush brush)
    {
        return new global::Avalonia.Controls.Shapes.Path
        {
            Data = Geometry.Parse(data),
            Fill = brush,
            Width = S(size),
            Height = S(size),
            Stretch = Stretch.Uniform,
            VerticalAlignment = VerticalAlignment.Center
        };
    }

    /// <summary>The vector glyphs of the welcome screen, drawn on a 24 x 24 grid.</summary>
    private static class Glyphs
    {
        public const string Home = "M3,11 L12,3 L21,11 M5,9 L5,21 L19,21 L19,9 M10,21 L10,15 L14,15 L14,21";
        public const string Clock = "M12,3 A9,9 0 1 1 11.99,3 Z M12,7 L12,12 L15.5,14";
        public const string Grid = "M4,4 L10,4 L10,10 L4,10 Z M14,4 L20,4 L20,10 L14,10 Z M4,14 L10,14 L10,20 L4,20 Z M14,14 L20,14 L20,20 L14,20 Z";
        public const string Book = "M3,5 C6,4 9,4 12,6 C15,4 18,4 21,5 L21,19 C18,18 15,18 12,20 C9,18 6,18 3,19 Z M12,6 L12,20";
        public const string Document = "M6,2 L14,2 L19,7 L19,22 L6,22 Z M14,2 L14,7 L19,7 M9,12 L16,12 M9,16 L16,16";
        public const string Globe = "M12,3 A9,9 0 1 1 11.99,3 Z M3,12 L21,12 M12,3 C15.5,6 15.5,18 12,21 C8.5,18 8.5,6 12,3";
        public const string Play = "M12,3 A9,9 0 1 1 11.99,3 Z M10,8 L16,12 L10,16 Z";
        public const string Code = "M8,7 L3,12 L8,17 M16,7 L21,12 L16,17 M14,4 L10,20";
        public const string Heart = "M12,20 L4.5,12.5 C2,10 2.5,5.5 6.5,5 C9,4.7 11,6.5 12,8 C13,6.5 15,4.7 17.5,5 C21.5,5.5 22,10 19.5,12.5 Z";
        public const string Lock = "M7,10 L7,7 A5,5 0 0 1 17,7 L17,10 L19,10 L19,21 L5,21 L5,10 Z M9,10 L15,10 L15,7 A3,3 0 0 0 9,7 Z";

        public const string Plus = "M11,4 L13,4 L13,11 L20,11 L20,13 L13,13 L13,20 L11,20 L11,13 L4,13 L4,11 L11,11 Z";
        public const string Pulse = "M2,12 L6,12 L9,5 L13,19 L16,12 L22,12";
        public const string Pencil = "M4,20 L4.5,16 L15.5,5 A2.1,2.1 0 0 1 19,8.5 L8,19.5 Z M14,6.5 L17.5,10";
        public const string Sparkle = "M12,2 L14,10 L22,12 L14,14 L12,22 L10,14 L2,12 L10,10 Z";
        public const string Gauge = "M4,17 A8,8 0 1 1 20,17 M12,17 L16,10 M12,17 A1,1 0 1 1 11.99,17";
        public const string Flame = "M12,2 C13,6 18,8.5 18,14.5 A6,6 0 0 1 6,14.5 C6,11 8,9.5 9,6.5 C10.5,8.5 11,10 11.5,11 C13,9 13,5.5 12,2 Z";
        public const string Droplet = "M12,2 C12,2 5,10 5,15 A7,7 0 0 0 19,15 C19,10 12,2 12,2 Z";
        public const string Shield = "M12,2 L20,5 L20,11 C20,16 16.5,20 12,22 C7.5,20 4,16 4,11 L4,5 Z";
        public const string Derrick = "M12,2 L6,22 M12,2 L18,22 M8.5,14 L15.5,14 M10,8 L14,8 M4,22 L20,22 M7.5,17.5 L15,11 M9,11 L16.5,17.5";
        public const string Twin = "M3,3 L10,3 L10,10 L3,10 Z M14,14 L21,14 L21,21 L14,21 Z M10,6.5 L17.5,6.5 L17.5,14 M6.5,10 L6.5,17.5 L14,17.5";
        public const string Monitor = "M3,4 L21,4 L21,16 L3,16 Z M8,20 L16,20 M12,16 L12,20 M6,12 L9,9 L12,11 L17,7";
        public const string Flask = "M9,2 L15,2 M10,2 L10,9 L4,20 L20,20 L14,9 L14,2 M7,15 L17,15";

        /// <summary>The glyph of a card, and whether it is filled (true) or drawn with lines (false).</summary>
        public static (string Data, bool Filled) ForCard(string id) => id switch
        {
            WelcomeCatalog.NewSimulation => (Plus, true),
            WelcomeCatalog.DynamicSimulation => (Pulse, false),
            WelcomeCatalog.DrawingImport => (Pencil, false),
            WelcomeCatalog.AIAssistant => (Sparkle, true),
            WelcomeCatalog.Depressurization => (Gauge, false),
            WelcomeCatalog.FlareNetwork => (Flame, true),
            WelcomeCatalog.FireWater => (Droplet, true),
            WelcomeCatalog.ProcessSafety => (Shield, true),
            WelcomeCatalog.IntegratedProduction => (Derrick, false),
            WelcomeCatalog.DigitalTwin => (Twin, false),
            WelcomeCatalog.OperatorTraining => (Monitor, false),
            WelcomeCatalog.CompoundsData => (Flask, false),
            _ => (Plus, true)
        };
    }
}

/// <summary>
/// Two children on one row, the first on the left and the second on the right, with their vertical centres on
/// one line. When the row is too narrow for both, the second goes under the first, on the left.
/// </summary>
internal sealed class SplitRowPanel : Panel
{
    public double Gap { get; set; }

    private bool OneRow(double width) =>
        Children.Count < 2 || double.IsInfinity(width) ||
        Children[0].DesiredSize.Width + Gap + Children[1].DesiredSize.Width <= width;

    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (var c in Children) c.Measure(new Size(availableSize.Width, double.PositiveInfinity));
        if (Children.Count < 2) return Children.Count == 1 ? Children[0].DesiredSize : default;
        var a = Children[0].DesiredSize;
        var b = Children[1].DesiredSize;
        return OneRow(availableSize.Width)
            ? new Size(a.Width + Gap + b.Width, Math.Max(a.Height, b.Height))
            : new Size(Math.Max(a.Width, b.Width), a.Height + Gap / 3 + b.Height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Children.Count < 2)
        {
            if (Children.Count == 1) Children[0].Arrange(new Rect(Children[0].DesiredSize));
            return finalSize;
        }
        var a = Children[0].DesiredSize;
        var b = Children[1].DesiredSize;
        if (OneRow(finalSize.Width))
        {
            var h = Math.Max(a.Height, b.Height);
            Children[0].Arrange(new Rect(0, (h - a.Height) / 2, a.Width, a.Height));
            Children[1].Arrange(new Rect(finalSize.Width - b.Width, (h - b.Height) / 2, b.Width, b.Height));
        }
        else
        {
            Children[0].Arrange(new Rect(0, 0, a.Width, a.Height));
            Children[1].Arrange(new Rect(0, a.Height + Gap / 3, b.Width, b.Height));
        }
        return finalSize;
    }
}

/// <summary>
/// A row that shows as many of its children as fit in its width, left to right, and leaves the rest out
/// (the recent files of the Start page).
/// </summary>
internal sealed class FitRowPanel : Panel
{
    public double Spacing { get; set; }

    protected override Size MeasureOverride(Size availableSize)
    {
        double w = 0, h = 0;
        foreach (var c in Children)
        {
            c.Measure(new Size(double.PositiveInfinity, availableSize.Height));
            var next = w + (w > 0 ? Spacing : 0) + c.DesiredSize.Width;
            if (!double.IsInfinity(availableSize.Width) && next > availableSize.Width) break;
            w = next;
            h = Math.Max(h, c.DesiredSize.Height);
        }
        return new Size(w, h);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        double x = 0;
        bool full = false;
        foreach (var c in Children)
        {
            var width = c.DesiredSize.Width;
            if (full || x + width > finalSize.Width + 0.5)
            {
                // out of the panel, which clips it
                full = true;
                c.Arrange(new Rect(finalSize.Width + 10000, 0, width, c.DesiredSize.Height));
                continue;
            }
            c.Arrange(new Rect(x, 0, width, c.DesiredSize.Height));
            x += width + Spacing;
        }
        return finalSize;
    }
}
