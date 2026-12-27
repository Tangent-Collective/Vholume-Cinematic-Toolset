// VCT sample plugin: Shot list.
// A window (Plugins > Shot list...) that lists the project's cameras and its shots (cut to cut) with their times; double-click
// a line to move the playhead there. "Copy shot list" puts it on the clipboard as text. The menu item Plugins > Next cut
// moves the playhead to the next cut.
// To try it: copy this file up one level, into the Plugins folder next to VCT.exe, and start VCT again.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Vct.Plugins;

public sealed class ShotListPlugin : IVctPlugin
{
    IVctHost host;
    TextBlock head;
    ListBox list;
    readonly List<ListBoxItem> shotLines = new List<ListBoxItem>();

    public string Name { get { return "Shot list"; } }
    public string Version { get { return "1.0"; } }

    public void Start(IVctHost h)
    {
        host = h;
        var root = new DockPanel { LastChildFill = true };
        head = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) };
        DockPanel.SetDock(head, Dock.Top);
        var copy = new Button { Content = "Copy shot list", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 8, 0, 0) };
        UseStyle(copy, "Btn");
        copy.Click += delegate { Copy(); };
        DockPanel.SetDock(copy, Dock.Bottom);
        list = new ListBox();
        UseStyle(list, "List.Plain");
        var row = Application.Current != null ? Application.Current.TryFindResource("Item.Row") as Style : null;
        if (row != null) list.ItemContainerStyle = row;
        list.MouseDoubleClick += delegate
        {
            var it = list.SelectedItem as ListBoxItem;
            if (it != null && it.Tag is double) host.SetPlayhead((double)it.Tag);
        };
        root.Children.Add(head);
        root.Children.Add(copy);
        root.Children.Add(list);
        host.AddPanel("Shot list", root);
        host.AddMenuItem("Next cut", NextCut);
        host.ProjectChanged += Fill;
        host.PlayheadChanged += ShowCurrent;
        Fill();
    }

    public void Stop() { host = null; }

    // the app's own look when it has one (Theme.xaml's keys); plain WPF otherwise
    static void UseStyle(FrameworkElement e, string key)
    {
        var s = Application.Current != null ? Application.Current.TryFindResource(key) as Style : null;
        if (s != null) e.Style = s;
    }

    static string Tc(double t)
    {
        int m = (int)Math.Floor(t / 60);
        return m + ":" + (t - m * 60).ToString("00.00", CultureInfo.InvariantCulture);
    }

    static string S(double v) { return v.ToString("0.00", CultureInfo.InvariantCulture); }

    static TextBlock Line(string text) { return new TextBlock { Text = text, Margin = new Thickness(5, 3, 5, 3), TextWrapping = TextWrapping.Wrap }; }

    // the shots: from each cut to the next (or the end); no cuts = the first camera for all of it
    static List<Tuple<double, double, string>> Shots(ProjectInfo p)
    {
        var shots = new List<Tuple<double, double, string>>();
        List<CutInfo> cuts = p.Cuts.Where(c => c.Time < p.Duration).ToList();
        if (cuts.Count == 0 || cuts[0].Time > 1e-6)
            shots.Add(Tuple.Create(0.0, cuts.Count > 0 ? cuts[0].Time : p.Duration, p.Cameras.Count > 0 ? p.Cameras[0].Name : "?"));
        for (int i = 0; i < cuts.Count; i++)
            shots.Add(Tuple.Create(cuts[i].Time, i + 1 < cuts.Count ? cuts[i + 1].Time : p.Duration,
                                   cuts[i].CameraName + (cuts[i].Transition == "blend" ? " (blend " + S(cuts[i].BlendTime) + " s)" : "")));
        return shots;
    }

    void Fill()
    {
        if (host == null) return;
        ProjectInfo p = host.Project;
        head.Text = (p.Level.Length > 0 ? p.Level : "No level") + " · " + S(p.Duration) + " s · " + p.Fps.ToString("0.##", CultureInfo.InvariantCulture) + " fps";
        list.Items.Clear();
        shotLines.Clear();
        int n = 1;
        foreach (var s in Shots(p))
        {
            var it = new ListBoxItem { Content = Line(n++ + ".  " + Tc(s.Item1) + " – " + Tc(s.Item2) + "   " + s.Item3), Tag = s.Item1, ToolTip = "Double-click: the playhead to " + S(s.Item1) + " s" };
            shotLines.Add(it);
            list.Items.Add(it);
        }
        foreach (CameraInfo c in p.Cameras)
            list.Items.Add(new ListBoxItem
            {
                Content = Line(c.Name + " (" + c.Kind + ") · " + c.KeyTimes.Count + (c.KeyTimes.Count == 1 ? " key" : " keys") +
                               (c.KeyTimes.Count > 0 ? " · " + S(c.KeyTimes[0]) + " – " + S(c.KeyTimes[c.KeyTimes.Count - 1]) + " s" : "")),
                Tag = c.KeyTimes.Count > 0 ? (object)c.KeyTimes[0] : null, Opacity = 0.7
            });
        ShowCurrent(host.Playhead);
    }

    // the shot under the playhead is the selected line
    void ShowCurrent(double t)
    {
        if (list == null) return;
        ListBoxItem now = null;
        foreach (ListBoxItem it in shotLines) if ((double)it.Tag <= t + 1e-6) now = it;
        if (list.SelectedItem != now) list.SelectedItem = now;
    }

    string Text()
    {
        ProjectInfo p = host.Project;
        var sb = new StringBuilder();
        sb.AppendLine("Shot list - " + (p.File.Length > 0 ? System.IO.Path.GetFileNameWithoutExtension(p.File) : "Untitled") + (p.Level.Length > 0 ? " - " + p.Level : ""));
        sb.AppendLine("Length " + S(p.Duration) + " s at " + p.Fps.ToString("0.##", CultureInfo.InvariantCulture) + " fps");
        int n = 1;
        foreach (var s in Shots(p))
            sb.AppendLine(n++ + "\t" + Tc(s.Item1) + "\t" + Tc(s.Item2) + "\t" + S(s.Item2 - s.Item1) + " s\t" + s.Item3);
        foreach (CameraInfo c in p.Cameras)
            sb.AppendLine(c.Name + " (" + c.Kind + "): keys at " + (c.KeyTimes.Count > 0 ? string.Join(", ", c.KeyTimes.Select(S).ToArray()) : "none"));
        return sb.ToString();
    }

    void Copy()
    {
        // the clipboard can be busy (another program holds it): say so instead of failing
        try { Clipboard.SetText(Text()); host.Status("Shot list copied."); }
        catch (Exception ex) { host.Status("Could not copy the shot list: " + ex.Message); }
    }

    void NextCut()
    {
        double t = host.Playhead;
        CutInfo next = host.Project.Cuts.FirstOrDefault(c => c.Time > t + 1e-4);
        if (next == null) { host.Status("No cut after the playhead."); return; }
        host.SetPlayhead(next.Time);
        host.Status("Cut to " + next.CameraName + " at " + S(next.Time) + " s.");
    }
}
