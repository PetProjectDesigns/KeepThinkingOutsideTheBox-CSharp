using System;
using System.Drawing;
using System.Windows.Forms;

public class TrayReminderForm : Form
{
    // Only the controls something later changes need to be fields
    private NumericUpDown intervalUpDown;
    private Button startButton;
    private Button snoozeButton;
    private Label countdownLabel;
    private Label statusLabel;

    private NotifyIcon trayIcon;
    private Timer ticker;

    private bool running;
    private DateTime nextBreak;
    private int breaksTaken;

    private const int SnoozeMinutes = 5;

    public TrayReminderForm()
    {
        // ---- The window itself ----
        Text = "Break Reminder";
        ClientSize = new Size(360, 250);
        BackColor = Color.FromArgb(250, 250, 245);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // These two never change again, so they can be plain local variables
        Label titleLabel = new Label();
        titleLabel.Text = "Take a break before your body makes you take one.";
        titleLabel.Font = new Font("Segoe UI", 9, FontStyle.Italic);
        titleLabel.ForeColor = Color.Gray;
        titleLabel.Location = new Point(20, 15);
        titleLabel.Size = new Size(320, 20);

        Label intervalLabel = new Label();
        intervalLabel.Text = "Remind me every";
        intervalLabel.Font = new Font("Segoe UI", 10);
        intervalLabel.Location = new Point(20, 55);
        intervalLabel.AutoSize = true;

        Label minutesLabel = new Label();
        minutesLabel.Text = "minutes";
        minutesLabel.Font = new Font("Segoe UI", 10);
        minutesLabel.Location = new Point(205, 55);
        minutesLabel.AutoSize = true;

        // ---- A spinner that will not let you type nonsense ----
        intervalUpDown = new NumericUpDown();
        intervalUpDown.Location = new Point(140, 52);
        intervalUpDown.Size = new Size(58, 25);
        intervalUpDown.Font = new Font("Segoe UI", 10);
        intervalUpDown.Minimum = 5;
        intervalUpDown.Maximum = 120;
        intervalUpDown.Increment = 5;
        intervalUpDown.Value = 30;

        startButton = new Button();
        startButton.Text = "Start Reminders";
        startButton.Location = new Point(20, 90);
        startButton.Size = new Size(150, 32);
        startButton.Click += StartButton_Click;

        snoozeButton = new Button();
        snoozeButton.Text = "Snooze 5 min";
        snoozeButton.Location = new Point(190, 90);
        snoozeButton.Size = new Size(150, 32);
        snoozeButton.Enabled = false;
        snoozeButton.Click += SnoozeButton_Click;

        countdownLabel = new Label();
        countdownLabel.Text = "--:--";
        countdownLabel.Font = new Font("Segoe UI", 26, FontStyle.Bold);
        countdownLabel.ForeColor = Color.FromArgb(40, 90, 60);
        countdownLabel.Location = new Point(20, 140);
        countdownLabel.Size = new Size(320, 55);
        countdownLabel.TextAlign = ContentAlignment.MiddleCenter;

        statusLabel = new Label();
        statusLabel.Text = "Not running yet.";
        statusLabel.Font = new Font("Segoe UI", 9);
        statusLabel.Location = new Point(20, 205);
        statusLabel.Size = new Size(320, 34);

        Controls.Add(titleLabel);
        Controls.Add(intervalLabel);
        Controls.Add(intervalUpDown);
        Controls.Add(minutesLabel);
        Controls.Add(startButton);
        Controls.Add(snoozeButton);
        Controls.Add(countdownLabel);
        Controls.Add(statusLabel);

        // ---- One tick per second ----
        ticker = new Timer();
        ticker.Interval = 1000;
        ticker.Tick += Ticker_Tick;

        // ---- The icon down by the clock ----
        trayIcon = new NotifyIcon();
        trayIcon.Icon = SystemIcons.Information;   // a ready-made icon, no file needed
        trayIcon.Text = "Break Reminder";
        trayIcon.Visible = true;
        trayIcon.DoubleClick += TrayIcon_DoubleClick;

        ContextMenuStrip trayMenu = new ContextMenuStrip();
        trayMenu.Items.Add("Show Window", null, TrayIcon_DoubleClick);
        trayMenu.Items.Add("Take A Break Now", null, BreakNowMenu_Click);
        trayMenu.Items.Add("Exit", null, ExitMenu_Click);
        trayIcon.ContextMenuStrip = trayMenu;

        Resize += Form_Resize;
        FormClosing += Form_FormClosing;
    }

