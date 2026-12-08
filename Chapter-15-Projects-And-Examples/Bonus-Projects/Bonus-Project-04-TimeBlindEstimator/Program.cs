using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

// One guess, and what actually happened.
public class Estimate
{
    public string Task { get; set; }
    public int GuessedMinutes { get; set; }
    public int ActualMinutes { get; set; }     // 0 until you finish it

    public Estimate(string task, int guessedMinutes)
    {
        Task = task;
        GuessedMinutes = guessedMinutes;
        ActualMinutes = 0;
    }

    public bool Finished
    {
        get
        {
            return ActualMinutes > 0;
        }
    }

    // How many times longer it really took. 2.0 means twice your guess.
    public double Factor
    {
        get
        {
            if (GuessedMinutes <= 0)
            {
                return 0;
            }

            return (double)ActualMinutes / GuessedMinutes;
        }
    }

    public override string ToString()
    {
        if (Finished)
        {
            return "[x] " + Task + "  guessed " + GuessedMinutes + ", took "
                 + ActualMinutes + "  (" + Factor.ToString("0.0") + "x)";
        }

        return "[ ] " + Task + "  guessed " + GuessedMinutes + " min";
    }
}

public class EstimatorForm : Form
{
    private TextBox taskBox;
    private NumericUpDown guessUpDown;
    private Button addButton;
    private Label adviceLabel;
    private ListBox estimateList;
    private NumericUpDown actualUpDown;
    private Button finishButton;
    private Label factorLabel;
    private Label statusLabel;

    private List<Estimate> estimates = new List<Estimate>();

    public EstimatorForm()
    {
        Text = "Time-Blind Estimator";
        ClientSize = new Size(500, 430);
        BackColor = Color.FromArgb(250, 250, 245);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Label promptLabel = new Label();
        promptLabel.Text = "What are you about to do, and how long do you think it will take?";
        promptLabel.Font = new Font("Segoe UI", 9, FontStyle.Italic);
        promptLabel.ForeColor = Color.Gray;
        promptLabel.Location = new Point(20, 15);
        promptLabel.Size = new Size(460, 20);

        taskBox = new TextBox();
        taskBox.Location = new Point(20, 40);
        taskBox.Size = new Size(290, 25);
        taskBox.Font = new Font("Segoe UI", 10);
        taskBox.MaxLength = 50;

        guessUpDown = new NumericUpDown();
        guessUpDown.Location = new Point(320, 40);
        guessUpDown.Size = new Size(70, 25);
        guessUpDown.Font = new Font("Segoe UI", 10);
        guessUpDown.Minimum = 1;
        guessUpDown.Maximum = 480;
        guessUpDown.Increment = 5;
        guessUpDown.Value = 30;
        guessUpDown.ValueChanged += GuessUpDown_ValueChanged;

        Label minutesLabel = new Label();
        minutesLabel.Text = "minutes";
        minutesLabel.Font = new Font("Segoe UI", 10);
        minutesLabel.Location = new Point(398, 43);
        minutesLabel.AutoSize = true;

        addButton = new Button();
        addButton.Text = "Add Estimate";
        addButton.Location = new Point(20, 75);
        addButton.Size = new Size(130, 30);
        addButton.Click += AddButton_Click;

        adviceLabel = new Label();
        adviceLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        adviceLabel.ForeColor = Color.FromArgb(150, 90, 30);
        adviceLabel.Location = new Point(165, 82);
        adviceLabel.Size = new Size(315, 20);

        estimateList = new ListBox();
        estimateList.Location = new Point(20, 120);
        estimateList.Size = new Size(460, 180);
        estimateList.Font = new Font("Consolas", 10);

        Label actualLabel = new Label();
        actualLabel.Text = "It actually took";
        actualLabel.Font = new Font("Segoe UI", 10);
        actualLabel.Location = new Point(20, 315);
        actualLabel.AutoSize = true;

        actualUpDown = new NumericUpDown();
        actualUpDown.Location = new Point(130, 312);
        actualUpDown.Size = new Size(70, 25);
        actualUpDown.Font = new Font("Segoe UI", 10);
        actualUpDown.Minimum = 1;
        actualUpDown.Maximum = 960;
        actualUpDown.Increment = 5;
        actualUpDown.Value = 30;

        Label minutesLabel2 = new Label();
        minutesLabel2.Text = "minutes";
        minutesLabel2.Font = new Font("Segoe UI", 10);
        minutesLabel2.Location = new Point(208, 315);
        minutesLabel2.AutoSize = true;

        finishButton = new Button();
        finishButton.Text = "Record Actual";
        finishButton.Location = new Point(280, 311);
        finishButton.Size = new Size(140, 30);
        finishButton.Click += FinishButton_Click;

        factorLabel = new Label();
        factorLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        factorLabel.ForeColor = Color.FromArgb(40, 90, 60);
        factorLabel.Location = new Point(20, 355);
        factorLabel.Size = new Size(460, 28);

        statusLabel = new Label();
        statusLabel.Font = new Font("Segoe UI", 9);
        statusLabel.Location = new Point(20, 390);
        statusLabel.Size = new Size(460, 30);

        Controls.Add(promptLabel);
        Controls.Add(taskBox);
        Controls.Add(guessUpDown);
        Controls.Add(minutesLabel);
        Controls.Add(addButton);
        Controls.Add(adviceLabel);
        Controls.Add(estimateList);
        Controls.Add(actualLabel);
        Controls.Add(actualUpDown);
        Controls.Add(minutesLabel2);
        Controls.Add(finishButton);
        Controls.Add(factorLabel);
        Controls.Add(statusLabel);

        RefreshList();
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        AddEstimate();
    }

