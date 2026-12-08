using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

// One task, and everything the program knows about it, in one place.
public class TaskItem
{
    public string Title { get; set; }
    public int Priority { get; set; }        // 1 = High, 2 = Medium, 3 = Low
    public bool Done { get; set; }
    public DateTime Added { get; set; }

    public TaskItem(string title, int priority)
    {
        Title = title;
        Priority = priority;
        Done = false;
        Added = DateTime.Now;
    }

    // A property that works something out instead of storing it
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

    // The ListBox calls this to decide what to print for each item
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

public class TaskCardsForm : Form
{
    private TextBox taskBox;
    private ComboBox priorityBox;
    private Button addButton;
    private Button sortButton;
    private ListBox taskList;
    private Button doneButton;
    private Button removeButton;
    private Label summaryLabel;

    // The real data. The ListBox is only a view of this.
    private List<TaskItem> tasks = new List<TaskItem>();

    public TaskCardsForm()
    {
        Text = "Priority Task Cards";
        ClientSize = new Size(480, 415);
        BackColor = Color.FromArgb(250, 250, 245);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Label promptLabel = new Label();
        promptLabel.Text = "What needs doing?";
        promptLabel.Font = new Font("Segoe UI", 10);
        promptLabel.Location = new Point(20, 15);
        promptLabel.AutoSize = true;

        taskBox = new TextBox();
        taskBox.Location = new Point(20, 40);
        taskBox.Size = new Size(300, 25);
        taskBox.Font = new Font("Segoe UI", 10);
        taskBox.MaxLength = 60;

        priorityBox = new ComboBox();
        priorityBox.Location = new Point(330, 40);
        priorityBox.Size = new Size(130, 25);
        priorityBox.Font = new Font("Segoe UI", 10);
        priorityBox.DropDownStyle = ComboBoxStyle.DropDownList;   // no typing allowed
        priorityBox.Items.Add("High");
        priorityBox.Items.Add("Medium");
        priorityBox.Items.Add("Low");
        priorityBox.SelectedIndex = 1;

        addButton = new Button();
        addButton.Text = "Add Task";
        addButton.Location = new Point(20, 75);
        addButton.Size = new Size(110, 30);
        addButton.Click += AddButton_Click;

        sortButton = new Button();
        sortButton.Text = "Sort By Priority";
        sortButton.Location = new Point(140, 75);
        sortButton.Size = new Size(140, 30);
        sortButton.Click += SortButton_Click;

        // Monospaced, so the [ ] boxes line up down the left edge
        taskList = new ListBox();
        taskList.Location = new Point(20, 120);
        taskList.Size = new Size(440, 195);
        taskList.Font = new Font("Consolas", 11);

        doneButton = new Button();
        doneButton.Text = "Tick / Untick";
        doneButton.Location = new Point(20, 330);
        doneButton.Size = new Size(140, 30);
        doneButton.Click += DoneButton_Click;

        removeButton = new Button();
        removeButton.Text = "Remove";
        removeButton.Location = new Point(170, 330);
        removeButton.Size = new Size(140, 30);
        removeButton.Click += RemoveButton_Click;

        summaryLabel = new Label();
        summaryLabel.Font = new Font("Segoe UI", 9);
        summaryLabel.Location = new Point(20, 372);
        summaryLabel.Size = new Size(440, 34);

        Controls.Add(promptLabel);
        Controls.Add(taskBox);
        Controls.Add(priorityBox);
        Controls.Add(addButton);
        Controls.Add(sortButton);
        Controls.Add(taskList);
        Controls.Add(doneButton);
        Controls.Add(removeButton);
        Controls.Add(summaryLabel);

        UpdateSummary();
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        AddTask();
    }

    private void AddTask()
    {
        string title = taskBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(title))
        {
            summaryLabel.Text = "Type something first - even a small task counts.";
            return;
        }

        // The dropdown reads High/Medium/Low; the object stores 1/2/3
        TaskItem task = new TaskItem(title, priorityBox.SelectedIndex + 1);
        tasks.Add(task);

        taskBox.Text = "";
        taskBox.Focus();
        RefreshList();
    }

    private void DoneButton_Click(object sender, EventArgs e)
    {
        int index = taskList.SelectedIndex;

        if (index < 0)
        {
            summaryLabel.Text = "Pick a task in the list first.";
            return;
        }

        tasks[index].Done = !tasks[index].Done;   // flip that one object
        RefreshList();
        taskList.SelectedIndex = index;           // keep the reader's place
    }

    private void RemoveButton_Click(object sender, EventArgs e)
    {
        int index = taskList.SelectedIndex;

        if (index < 0)
        {
            summaryLabel.Text = "Pick a task in the list first.";
            return;
        }

        tasks.RemoveAt(index);
        RefreshList();
    }

    private void SortButton_Click(object sender, EventArgs e)
    {
        tasks.Sort(ComparePriority);
        RefreshList();
    }

    // Returns negative if a comes first, positive if b does, 0 if it makes no odds
    private int ComparePriority(TaskItem a, TaskItem b)
    {
        if (a.Priority != b.Priority)
        {
            return a.Priority.CompareTo(b.Priority);   // 1 High sorts before 3 Low
        }

        return a.Added.CompareTo(b.Added);             // same priority: oldest first
    }

    // Throw the display away and rebuild it from the list of objects
    private void RefreshList()
    {
        taskList.Items.Clear();

        foreach (TaskItem task in tasks)
        {
            taskList.Items.Add(task);      // the object itself, not its text
        }

        UpdateSummary();
    }

    private void UpdateSummary()
    {
        int done = 0;
        int highLeft = 0;

        foreach (TaskItem task in tasks)
        {
            if (task.Done)
            {
                done = done + 1;
            }
            else if (task.Priority == 1)
            {
                highLeft = highLeft + 1;
            }
        }

        int togo = tasks.Count - done;
        summaryLabel.Text = tasks.Count + " tasks - " + done + " done, " + togo
                          + " to go   |   " + highLeft + " high priority left";
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new TaskCardsForm());
    }
}
