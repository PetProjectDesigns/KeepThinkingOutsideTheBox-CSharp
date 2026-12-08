using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

// ---------------------------------------------------------------
// One task. A cut-down cousin of Project 05's TaskItem.
// ---------------------------------------------------------------
public class TaskItem
{
    public string Title { get; set; }
    public int Priority { get; set; }        // 1 = High, 2 = Medium, 3 = Low
    public bool Done { get; set; }

    public TaskItem(string title, int priority)
    {
        Title = title;
        Priority = priority;
        Done = false;
    }

    public string PriorityName
    {
        get
        {
            if (Priority == 1)
            {
                return "High";
            }

            if (Priority == 2)
            {
                return "Medium";
            }

            return "Low";
        }
    }

    public string ToCsv()
    {
        return "TASK," + Priority.ToString(CultureInfo.InvariantCulture) + ","
             + Done + "," + Title;
    }

    public static TaskItem FromCsv(string[] parts)
    {
        if (parts.Length != 4)
        {
            return null;
        }

        int priority;
        bool done;

        if (!int.TryParse(parts[1], out priority) || priority < 1 || priority > 3)
        {
            return null;
        }

        if (!bool.TryParse(parts[2], out done))
        {
            return null;
        }

        TaskItem task = new TaskItem(parts[3], priority);
        task.Done = done;
        return task;
    }

    public override string ToString()
    {
        string tick = "[ ] ";

        if (Done)
        {
            tick = "[x] ";
        }

        return tick + "(" + PriorityName + ") " + Title;
    }
}

// ---------------------------------------------------------------
// One reading: the date, plus the two numbers the sliders set.
// ---------------------------------------------------------------
public class MoodEntry
{
    public DateTime When { get; set; }
    public int Energy { get; set; }
    public int Mood { get; set; }

    public MoodEntry(DateTime when, int energy, int mood)
    {
        When = when;
        Energy = energy;
        Mood = mood;
    }

    public string ToCsv()
    {
        return "MOOD," + When.ToString("yyyy-MM-dd HH:mm") + ","
             + Energy.ToString(CultureInfo.InvariantCulture) + ","
             + Mood.ToString(CultureInfo.InvariantCulture);
    }

    public static MoodEntry FromCsv(string[] parts)
    {
        if (parts.Length != 4)
        {
            return null;
        }

        DateTime when;
        int energy;
        int mood;

        if (!DateTime.TryParse(parts[1], out when))
        {
            return null;
        }

        if (!int.TryParse(parts[2], out energy) || energy < 1 || energy > 5)
        {
            return null;
        }

        if (!int.TryParse(parts[3], out mood) || mood < 1 || mood > 5)
        {
            return null;
        }

        return new MoodEntry(when, energy, mood);
    }

    public override string ToString()
    {
        return When.ToString("ddd dd MMM HH:mm") + "   energy " + Energy
             + "/5   mood " + Mood + "/5";
    }
}

// ---------------------------------------------------------------
// Everything the dashboard knows, and the one file it lives in.
// This class knows nothing at all about windows or controls.
// ---------------------------------------------------------------
public class DashboardStore
{
    public string Intention { get; set; }
    public DateTime IntentionDate { get; set; }
    public List<TaskItem> Tasks = new List<TaskItem>();
    public List<MoodEntry> Moods = new List<MoodEntry>();

    public DashboardStore()
    {
        Intention = "";
        IntentionDate = DateTime.MinValue;
    }

    // Yesterday's intention is not today's intention
    public bool IntentionIsForToday(DateTime now)
    {
        if (string.IsNullOrWhiteSpace(Intention))
        {
            return false;
        }

        return IntentionDate.Date == now.Date;
    }

    public int TasksLeft()
    {
        int left = 0;

        foreach (TaskItem task in Tasks)
        {
            if (!task.Done)
            {
                left = left + 1;
            }
        }

        return left;
    }

    public int HighPriorityLeft()
    {
        int left = 0;

        foreach (TaskItem task in Tasks)
        {
            if (!task.Done && task.Priority == 1)
            {
                left = left + 1;
            }
        }

        return left;
    }

    public double AverageMood()
    {
        if (Moods.Count == 0)
        {
            return 0.0;
        }

        double total = 0;

        foreach (MoodEntry entry in Moods)
        {
            total = total + entry.Mood;
        }

        return total / Moods.Count;
    }

