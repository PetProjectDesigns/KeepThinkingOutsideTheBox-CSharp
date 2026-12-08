using System;
using System.Drawing;
using System.Windows.Forms;

public class FocusTimerForm : Form
{
    private Label modeLabel;
    private Label countdownLabel;
    private ProgressBar progressBar;
    private Label focusLabel;
    private NumericUpDown focusMinutes;
    private Label breakLabel;
    private NumericUpDown breakMinutes;
    private Button startButton;
    private Button resetButton;
    private Timer ticker;

    // The whole state of the timer lives in these four fields
    private int secondsLeft;
    private int secondsTotal;
    private bool running;
    private bool onBreak;

    public FocusTimerForm()
    {
        Text = "Focus Timer";
        ClientSize = new Size(420, 275);
        BackColor = Color.FromArgb(248, 248, 252);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        modeLabel = new Label();
        modeLabel.Text = "READY";
        modeLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        modeLabel.ForeColor = Color.FromArgb(90, 90, 120);
        modeLabel.Location = new Point(20, 14);
        modeLabel.Size = new Size(380, 24);
        modeLabel.TextAlign = ContentAlignment.MiddleCenter;

        countdownLabel = new Label();
        countdownLabel.Text = "25:00";
        countdownLabel.Font = new Font("Segoe UI", 40, FontStyle.Bold);
        countdownLabel.ForeColor = Color.FromArgb(40, 60, 110);
        countdownLabel.Location = new Point(20, 40);
        countdownLabel.Size = new Size(380, 70);
        countdownLabel.TextAlign = ContentAlignment.MiddleCenter;

        progressBar = new ProgressBar();
        progressBar.Location = new Point(20, 118);
        progressBar.Size = new Size(380, 22);
        progressBar.Minimum = 0;
        progressBar.Maximum = 100;
        progressBar.Value = 0;

        focusLabel = new Label();
        focusLabel.Text = "Focus minutes:";
        focusLabel.Location = new Point(20, 160);
        focusLabel.AutoSize = true;

        focusMinutes = new NumericUpDown();
        focusMinutes.Location = new Point(125, 158);
        focusMinutes.Size = new Size(55, 25);
        focusMinutes.Minimum = 1;
        focusMinutes.Maximum = 120;
        focusMinutes.Value = 25;

        breakLabel = new Label();
        breakLabel.Text = "Break minutes:";
        breakLabel.Location = new Point(210, 160);
        breakLabel.AutoSize = true;

        breakMinutes = new NumericUpDown();
        breakMinutes.Location = new Point(315, 158);
        breakMinutes.Size = new Size(55, 25);
        breakMinutes.Minimum = 1;
        breakMinutes.Maximum = 60;
        breakMinutes.Value = 5;

        startButton = new Button();
        startButton.Text = "Start Focus";
        startButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        startButton.Location = new Point(20, 200);
        startButton.Size = new Size(180, 40);
        startButton.Click += StartButton_Click;

        resetButton = new Button();
        resetButton.Text = "Reset";
        resetButton.Location = new Point(220, 200);
        resetButton.Size = new Size(180, 40);
        resetButton.Click += ResetButton_Click;

        // The heartbeat: Tick fires once every 1000 milliseconds
        ticker = new Timer();
        ticker.Interval = 1000;
        ticker.Tick += Ticker_Tick;

        Controls.Add(modeLabel);
        Controls.Add(countdownLabel);
        Controls.Add(progressBar);
        Controls.Add(focusLabel);
        Controls.Add(focusMinutes);
        Controls.Add(breakLabel);
        Controls.Add(breakMinutes);
        Controls.Add(startButton);
        Controls.Add(resetButton);
    }

    // Returns the name of the session type we are currently on
    private string ModeName()
    {
        if (onBreak)
        {
            return "BREAK";
        }
        return "FOCUS";
    }

    // Start, pause and resume all live on this one button
    private void StartButton_Click(object sender, EventArgs e)
    {
        if (running)
        {
            ticker.Stop();
            running = false;
            modeLabel.Text = "PAUSED";
            startButton.Text = "Resume";
            return;
        }

        if (secondsLeft == 0)
        {
            BeginSession();
        }

        ticker.Start();
        running = true;
        modeLabel.Text = ModeName();
        startButton.Text = "Pause";
    }

    private void ResetButton_Click(object sender, EventArgs e)
    {
        ticker.Stop();
        running = false;
        onBreak = false;
        secondsLeft = 0;
        secondsTotal = 0;
        progressBar.Value = 0;
        modeLabel.Text = "READY";
        startButton.Text = "Start Focus";
        countdownLabel.Text = FormatTime((int)focusMinutes.Value * 60);
    }

    // Load the length for whichever session type is next
    private void BeginSession()
    {
        int minutes;
        if (onBreak)
        {
            minutes = (int)breakMinutes.Value;
        }
        else
        {
            minutes = (int)focusMinutes.Value;
        }

        secondsTotal = minutes * 60;
        secondsLeft = secondsTotal;
        progressBar.Value = 0;
        UpdateDisplay();
    }

    // Runs once per second while the timer is going
    private void Ticker_Tick(object sender, EventArgs e)
    {
        secondsLeft = secondsLeft - 1;
        UpdateDisplay();

        if (secondsLeft <= 0)
        {
            ticker.Stop();
            running = false;
            secondsLeft = 0;
            progressBar.Value = 100;

            string finished = ModeName();
            onBreak = !onBreak;                       // next session is the other kind
            modeLabel.Text = finished + " COMPLETE";
            startButton.Text = "Start " + ModeName();
            MessageBox.Show(finished + " session finished.", "Time is up");
        }
    }

    private void UpdateDisplay()
    {
        countdownLabel.Text = FormatTime(secondsLeft);

        if (secondsTotal > 0)
        {
            int done = secondsTotal - secondsLeft;
            progressBar.Value = done * 100 / secondsTotal;
        }
    }

    // 1505 seconds -> "25:05"
    private string FormatTime(int totalSeconds)
    {
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return minutes.ToString("00") + ":" + seconds.ToString("00");
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new FocusTimerForm());
    }
}
