using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

// One moment, honestly recorded.
public class MoodEntry
{
    public DateTime When { get; set; }
    public int Energy { get; set; }        // 1 to 5
    public int Mood { get; set; }          // 1 to 5
    public string Note { get; set; }

    public MoodEntry(DateTime when, int energy, int mood, string note)
    {
        When = when;
        Energy = energy;
        Mood = mood;
        Note = note;
    }

    public int Combined
    {
        get
        {
            return Energy + Mood;
        }
    }

    public string ToCsv()
    {
        return When.ToString("yyyy-MM-dd HH:mm") + ","
             + Energy.ToString(CultureInfo.InvariantCulture) + ","
             + Mood.ToString(CultureInfo.InvariantCulture) + ","
             + Note;
    }

    public static MoodEntry FromCsv(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        string[] parts = line.Split(',');

        if (parts.Length != 4)
        {
            return null;
        }

        DateTime when;
        int energy;
        int mood;

        if (!DateTime.TryParse(parts[0], out when))
        {
            return null;
        }

        if (!int.TryParse(parts[1], out energy) || energy < 1 || energy > 5)
        {
            return null;
        }

        if (!int.TryParse(parts[2], out mood) || mood < 1 || mood > 5)
        {
            return null;
        }

        return new MoodEntry(when, energy, mood, parts[3]);
    }

    public override string ToString()
    {
        return When.ToString("ddd dd MMM HH:mm") + "  E" + Energy + " M" + Mood
             + "  " + Note;
    }
}

public class MoodJournalForm : Form
{
    private TrackBar energyBar;
    private TrackBar moodBar;
    private Label energyValueLabel;
    private Label moodValueLabel;
    private TextBox noteBox;
    private Button addButton;
    private ListBox entryList;
    private Label averageLabel;
    private Label bestDayLabel;
    private Label statusLabel;

    private List<MoodEntry> entries = new List<MoodEntry>();
    private string logPath;

    // Where the chart lives inside the window
    private const int ChartLeft = 340;
    private const int ChartTop = 150;
    private const int ChartWidth = 270;
    private const int ChartHeight = 190;
    private const int MaxPointsShown = 14;

    private static readonly string[] EnergyWords =
    {
        "Empty", "Low", "OK", "Good", "Great"
    };

    private static readonly string[] MoodWords =
    {
        "Rough", "Low", "Flat", "Good", "Bright"
    };

    private static readonly DayOfWeek[] WeekDays =
    {
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
        DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    };

    private static readonly Color EnergyColour = Color.FromArgb(120, 190, 130);
    private static readonly Color MoodColour = Color.FromArgb(95, 150, 200);

    public MoodJournalForm()
    {
        Text = "Energy & Mood Journal";
        ClientSize = new Size(640, 470);
        BackColor = Color.FromArgb(250, 250, 245);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        DoubleBuffered = true;

        logPath = Path.Combine(Application.StartupPath, "mood-journal.csv");

        Label titleLabel = new Label();
        titleLabel.Text = "How are you right now? Not how you should be. Right now.";
        titleLabel.Font = new Font("Segoe UI", 9, FontStyle.Italic);
        titleLabel.ForeColor = Color.Gray;
        titleLabel.Location = new Point(20, 15);
        titleLabel.Size = new Size(600, 20);

        Label energyLabel = new Label();
        energyLabel.Text = "Energy";
        energyLabel.Font = new Font("Segoe UI", 10);
        energyLabel.Location = new Point(20, 50);
        energyLabel.AutoSize = true;

        energyBar = new TrackBar();
        energyBar.Location = new Point(85, 43);
        energyBar.Size = new Size(180, 45);
        energyBar.Minimum = 1;
        energyBar.Maximum = 5;
        energyBar.Value = 3;
        energyBar.TickFrequency = 1;
        energyBar.ValueChanged += EnergyBar_ValueChanged;

        energyValueLabel = new Label();
        energyValueLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        energyValueLabel.Location = new Point(272, 50);
        energyValueLabel.Size = new Size(60, 20);

        Label moodLabel = new Label();
        moodLabel.Text = "Mood";
        moodLabel.Font = new Font("Segoe UI", 10);
        moodLabel.Location = new Point(20, 100);
        moodLabel.AutoSize = true;

        moodBar = new TrackBar();
        moodBar.Location = new Point(85, 93);
        moodBar.Size = new Size(180, 45);
        moodBar.Minimum = 1;
        moodBar.Maximum = 5;
        moodBar.Value = 3;
        moodBar.TickFrequency = 1;
        moodBar.ValueChanged += MoodBar_ValueChanged;

        moodValueLabel = new Label();
        moodValueLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        moodValueLabel.Location = new Point(272, 100);
        moodValueLabel.Size = new Size(60, 20);

        Label noteLabel = new Label();
        noteLabel.Text = "Anything worth remembering?";
        noteLabel.Font = new Font("Segoe UI", 9);
        noteLabel.Location = new Point(340, 45);
        noteLabel.AutoSize = true;

        noteBox = new TextBox();
        noteBox.Location = new Point(340, 68);
        noteBox.Size = new Size(270, 25);
        noteBox.Font = new Font("Segoe UI", 10);
        noteBox.MaxLength = 60;

        addButton = new Button();
        addButton.Text = "Log How I Am";
        addButton.Location = new Point(340, 102);
        addButton.Size = new Size(150, 32);
        addButton.Click += AddButton_Click;

        entryList = new ListBox();
        entryList.Location = new Point(20, 150);
        entryList.Size = new Size(300, 190);
        entryList.Font = new Font("Consolas", 8);

        averageLabel = new Label();
        averageLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        averageLabel.ForeColor = Color.FromArgb(40, 90, 60);
        averageLabel.Location = new Point(20, 355);
        averageLabel.Size = new Size(600, 24);

        bestDayLabel = new Label();
        bestDayLabel.Font = new Font("Segoe UI", 10);
        bestDayLabel.Location = new Point(20, 383);
        bestDayLabel.Size = new Size(600, 24);

        statusLabel = new Label();
        statusLabel.Font = new Font("Segoe UI", 8);
        statusLabel.ForeColor = Color.Gray;
        statusLabel.Location = new Point(20, 415);
        statusLabel.Size = new Size(600, 40);

        Controls.Add(titleLabel);
        Controls.Add(energyLabel);
        Controls.Add(energyBar);
        Controls.Add(energyValueLabel);
        Controls.Add(moodLabel);
        Controls.Add(moodBar);
        Controls.Add(moodValueLabel);
        Controls.Add(noteLabel);
        Controls.Add(noteBox);
        Controls.Add(addButton);
        Controls.Add(entryList);
        Controls.Add(averageLabel);
        Controls.Add(bestDayLabel);
        Controls.Add(statusLabel);

        Paint += Form_Paint;

        ShowSliderWords();
        LoadFromFile();          // pick up where you left off, with no button to press
    }