    public double AverageEnergy()
    {
        if (Moods.Count == 0)
        {
            return 0.0;
        }

        double total = 0;

        foreach (MoodEntry entry in Moods)
        {
            total = total + entry.Energy;
        }

        return total / Moods.Count;
    }

    public MoodEntry LatestMood()
    {
        if (Moods.Count == 0)
        {
            return null;
        }

        return Moods[Moods.Count - 1];
    }

    // ---- One file, three kinds of line ----

    public void Save(string path)
    {
        List<string> lines = new List<string>();

        if (!string.IsNullOrWhiteSpace(Intention))
        {
            lines.Add("INTENT," + IntentionDate.ToString("yyyy-MM-dd") + "," + Intention);
        }

        foreach (TaskItem task in Tasks)
        {
            lines.Add(task.ToCsv());
        }

        foreach (MoodEntry entry in Moods)
        {
            lines.Add(entry.ToCsv());
        }

        // No try/catch here on purpose - the form decides what to tell the user
        File.WriteAllLines(path, lines);
    }

    // Returns how many lines could not be understood
    public int Load(string path)
    {
        string[] lines = File.ReadAllLines(path);

        Intention = "";
        IntentionDate = DateTime.MinValue;
        Tasks.Clear();
        Moods.Clear();

        int skipped = 0;

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split(',');

            // The first field says what kind of record this is
            if (parts[0] == "INTENT")
            {
                DateTime when;

                if (parts.Length == 3 && DateTime.TryParse(parts[1], out when))
                {
                    Intention = parts[2];
                    IntentionDate = when;
                }
                else
                {
                    skipped = skipped + 1;
                }
            }
            else if (parts[0] == "TASK")
            {
                TaskItem task = TaskItem.FromCsv(parts);

                if (task == null)
                {
                    skipped = skipped + 1;
                }
                else
                {
                    Tasks.Add(task);
                }
            }
            else if (parts[0] == "MOOD")
            {
                MoodEntry entry = MoodEntry.FromCsv(parts);

                if (entry == null)
                {
                    skipped = skipped + 1;
                }
                else
                {
                    Moods.Add(entry);
                }
            }
            else
            {
                skipped = skipped + 1;
            }
        }

        return skipped;
    }
}

// ---------------------------------------------------------------
// The window. It owns a store, and three tabs that look at it.
// ---------------------------------------------------------------
public class DashboardForm : Form
{
    private TabControl tabs;

    // Today tab
    private TextBox intentionBox;
    private Button lockButton;
    private Label intentionDisplay;
    private Label taskSummary;
    private Label moodSummary;

    // Tasks tab
    private TextBox taskBox;
    private ComboBox priorityBox;
    private ListBox taskList;
    private Label taskStats;

    // Mood tab
    private TrackBar energyBar;
    private TrackBar moodBar;
    private Label energyWord;
    private Label moodWord;
    private ListBox moodList;
    private Label moodStats;

    private Label statusLabel;

    private DashboardStore store = new DashboardStore();
    private string dataPath;

    private static readonly string[] Words =
    {
        "Empty", "Low", "OK", "Good", "Great"
    };

    public DashboardForm()
    {
        Text = "My ADHD Dashboard";
        ClientSize = new Size(640, 500);
        BackColor = Color.FromArgb(250, 250, 245);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        dataPath = Path.Combine(Application.StartupPath, "adhd-dashboard.csv");

        tabs = new TabControl();
        tabs.Location = new Point(12, 12);
        tabs.Size = new Size(616, 440);
        tabs.Font = new Font("Segoe UI", 10);

        tabs.TabPages.Add(BuildTodayTab());
        tabs.TabPages.Add(BuildTasksTab());
        tabs.TabPages.Add(BuildMoodTab());

        statusLabel = new Label();
        statusLabel.Font = new Font("Segoe UI", 8);
        statusLabel.ForeColor = Color.Gray;
        statusLabel.Location = new Point(16, 460);
        statusLabel.Size = new Size(610, 32);

        Controls.Add(tabs);
        Controls.Add(statusLabel);

        LoadEverything();
    }

    // ---- Tab 1: Today ----

