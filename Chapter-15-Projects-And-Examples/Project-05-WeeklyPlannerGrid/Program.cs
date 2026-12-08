using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// One thing you plan to do, once, on one day.
public class PlannerEntry
{
    public string Activity { get; set; }
    public DayOfWeek Day { get; set; }
    public string TimeOfDay { get; set; }
    public int Minutes { get; set; }
    public bool Anchor { get; set; }        // a fixed commitment you cannot move

    public PlannerEntry(string activity, DayOfWeek day, string timeOfDay,
                        int minutes, bool anchor)
    {
        Activity = activity;
        Day = day;
        TimeOfDay = timeOfDay;
        Minutes = minutes;
        Anchor = anchor;
    }
}

public class PlannerForm : Form
{
    private TextBox activityBox;
    private ComboBox dayBox;
    private ComboBox slotBox;
    private NumericUpDown minutesUpDown;
    private CheckBox anchorCheck;
    private Button addButton;
    private Button sortButton;
    private Button removeButton;
    private DataGridView grid;
    private Label summaryLabel;
    private Label statusLabel;

    // A plain List<T> would NOT update the grid. See Step 3.
    private BindingList<PlannerEntry> entries = new BindingList<PlannerEntry>();

    // The week the way people actually think of it, not the way the enum numbers it
    private static readonly DayOfWeek[] WeekDays =
    {
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
        DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    };

    private static readonly string[] Slots = { "Morning", "Afternoon", "Evening" };

    public PlannerForm()
    {
        Text = "Weekly Planner Grid";
        ClientSize = new Size(720, 475);
        BackColor = Color.FromArgb(250, 250, 245);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Label promptLabel = new Label();
        promptLabel.Text = "Block out the week. Anchors are the things that cannot move.";
        promptLabel.Font = new Font("Segoe UI", 9, FontStyle.Italic);
        promptLabel.ForeColor = Color.Gray;
        promptLabel.Location = new Point(20, 15);
        promptLabel.Size = new Size(680, 20);

        activityBox = new TextBox();
        activityBox.Location = new Point(20, 40);
        activityBox.Size = new Size(240, 25);
        activityBox.Font = new Font("Segoe UI", 10);
        activityBox.MaxLength = 40;

        // A ComboBox can hold real DayOfWeek values, not just their names
        dayBox = new ComboBox();
        dayBox.Location = new Point(270, 40);
        dayBox.Size = new Size(110, 25);
        dayBox.Font = new Font("Segoe UI", 10);
        dayBox.DropDownStyle = ComboBoxStyle.DropDownList;

        foreach (DayOfWeek day in WeekDays)
        {
            dayBox.Items.Add(day);
        }

        dayBox.SelectedIndex = 0;

        slotBox = new ComboBox();
        slotBox.Location = new Point(390, 40);
        slotBox.Size = new Size(110, 25);
        slotBox.Font = new Font("Segoe UI", 10);
        slotBox.DropDownStyle = ComboBoxStyle.DropDownList;

        foreach (string slot in Slots)
        {
            slotBox.Items.Add(slot);
        }

        slotBox.SelectedIndex = 0;

        minutesUpDown = new NumericUpDown();
        minutesUpDown.Location = new Point(510, 40);
        minutesUpDown.Size = new Size(70, 25);
        minutesUpDown.Font = new Font("Segoe UI", 10);
        minutesUpDown.Minimum = 15;
        minutesUpDown.Maximum = 480;
        minutesUpDown.Increment = 15;
        minutesUpDown.Value = 60;

        anchorCheck = new CheckBox();
        anchorCheck.Text = "Anchor";
        anchorCheck.Font = new Font("Segoe UI", 10);
        anchorCheck.Location = new Point(595, 42);
        anchorCheck.Size = new Size(100, 24);

        addButton = new Button();
        addButton.Text = "Add Block";
        addButton.Location = new Point(20, 78);
        addButton.Size = new Size(120, 30);
        addButton.Click += AddButton_Click;

        sortButton = new Button();
        sortButton.Text = "Sort Into Week Order";
        sortButton.Location = new Point(150, 78);
        sortButton.Size = new Size(170, 30);
        sortButton.Click += SortButton_Click;

        removeButton = new Button();
        removeButton.Text = "Remove Selected";
        removeButton.Location = new Point(330, 78);
        removeButton.Size = new Size(150, 30);
        removeButton.Click += RemoveButton_Click;

        // ---- The grid ----
        grid = new DataGridView();
        grid.Location = new Point(20, 120);
        grid.Size = new Size(680, 270);
        grid.Font = new Font("Segoe UI", 9);
        grid.AllowUserToAddRows = false;         // no blank row at the bottom
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.DataSource = entries;               // one line builds every column

        summaryLabel = new Label();
        summaryLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        summaryLabel.ForeColor = Color.FromArgb(40, 90, 60);
        summaryLabel.Location = new Point(20, 400);
        summaryLabel.Size = new Size(680, 26);

        statusLabel = new Label();
        statusLabel.Font = new Font("Segoe UI", 9);
        statusLabel.Location = new Point(20, 432);
        statusLabel.Size = new Size(680, 30);

        Controls.Add(promptLabel);
        Controls.Add(activityBox);
        Controls.Add(dayBox);
        Controls.Add(slotBox);
        Controls.Add(minutesUpDown);
        Controls.Add(anchorCheck);
        Controls.Add(addButton);
        Controls.Add(sortButton);
        Controls.Add(removeButton);
        Controls.Add(grid);
        Controls.Add(summaryLabel);
        Controls.Add(statusLabel);

        UpdateSummary();
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        AddEntry();
    }