    // ---- Starting and pausing ----

    private void StartButton_Click(object sender, EventArgs e)
    {
        if (running)
        {
            StopReminders();
        }
        else
        {
            StartReminders(DateTime.Now);
        }
    }

    private void StartReminders(DateTime from)
    {
        running = true;
        ScheduleNext(from);
        ticker.Start();

        startButton.Text = "Pause";
        snoozeButton.Enabled = true;
        intervalUpDown.Enabled = false;
        statusLabel.Text = "Running. Next break at " + nextBreak.ToString("h:mm tt") + ".";
    }

    private void StopReminders()
    {
        running = false;
        ticker.Stop();

        startButton.Text = "Start Reminders";
        snoozeButton.Enabled = false;
        intervalUpDown.Enabled = true;
        countdownLabel.Text = "--:--";
        statusLabel.Text = "Paused. Nothing is watching the clock.";
    }

    // ---- The two bits of date arithmetic the whole program rests on ----

    private void ScheduleNext(DateTime from)
    {
        nextBreak = from.AddMinutes((int)intervalUpDown.Value);
    }

    private bool IsBreakDue(DateTime now)
    {
        return running && now >= nextBreak;
    }

    private string TimeLeft(DateTime now)
    {
        TimeSpan left = nextBreak - now;

        if (left.TotalSeconds < 0)
        {
            left = TimeSpan.Zero;        // never show a negative countdown
        }

        int minutes = (int)left.TotalMinutes;
        return minutes.ToString("00") + ":" + left.Seconds.ToString("00");
    }

    private void Ticker_Tick(object sender, EventArgs e)
    {
        DateTime now = DateTime.Now;
        countdownLabel.Text = TimeLeft(now);

        if (IsBreakDue(now))
        {
            TakeABreak(now);
        }
    }

    // ---- The reminder itself ----

    private void TakeABreak(DateTime now)
    {
        breaksTaken = breaksTaken + 1;

        trayIcon.BalloonTipTitle = "Break time";
        trayIcon.BalloonTipText = "Stand up, look out of a window, drink something. Two minutes.";
        trayIcon.ShowBalloonTip(5000);

        ScheduleNext(now);       // the clock restarts from this moment

        if (breaksTaken == 1)
        {
            statusLabel.Text = "1 break so far. Next at " + nextBreak.ToString("h:mm tt") + ".";
        }
        else
        {
            statusLabel.Text = breaksTaken + " breaks so far. Next at "
                             + nextBreak.ToString("h:mm tt") + ".";
        }
    }

    private void Snooze(DateTime from)
    {
        nextBreak = from.AddMinutes(SnoozeMinutes);
        statusLabel.Text = "Snoozed. Next break at " + nextBreak.ToString("h:mm tt") + ".";
    }

    private void SnoozeButton_Click(object sender, EventArgs e)
    {
        Snooze(DateTime.Now);
    }

    private void BreakNowMenu_Click(object sender, EventArgs e)
    {
        TakeABreak(DateTime.Now);
    }

    // ---- Living in the tray ----

    private void TrayIcon_DoubleClick(object sender, EventArgs e)
    {
        Show();
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void Form_Resize(object sender, EventArgs e)
    {
        if (WindowState == FormWindowState.Minimized)
        {
            Hide();
            trayIcon.BalloonTipTitle = "Still counting";
            trayIcon.BalloonTipText = "Break Reminder is down here. Double-click to bring it back.";
            trayIcon.ShowBalloonTip(3000);
        }
    }

    private void Form_FormClosing(object sender, FormClosingEventArgs e)
    {
        // Without this the icon sits in the tray like a ghost until you hover it
        trayIcon.Visible = false;
    }

    private void ExitMenu_Click(object sender, EventArgs e)
    {
        trayIcon.Visible = false;
        Application.Exit();
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new TrayReminderForm());
    }
}