    private void AddEstimate()
    {
        string task = taskBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(task))
        {
            statusLabel.Text = "Name the task first, even roughly.";
            return;
        }

        estimates.Add(new Estimate(task, (int)guessUpDown.Value));
        taskBox.Text = "";
        taskBox.Focus();
        statusLabel.Text = "Added. Come back and record what it really took.";
        RefreshList();
    }

    private void FinishButton_Click(object sender, EventArgs e)
    {
        RecordActual();
    }

    private void RecordActual()
    {
        int index = estimateList.SelectedIndex;

        if (index < 0)
        {
            statusLabel.Text = "Pick the task you just finished.";
            return;
        }

        estimates[index].ActualMinutes = (int)actualUpDown.Value;
        statusLabel.Text = "Recorded. Honesty here is the whole point.";
        RefreshList();
        estimateList.SelectedIndex = index;
    }

    // ---- The maths that makes this worth building ----

    private int CountFinished()
    {
        int finished = 0;

        foreach (Estimate estimate in estimates)
        {
            if (estimate.Finished)
            {
                finished = finished + 1;
            }
        }

        return finished;
    }

    // The average of how wrong you have been, across every finished task
    private double PersonalFactor()
    {
        double total = 0;
        int counted = 0;

        foreach (Estimate estimate in estimates)
        {
            if (estimate.Finished)
            {
                total = total + estimate.Factor;
                counted = counted + 1;
            }
        }

        if (counted == 0)
        {
            return 1.0;        // no history yet, so trust the guess
        }

        return total / counted;
    }

    private int Corrected(int guess)
    {
        double real = guess * PersonalFactor();

        // AwayFromZero matters: plain Math.Round sends 82.5 DOWN to 82
        return (int)Math.Round(real, MidpointRounding.AwayFromZero);
    }

    private void GuessUpDown_ValueChanged(object sender, EventArgs e)
    {
        UpdateAdvice();
    }

    private void UpdateAdvice()
    {
        int guess = (int)guessUpDown.Value;
        adviceLabel.Text = "Budget about " + Corrected(guess) + " min for a "
                         + guess + " min job.";
    }

    private void UpdateFactor()
    {
        int finished = CountFinished();

        if (finished == 0)
        {
            factorLabel.Text = "Finish one task to see your time factor.";
            return;
        }

        string tasks = " finished tasks)";

        if (finished == 1)
        {
            tasks = " finished task)";
        }

        factorLabel.Text = "Your time factor: " + PersonalFactor().ToString("0.0")
                         + "x   (from " + finished + tasks;
    }

    private void RefreshList()
    {
        estimateList.Items.Clear();

        foreach (Estimate estimate in estimates)
        {
            estimateList.Items.Add(estimate);
        }

        UpdateFactor();
        UpdateAdvice();
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new EstimatorForm());
    }
}