    private void AddEntry()
    {
        string activity = activityBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(activity))
        {
            statusLabel.Text = "Give the block a name first.";
            return;
        }

        PlannerEntry entry = new PlannerEntry(activity,
                                              (DayOfWeek)dayBox.SelectedItem,
                                              (string)slotBox.SelectedItem,
                                              (int)minutesUpDown.Value,
                                              anchorCheck.Checked);
        entries.Add(entry);          // the grid redraws itself, with no help from us

        activityBox.Text = "";
        activityBox.Focus();
        statusLabel.Text = "Added.";
        UpdateSummary();
    }

    private void RemoveButton_Click(object sender, EventArgs e)
    {
        RemoveEntry(SelectedIndex());
    }

    // The one line that needs a real window; everything else can be tested
    private int SelectedIndex()
    {
        if (grid.CurrentRow == null)
        {
            return -1;
        }

        return grid.CurrentRow.Index;
    }

    private void RemoveEntry(int index)
    {
        if (index < 0 || index >= entries.Count)
        {
            statusLabel.Text = "Click a row in the grid first.";
            return;
        }

        entries.RemoveAt(index);
        statusLabel.Text = "Removed.";
        UpdateSummary();
    }

    // ---- Putting the week in the order a human expects ----

    private void SortButton_Click(object sender, EventArgs e)
    {
        SortIntoWeekOrder();
    }

    private void SortIntoWeekOrder()
    {
        // BindingList has no Sort, so sort a copy and refill it
        List<PlannerEntry> ordered = new List<PlannerEntry>(entries);
        ordered.Sort(CompareByWeekPosition);

        entries.Clear();

        foreach (PlannerEntry entry in ordered)
        {
            entries.Add(entry);
        }

        statusLabel.Text = "Sorted Monday to Sunday.";
        UpdateSummary();
    }

    private int CompareByWeekPosition(PlannerEntry a, PlannerEntry b)
    {
        int byDay = WeekIndex(a.Day).CompareTo(WeekIndex(b.Day));

        if (byDay != 0)
        {
            return byDay;
        }

        return SlotIndex(a.TimeOfDay).CompareTo(SlotIndex(b.TimeOfDay));
    }

    // DayOfWeek numbers Sunday as 0, so ask the array instead of the enum
    private int WeekIndex(DayOfWeek day)
    {
        for (int i = 0; i < WeekDays.Length; i++)
        {
            if (WeekDays[i] == day)
            {
                return i;
            }
        }

        return 0;
    }

    private int SlotIndex(string slot)
    {
        for (int i = 0; i < Slots.Length; i++)
        {
            if (Slots[i] == slot)
            {
                return i;
            }
        }

        return 0;
    }

    // ---- What the week adds up to ----

    private int MinutesOn(DayOfWeek day)
    {
        int total = 0;

        foreach (PlannerEntry entry in entries)
        {
            if (entry.Day == day)
            {
                total = total + entry.Minutes;
            }
        }

        return total;
    }

    private DayOfWeek HeaviestDay()
    {
        DayOfWeek heaviest = WeekDays[0];
        int most = -1;

        foreach (DayOfWeek day in WeekDays)
        {
            int minutes = MinutesOn(day);

            if (minutes > most)
            {
                most = minutes;       // ties keep the earlier day in the week
                heaviest = day;
            }
        }

        return heaviest;
    }

    private string FormatHours(int minutes)
    {
        int hours = minutes / 60;     // integer division, wanted this time
        int rest = minutes % 60;      // the remainder operator gives what is left over
        return hours + "h " + rest.ToString("00") + "m";
    }

    private void UpdateSummary()
    {
        if (entries.Count == 0)
        {
            summaryLabel.Text = "Nothing planned yet.";
            return;
        }

        int planned = 0;
        int anchors = 0;

        foreach (PlannerEntry entry in entries)
        {
            planned = planned + entry.Minutes;

            if (entry.Anchor)
            {
                anchors = anchors + 1;
            }
        }

        DayOfWeek worst = HeaviestDay();
        summaryLabel.Text = entries.Count + " blocks, " + anchors + " anchored   |   "
                          + FormatHours(planned) + " planned   |   heaviest: "
                          + worst + " (" + FormatHours(MinutesOn(worst)) + ")";
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new PlannerForm());
    }
}