    // ---- The sliders ----

    private void EnergyBar_ValueChanged(object sender, EventArgs e)
    {
        ShowSliderWords();
    }

    private void MoodBar_ValueChanged(object sender, EventArgs e)
    {
        ShowSliderWords();
    }

    private void ShowSliderWords()
    {
        energyValueLabel.Text = EnergyWords[energyBar.Value - 1];
        moodValueLabel.Text = MoodWords[moodBar.Value - 1];
    }

    // ---- Adding ----

    private void AddButton_Click(object sender, EventArgs e)
    {
        AddEntry();
    }

    private void AddEntry()
    {
        string note = noteBox.Text.Trim().Replace(',', ' ');

        entries.Add(new MoodEntry(DateTime.Now, energyBar.Value, moodBar.Value, note));
        noteBox.Text = "";
        noteBox.Focus();

        RefreshEverything();
        SaveToFile();            // every entry is saved the moment it is made
    }

    private void RefreshEverything()
    {
        entryList.Items.Clear();

        foreach (MoodEntry entry in entries)
        {
            entryList.Items.Add(entry);
        }

        if (entryList.Items.Count > 0)
        {
            entryList.TopIndex = entryList.Items.Count - 1;    // keep the newest visible
        }

        UpdateStats();
        Invalidate();            // the chart is drawn, so ask for a repaint
    }

    // ---- The numbers ----

    private double AverageEnergy()
    {
        if (entries.Count == 0)
        {
            return 0.0;
        }

        double total = 0;

        foreach (MoodEntry entry in entries)
        {
            total = total + entry.Energy;
        }

        return total / entries.Count;
    }

    private double AverageMood()
    {
        if (entries.Count == 0)
        {
            return 0.0;
        }

        double total = 0;

        foreach (MoodEntry entry in entries)
        {
            total = total + entry.Mood;
        }

        return total / entries.Count;
    }

    private double AverageCombinedOn(DayOfWeek day)
    {
        double total = 0;
        int counted = 0;

        foreach (MoodEntry entry in entries)
        {
            if (entry.When.DayOfWeek == day)
            {
                total = total + entry.Combined;
                counted = counted + 1;
            }
        }

        if (counted == 0)
        {
            return 0.0;
        }

        return total / counted;
    }

    // The best day you have actually recorded, Monday first on a tie
    private DayOfWeek BestDay()
    {
        DayOfWeek best = WeekDays[0];
        double most = -1;

        foreach (DayOfWeek day in WeekDays)
        {
            double score = AverageCombinedOn(day);

            if (score > most)
            {
                most = score;
                best = day;
            }
        }

        return best;
    }