    private TabPage BuildTodayTab()
    {
        TabPage page = new TabPage("Today");
        page.BackColor = Color.FromArgb(250, 250, 245);

        Label prompt = new Label();
        prompt.Text = "What is the ONE thing that would make today a win?";
        prompt.Font = new Font("Segoe UI", 10);
        prompt.Location = new Point(20, 20);
        prompt.Size = new Size(450, 22);

        intentionBox = new TextBox();
        intentionBox.Location = new Point(20, 48);
        intentionBox.Size = new Size(400, 25);
        intentionBox.Font = new Font("Segoe UI", 10);
        intentionBox.MaxLength = 70;

        lockButton = new Button();
        lockButton.Text = "Lock It In";
        lockButton.Location = new Point(430, 46);
        lockButton.Size = new Size(140, 28);
        lockButton.Click += LockButton_Click;

        intentionDisplay = new Label();
        intentionDisplay.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        intentionDisplay.ForeColor = Color.FromArgb(40, 90, 60);
        intentionDisplay.Location = new Point(20, 90);
        intentionDisplay.Size = new Size(550, 50);

        Label heading = new Label();
        heading.Text = "Where you are right now";
        heading.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        heading.Location = new Point(20, 165);
        heading.Size = new Size(400, 24);

        taskSummary = new Label();
        taskSummary.Font = new Font("Segoe UI", 10);
        taskSummary.Location = new Point(20, 196);
        taskSummary.Size = new Size(550, 24);

        moodSummary = new Label();
        moodSummary.Font = new Font("Segoe UI", 10);
        moodSummary.Location = new Point(20, 224);
        moodSummary.Size = new Size(550, 24);

        Label hint = new Label();
        hint.Text = "Everything on this page is read from the other two tabs. "
                  + "You never type it twice.";
        hint.Font = new Font("Segoe UI", 9, FontStyle.Italic);
        hint.ForeColor = Color.Gray;
        hint.Location = new Point(20, 270);
        hint.Size = new Size(550, 40);

        page.Controls.Add(prompt);
        page.Controls.Add(intentionBox);
        page.Controls.Add(lockButton);
        page.Controls.Add(intentionDisplay);
        page.Controls.Add(heading);
        page.Controls.Add(taskSummary);
        page.Controls.Add(moodSummary);
        page.Controls.Add(hint);
        return page;
    }

    // ---- Tab 2: Tasks ----

    private TabPage BuildTasksTab()
    {
        TabPage page = new TabPage("Tasks");
        page.BackColor = Color.FromArgb(250, 250, 245);

        taskBox = new TextBox();
        taskBox.Location = new Point(20, 20);
        taskBox.Size = new Size(310, 25);
        taskBox.Font = new Font("Segoe UI", 10);
        taskBox.MaxLength = 60;

        priorityBox = new ComboBox();
        priorityBox.Location = new Point(340, 20);
        priorityBox.Size = new Size(110, 25);
        priorityBox.Font = new Font("Segoe UI", 10);
        priorityBox.DropDownStyle = ComboBoxStyle.DropDownList;
        priorityBox.Items.Add("High");
        priorityBox.Items.Add("Medium");
        priorityBox.Items.Add("Low");
        priorityBox.SelectedIndex = 1;

        Button addTaskButton = new Button();
        addTaskButton.Text = "Add";
        addTaskButton.Location = new Point(460, 18);
        addTaskButton.Size = new Size(110, 28);
        addTaskButton.Click += AddTaskButton_Click;

        taskList = new ListBox();
        taskList.Location = new Point(20, 60);
        taskList.Size = new Size(550, 250);
        taskList.Font = new Font("Consolas", 10);

        Button doneButton = new Button();
        doneButton.Text = "Tick / Untick";
        doneButton.Location = new Point(20, 322);
        doneButton.Size = new Size(140, 30);
        doneButton.Click += DoneButton_Click;

        Button removeTaskButton = new Button();
        removeTaskButton.Text = "Remove";
        removeTaskButton.Location = new Point(170, 322);
        removeTaskButton.Size = new Size(140, 30);
        removeTaskButton.Click += RemoveTaskButton_Click;

        taskStats = new Label();
        taskStats.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        taskStats.ForeColor = Color.FromArgb(40, 90, 60);
        taskStats.Location = new Point(325, 328);
        taskStats.Size = new Size(245, 24);

        page.Controls.Add(taskBox);
        page.Controls.Add(priorityBox);
        page.Controls.Add(addTaskButton);
        page.Controls.Add(taskList);
        page.Controls.Add(doneButton);
        page.Controls.Add(removeTaskButton);
        page.Controls.Add(taskStats);
        return page;
    }

