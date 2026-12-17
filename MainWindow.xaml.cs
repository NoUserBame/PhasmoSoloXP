using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;
using System.Windows;
using System.Windows.Controls;

namespace PhasmoSoloXP;

public partial class MainWindow : Window
{
    // Each entry contains the ghost's three journal evidence.
    // The Mimic's fake Ghost Orbs are handled separately below.
    private readonly Dictionary<string, HashSet<string>> ghosts = new()
    {
        ["Aswang"] = new() {"Freezing Temperatures", "Ghost Writing", "D.O.T.S."},
        ["Banshee"] = new() {"Ultraviolet", "Ghost Orbs", "D.O.T.S."},
        ["Dayan"] = new() {"EMF Level 5", "Ghost Orbs", "Spirit Box"},
        ["Deildegast"] = new() {"EMF Level 5", "Ghost Writing", "D.O.T.S."},
        ["Demon"] = new() {"Ultraviolet", "Ghost Writing", "Freezing Temperatures"},
        ["Deogen"] = new() {"Spirit Box", "Ghost Writing", "D.O.T.S."},
        ["Gallu"] = new() {"EMF Level 5", "Ultraviolet", "Spirit Box"},
        ["Goryo"] = new() {"EMF Level 5", "Ultraviolet", "D.O.T.S."},
        ["Hantu"] = new() {"Ultraviolet", "Ghost Orbs", "Freezing Temperatures"},
        ["Jinn"] = new() {"EMF Level 5", "Ultraviolet", "Freezing Temperatures"},
        ["Kormos"] = new() {"Spirit Box", "Ultraviolet", "Ghost Orbs"},
        ["Mare"] = new() {"Spirit Box", "Ghost Orbs", "Ghost Writing"},
        ["Moroi"] = new() {"Spirit Box", "Ghost Writing", "Freezing Temperatures"},
        ["Myling"] = new() {"EMF Level 5", "Ultraviolet", "Ghost Writing"},
        ["Obake"] = new() {"EMF Level 5", "Ultraviolet", "Ghost Orbs"},
        ["Obambo"] = new() {"Ultraviolet", "Ghost Writing", "D.O.T.S."},
        ["Oni"] = new() {"EMF Level 5", "Freezing Temperatures", "D.O.T.S."},
        ["Onryo"] = new() {"Spirit Box", "Ghost Orbs", "Freezing Temperatures"},
        ["Phantom"] = new() {"Spirit Box", "Ultraviolet", "D.O.T.S."},
        ["Poltergeist"] = new() {"Spirit Box", "Ultraviolet", "Ghost Writing"},
        ["Raiju"] = new() {"EMF Level 5", "Ghost Orbs", "D.O.T.S."},
        ["Revenant"] = new() {"Ghost Orbs", "Ghost Writing", "Freezing Temperatures"},
        ["Shade"] = new() {"EMF Level 5", "Ghost Writing", "Freezing Temperatures"},
        ["Spirit"] = new() {"EMF Level 5", "Spirit Box", "Ghost Writing"},
        ["Thaye"] = new() {"Ghost Orbs", "Ghost Writing", "D.O.T.S."},
        ["The Twins"] = new() {"EMF Level 5", "Spirit Box", "Freezing Temperatures"},
        ["Wraith"] = new() {"EMF Level 5", "Spirit Box", "D.O.T.S."},
        ["Yokai"] = new() {"Spirit Box", "Ghost Orbs", "D.O.T.S."},
        ["Yurei"] = new() {"Ghost Orbs", "Freezing Temperatures", "D.O.T.S."}
    };

    private readonly HashSet<string> mimicClues = new()
    {
        "Spirit Box", "Ultraviolet", "Freezing Temperatures", "Ghost Orbs"
    };

    private readonly string[] evidence =
    {
        "EMF Level 5", "Spirit Box", "Ultraviolet", "Ghost Writing",
        "Ghost Orbs", "Freezing Temperatures", "D.O.T.S."
    };

    private readonly HashSet<string> selected = new();
    private SpeechSynthesizer? speech;
    private int totalXp, runs;

    public MainWindow()
    {
        InitializeComponent();
        try { speech = new SpeechSynthesizer(); speech.SetOutputToDefaultAudioDevice(); } catch { }
        foreach (var item in evidence)
        {
            var cb = new CheckBox { Content = item, Tag = item };
            cb.Checked += EvidenceChanged;
            cb.Unchecked += EvidenceChanged;
            EvidenceGrid.Children.Add(cb);
        }
        RefreshGhosts();
    }

    private void EvidenceChanged(object sender, RoutedEventArgs e)
    {
        if (sender is not CheckBox cb || cb.Tag is not string item) return;
        if (cb.IsChecked == true) { selected.Add(item); Say("Улика обнаружена: " + item); }
        else selected.Remove(item);
        RefreshGhosts();
    }

    private void RefreshGhosts()
    {
        var candidates = ghosts
            .Where(g => selected.IsSubsetOf(g.Value))
            .Select(g => g.Key)
            .ToList();

        // Mimic has three real journal evidences plus fake Ghost Orbs.
        if (selected.IsSubsetOf(mimicClues))
            candidates.Add("The Mimic");

        candidates = candidates.Distinct().OrderBy(x => x).ToList();

        if (selected.Count == 0)
        {
            GhostCount.Text = "Ожидание улик";
            GhostList.Text = "Отметь обнаруженные улики. Сразу после загрузки контракта тип призрака неизвестен.";
        }
        else if (candidates.Count == 0)
        {
            GhostCount.Text = "Совпадений нет";
            GhostList.Text = "Перепроверь отмеченные улики и актуальность таблицы.";
        }
        else
        {
            GhostCount.Text = $"{candidates.Count} возможных призраков";
            GhostList.Text = string.Join(", ", candidates);
            if (candidates.Count == 1) Say("Остался один возможный призрак: " + candidates[0]);
        }
    }

    private void ResetEvidence_Click(object sender, RoutedEventArgs e)
    {
        selected.Clear();
        foreach (var cb in EvidenceGrid.Children.OfType<CheckBox>()) cb.IsChecked = false;
        RefreshGhosts();
    }

    private void AddXp_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(XpInput.Text, out int xp) || xp < 0) { MessageBox.Show("Введи корректное число XP."); return; }
        totalXp += xp; runs++;
        XpTotal.Text = $"Всего записано: {totalXp:N0} XP";
        XpRuns.Text = $"Контрактов записано: {runs}";
        Say($"Записано {xp} опыта"); XpInput.Text = "0";
    }

    private void TestVoice_Click(object sender, RoutedEventArgs e) => Say("Phasmo Solo XP готов к работе.");

    private void Say(string text)
    {
        if (VoiceToggle.IsChecked != true || speech == null) return;
        try { speech.SpeakAsyncCancelAll(); speech.SpeakAsync(text); } catch { }
    }

    protected override void OnClosed(EventArgs e) { speech?.Dispose(); base.OnClosed(e); }
}