    private void UpdateStats()
    {
        if (entries.Count == 0)
        {
            averageLabel.Text = "Nothing logged yet.";
            bestDayLabel.Text = "Log a few days and a pattern will show up here.";
            return;
        }

        averageLabel.Text = "Average energy " + AverageEnergy().ToString("0.0")
                          + " / 5      average mood " + AverageMood().ToString("0.0")
                          + " / 5";

        if (entries.Count < 3)
        {
            bestDayLabel.Text = "Keep going - three entries is not a pattern yet.";
            return;
        }

        bestDayLabel.Text = "Your best day so far is " + BestDay() + ".";
    }

    // ---- The chart ----

    // The last few entries, oldest first, so the line reads left to right
    private List<MoodEntry> RecentEntries()
    {
        List<MoodEntry> recent = new List<MoodEntry>();
        int start = entries.Count - MaxPointsShown;

        if (start < 0)
        {
            start = 0;
        }

        for (int i = start; i < entries.Count; i++)
        {
            recent.Add(entries[i]);
        }

        return recent;
    }

    // Turns "the 3rd of 8 readings, worth 4" into a pixel on screen
    private Point PlotPoint(int index, int count, int value)
    {
        int x = ChartLeft + ChartWidth / 2;

        if (count > 1)
        {
            x = ChartLeft + index * ChartWidth / (count - 1);
        }

        int y = ChartTop + ChartHeight - (value - 1) * ChartHeight / 4;
        return new Point(x, y);
    }

    private void Form_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle frame = new Rectangle(ChartLeft, ChartTop, ChartWidth, ChartHeight);

        using (SolidBrush white = new SolidBrush(Color.White))
        {
            g.FillRectangle(white, frame);
        }

        // Four gridlines, one per step of the scale
        using (Pen grid = new Pen(Color.FromArgb(228, 228, 224), 1))
        {
            for (int value = 1; value <= 5; value++)
            {
                Point left = PlotPoint(0, 1, value);
                g.DrawLine(grid, ChartLeft, left.Y, ChartLeft + ChartWidth, left.Y);
            }
        }

        using (Pen border = new Pen(Color.FromArgb(200, 200, 196), 1))
        {
            g.DrawRectangle(border, frame);
        }

        List<MoodEntry> recent = RecentEntries();
        DrawSeries(g, recent, EnergyColour, true);
        DrawSeries(g, recent, MoodColour, false);

        using (SolidBrush ink = new SolidBrush(Color.Gray))
        using (Font small = new Font("Segoe UI", 8))
        {
            g.DrawString("green = energy    blue = mood", small, ink,
                         ChartLeft, ChartTop + ChartHeight + 4);
        }
    }

    private void DrawSeries(Graphics g, List<MoodEntry> recent, Color colour, bool energy)
    {
        if (recent.Count == 0)
        {
            return;
        }

        using (Pen line = new Pen(colour, 2))
        using (SolidBrush dot = new SolidBrush(colour))
        {
            Point previous = Point.Empty;

            for (int i = 0; i < recent.Count; i++)
            {
                int value = recent[i].Mood;

                if (energy)
                {
                    value = recent[i].Energy;
                }

                Point here = PlotPoint(i, recent.Count, value);

                if (i > 0)
                {
                    g.DrawLine(line, previous, here);
                }

                g.FillEllipse(dot, here.X - 3, here.Y - 3, 6, 6);
                previous = here;
            }
        }
    }

    // ---- The file ----

    private void SaveToFile()
    {
        List<string> lines = new List<string>();

        foreach (MoodEntry entry in entries)
        {
            lines.Add(entry.ToCsv());
        }

        try
        {
            File.WriteAllLines(logPath, lines);
            statusLabel.Text = entries.Count + " entries saved to " + logPath;
        }
        catch (UnauthorizedAccessException)
        {
            statusLabel.Text = "Windows would not let me write there. Nothing was saved.";
        }
        catch (IOException error)
        {
            statusLabel.Text = "Could not save: " + error.Message;
        }
    }

    private void LoadFromFile()
    {
        if (!File.Exists(logPath))
        {
            statusLabel.Text = "New journal. It will save itself as you go.";
            RefreshEverything();
            return;
        }

        string[] lines;

        try
        {
            lines = File.ReadAllLines(logPath);
        }
        catch (IOException error)
        {
            statusLabel.Text = "Could not read the journal: " + error.Message;
            return;
        }

        entries.Clear();
        int skipped = 0;

        foreach (string line in lines)
        {
            MoodEntry entry = MoodEntry.FromCsv(line);

            if (entry == null)
            {
                skipped = skipped + 1;
            }
            else
            {
                entries.Add(entry);
            }
        }

        RefreshEverything();

        if (skipped == 0)
        {
            statusLabel.Text = "Loaded " + entries.Count + " entries.";
            return;
        }

        string lineWord = " damaged lines.";

        if (skipped == 1)
        {
            lineWord = " damaged line.";
        }

        statusLabel.Text = "Loaded " + entries.Count + " entries, skipped "
                         + skipped + lineWord;
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new MoodJournalForm());
    }
}