    // ---- Tab 3: Mood ----

    private TabPage BuildMoodTab()
    {
        TabPage page = new TabPage("Mood");
        page.BackColor = Color.FromArgb(250, 250, 245);

        Label energyLabel = new Label();
        energyLabel.Text = "Energy";
        energyLabel.Font = new Font("Segoe UI", 10);
        energyLabel.Location = new Point(20, 26);
        energyLabel.AutoSize = true;

        energyBar = new TrackBar();
        energyBar.Location = new Point(90, 18);
        energyBar.Size = new Size(180, 45);
        energyBar.Minimum = 1;
        energyBar.Maximum = 5;
        energyBar.Value = 3;
        energyBar.TickFrequency = 1;
        energyBar.ValueChanged += Slider_ValueChanged;

        energyWord = new Label();
        energyWord.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        energyWord.Location = new Point(280, 26);
        energyWord.Size = new Size(70, 22);

        Label moodLabel = new Label();
        moodLabel.Text = "Mood";
        moodLabel.Font = new Font("Segoe UI", 10);
        moodLabel.Location = new Point(20, 76);
        moodLabel.AutoSize = true;

        moodBar = new TrackBar();
        moodBar.Location = new Point(90, 68);
        moodBar.Size = new Size(180, 45);
        moodBar.Minimum = 1;
        moodBar.Maximum = 5;
        moodBar.Value = 3;
        moodBar.TickFrequency = 1;
        moodBar.ValueChanged += Slider_ValueChanged;

        moodWord = new Label();
        moodWord.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        moodWord.Location = new Point(280, 76);
        moodWord.Size = new Size(70, 22);

        Button logMoodButton = new Button();
        logMoodButton.Text = "Log How I Am";
        logMoodButton.Location = new Point(400, 45);
        logMoodButton.Size = new Size(170, 32);
        logMoodButton.Click += LogMoodButton_Click;

        moodList = new ListBox();
        moodList.Location = new Point(20, 125);
        moodList.Size = new Size(550, 195);
        moodList.Font = new Font("Consolas", 9);

        moodStats = new Label();
        moodStats.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        moodStats.ForeColor = Color.FromArgb(40, 90, 60);
        moodStats.Location = new Point(20, 332);
        moodStats.Size = new Size(550, 24);

        page.Controls.Add(energyLabel);
        page.Controls.Add(energyBar);
        page.Controls.Add(energyWord);
        page.Controls.Add(moodLabel);
        page.Controls.Add(moodBar);
        page.Controls.Add(moodWord);
        page.Controls.Add(logMoodButton);
        page.Controls.Add(moodList);
        page.Controls.Add(moodStats);
        return page;
    }

    // ---- What the buttons do ----

    private void LockButton_Click(object sender, EventArgs e)
    {
        LockIntention();
    }

    private void LockIntention()
    {
        string wanted = intentionBox.Text.Trim().Replace(',', ' ');

        if (string.IsNullOrWhiteSpace(wanted))
        {
            statusLabel.Text = "Name one thing first - even a small one counts.";
            return;
        }

        store.Intention = wanted;
        store.IntentionDate = DateTime.Now;
        RefreshEverything();
        SaveEverything();
    }

    private void AddTaskButton_Click(object sender, EventArgs e)
    {
        AddTask();
    }

    private void AddTask()
    {
        string title = taskBox.Text.Trim().Replace(',', ' ');

        if (string.IsNullOrWhiteSpace(title))
        {
            statusLabel.Text = "Type a task first.";
            return;
        }

        store.Tasks.Add(new TaskItem(title, priorityBox.SelectedIndex + 1));
        taskBox.Text = "";
        taskBox.Focus();
        RefreshEverything();
        SaveEverything();
    }

    private void DoneButton_Click(object sender, EventArgs e)
    {
        ToggleTask(taskList.SelectedIndex);
    }

    private void ToggleTask(int index)
    {
        if (index < 0 || index >= store.Tasks.Count)
        {
            statusLabel.Text = "Pick a task in the list first.";
            return;
        }

        store.Tasks[index].Done = !store.Tasks[index].Done;
        RefreshEverything();
        taskList.SelectedIndex = index;
        SaveEverything();
    }

    private void RemoveTaskButton_Click(object sender, EventArgs e)
    {
        RemoveTask(taskList.SelectedIndex);
    }

    private void RemoveTask(int index)
    {
        if (index < 0 || index >= store.Tasks.Count)
        {
            statusLabel.Text = "Pick a task in the list first.";
            return;
        }

        store.Tasks.RemoveAt(index);
        RefreshEverything();
        SaveEverything();
    }

    private void Slider_ValueChanged(object sender, EventArgs e)
    {
        energyWord.Text = Words[energyBar.Value - 1];
        moodWord.Text = Words[moodBar.Value - 1];
    }

    private void LogMoodButton_Click(object sender, EventArgs e)
    {
        LogMood();
    }

    private void LogMood()
    {
        store.Moods.Add(new MoodEntry(DateTime.Now, energyBar.Value, moodBar.Value));
        RefreshEverything();
        SaveEverything();
    }

    // ---- One method redraws all three tabs ----

    private void RefreshEverything()
    {
        energyWord.Text = Words[energyBar.Value - 1];
        moodWord.Text = Words[moodBar.Value - 1];

        taskList.Items.Clear();

        foreach (TaskItem task in store.Tasks)
        {
            taskList.Items.Add(task);
        }

        moodList.Items.Clear();

        foreach (MoodEntry entry in store.Moods)
        {
            moodList.Items.Add(entry);
        }

        if (moodList.Items.Count > 0)
        {
            moodList.TopIndex = moodList.Items.Count - 1;
        }

        taskStats.Text = store.TasksLeft() + " left, " + store.HighPriorityLeft() + " high";

        if (store.Moods.Count == 0)
        {
            moodStats.Text = "No readings yet.";
        }
        else
        {
            moodStats.Text = "Average energy " + store.AverageEnergy().ToString("0.0")
                           + " / 5      average mood " + store.AverageMood().ToString("0.0")
                           + " / 5";
        }

        UpdateTodayTab();
    }

    // The composition payoff: this page is built entirely from the other two
    private void UpdateTodayTab()
    {
        if (store.IntentionIsForToday(DateTime.Now))
        {
            intentionDisplay.Text = "Today: " + store.Intention;
            intentionBox.Text = store.Intention;
        }
        else
        {
            intentionDisplay.Text = "";
        }

        int left = store.TasksLeft();
        string taskWord = " tasks still open";

        if (left == 1)
        {
            taskWord = " task still open";
        }

        taskSummary.Text = left + taskWord + ", " + store.HighPriorityLeft()
                         + " of them high priority.";

        MoodEntry latest = store.LatestMood();

        if (latest == null)
        {
            moodSummary.Text = "No mood logged yet - the Mood tab takes four seconds.";
        }
        else
        {
            moodSummary.Text = "Last reading " + latest.When.ToString("ddd HH:mm")
                             + ": energy " + latest.Energy + "/5, mood "
                             + latest.Mood + "/5.";
        }
    }

    // ---- The file. The form handles the problems; the store handles the data. ----

    private void SaveEverything()
    {
        try
        {
            store.Save(dataPath);
            statusLabel.Text = "Saved to " + dataPath;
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

    private void LoadEverything()
    {
        if (!File.Exists(dataPath))
        {
            statusLabel.Text = "New dashboard. It saves itself as you go.";
            RefreshEverything();
            return;
        }

        int skipped;

        try
        {
            skipped = store.Load(dataPath);
        }
        catch (IOException error)
        {
            statusLabel.Text = "Could not read the file: " + error.Message;
            return;
        }

        RefreshEverything();

        string taskWord = " tasks";

        if (store.Tasks.Count == 1)
        {
            taskWord = " task";
        }

        string moodWord = " readings";

        if (store.Moods.Count == 1)
        {
            moodWord = " reading";
        }

        string summary = "Loaded " + store.Tasks.Count + taskWord + " and "
                       + store.Moods.Count + moodWord;

        if (skipped == 0)
        {
            statusLabel.Text = summary + ".";
            return;
        }

        string lineWord = " damaged lines.";

        if (skipped == 1)
        {
            lineWord = " damaged line.";
        }

        statusLabel.Text = summary + ", skipped " + skipped + lineWord;
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new DashboardForm());
    }
}
