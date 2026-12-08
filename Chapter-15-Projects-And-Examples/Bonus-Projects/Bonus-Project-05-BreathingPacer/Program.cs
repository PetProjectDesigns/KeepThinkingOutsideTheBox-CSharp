using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// The four parts of a box breath, in the order they happen.
public enum BreathPhase
{
    Inhale,
    HoldFull,
    Exhale,
    HoldEmpty
}

public class BreathingForm : Form
{
    private Label phaseLabel;
    private Label countLabel;
    private NumericUpDown secondsUpDown;
    private Button startButton;
    private Button resetButton;
    private Timer ticker;

    private BreathPhase phase = BreathPhase.Inhale;
    private int tenths;                  // tenths of a second into this phase
    private int cycles;
    private bool running;

    private const int CentreX = 210;
    private const int CentreY = 210;
    private const int MinRadius = 28;
    private const int MaxRadius = 100;

    public BreathingForm()
    {
        Text = "Breathing Pacer";
        ClientSize = new Size(420, 460);
        BackColor = Color.FromArgb(250, 250, 245);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // Draw to an off-screen copy first, so the circle never flickers
        DoubleBuffered = true;

        Label titleLabel = new Label();
        titleLabel.Text = "Box breathing. Follow the circle, not the clock.";
        titleLabel.Font = new Font("Segoe UI", 9, FontStyle.Italic);
        titleLabel.ForeColor = Color.Gray;
        titleLabel.Location = new Point(20, 15);
        titleLabel.Size = new Size(380, 20);
        titleLabel.TextAlign = ContentAlignment.MiddleCenter;

        phaseLabel = new Label();
        phaseLabel.Text = "Ready";
        phaseLabel.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        phaseLabel.ForeColor = Color.FromArgb(70, 70, 65);
        phaseLabel.Location = new Point(20, 45);
        phaseLabel.Size = new Size(380, 40);
        phaseLabel.TextAlign = ContentAlignment.MiddleCenter;

        countLabel = new Label();
        countLabel.Font = new Font("Segoe UI", 10);
        countLabel.Location = new Point(20, 340);
        countLabel.Size = new Size(380, 24);
        countLabel.TextAlign = ContentAlignment.MiddleCenter;

        Label secondsLabel = new Label();
        secondsLabel.Text = "Seconds per phase";
        secondsLabel.Font = new Font("Segoe UI", 10);
        secondsLabel.Location = new Point(60, 378);
        secondsLabel.AutoSize = true;

        secondsUpDown = new NumericUpDown();
        secondsUpDown.Location = new Point(200, 375);
        secondsUpDown.Size = new Size(60, 25);
        secondsUpDown.Font = new Font("Segoe UI", 10);
        secondsUpDown.Minimum = 2;
        secondsUpDown.Maximum = 8;
        secondsUpDown.Value = 4;

        startButton = new Button();
        startButton.Text = "Start";
        startButton.Location = new Point(20, 412);
        startButton.Size = new Size(175, 32);
        startButton.Click += StartButton_Click;

        resetButton = new Button();
        resetButton.Text = "Reset";
        resetButton.Location = new Point(205, 412);
        resetButton.Size = new Size(175, 32);
        resetButton.Click += ResetButton_Click;

        Controls.Add(titleLabel);
        Controls.Add(phaseLabel);
        Controls.Add(countLabel);
        Controls.Add(secondsLabel);
        Controls.Add(secondsUpDown);
        Controls.Add(startButton);
        Controls.Add(resetButton);

        // Ten ticks a second is smooth enough to look alive
        ticker = new Timer();
        ticker.Interval = 100;
        ticker.Tick += Ticker_Tick;

        Paint += Form_Paint;

        UpdateCount();
    }

    // ---- The drawing ----

    private void Form_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;   // curves without the staircase

        int radius = CurrentRadius();
        Rectangle circle = new Rectangle(CentreX - radius, CentreY - radius,
                                         radius * 2, radius * 2);

        using (SolidBrush brush = new SolidBrush(PhaseColour()))
        {
            g.FillEllipse(brush, circle);
        }

        // A faint ring showing how big the breath gets
        Rectangle guide = new Rectangle(CentreX - MaxRadius, CentreY - MaxRadius,
                                        MaxRadius * 2, MaxRadius * 2);

        using (Pen pen = new Pen(Color.FromArgb(215, 215, 210), 2))
        {
            g.DrawEllipse(pen, guide);
        }
    }

    private int CurrentRadius()
    {
        double grown = (MaxRadius - MinRadius) * Fullness();
        return MinRadius + (int)Math.Round(grown, MidpointRounding.AwayFromZero);
    }

    // 0.0 is fully empty lungs, 1.0 is fully full
    private double Fullness()
    {
        if (phase == BreathPhase.Inhale)
        {
            return PhaseProgress();
        }

        if (phase == BreathPhase.HoldFull)
        {
            return 1.0;
        }

        if (phase == BreathPhase.Exhale)
        {
            return 1.0 - PhaseProgress();
        }

        return 0.0;
    }

    private double PhaseProgress()
    {
        int total = SecondsPerPhase() * 10;

        if (total <= 0)
        {
            return 0.0;
        }

        double done = (double)tenths / total;   // the cast matters - see Bonus Project 04

        if (done > 1.0)
        {
            done = 1.0;
        }

        return done;
    }

    private Color PhaseColour()
    {
        if (phase == BreathPhase.Inhale)
        {
            return Color.FromArgb(120, 190, 130);
        }

        if (phase == BreathPhase.HoldFull)
        {
            return Color.FromArgb(95, 175, 175);
        }

        if (phase == BreathPhase.Exhale)
        {
            return Color.FromArgb(95, 150, 200);
        }

        return Color.FromArgb(150, 160, 175);
    }

    private string PhaseText()
    {
        if (phase == BreathPhase.Inhale)
        {
            return "Breathe in";
        }

        if (phase == BreathPhase.Exhale)
        {
            return "Breathe out";
        }

        return "Hold";
    }

    // ---- The clock ----

    private int SecondsPerPhase()
    {
        return (int)secondsUpDown.Value;
    }

    private void Ticker_Tick(object sender, EventArgs e)
    {
        tenths = tenths + 1;

        if (tenths >= SecondsPerPhase() * 10)
        {
            AdvancePhase();
        }

        phaseLabel.Text = PhaseText();
        Invalidate();          // ask for a repaint; never call Form_Paint yourself
    }

    private void AdvancePhase()
    {
        tenths = 0;

        if (phase == BreathPhase.Inhale)
        {
            phase = BreathPhase.HoldFull;
        }
        else if (phase == BreathPhase.HoldFull)
        {
            phase = BreathPhase.Exhale;
        }
        else if (phase == BreathPhase.Exhale)
        {
            phase = BreathPhase.HoldEmpty;
        }
        else
        {
            phase = BreathPhase.Inhale;
            cycles = cycles + 1;      // a whole breath only ends here
            UpdateCount();
        }
    }

    private void StartButton_Click(object sender, EventArgs e)
    {
        if (running)
        {
            Pause();
        }
        else
        {
            Begin();
        }
    }

    private void Begin()
    {
        running = true;
        ticker.Start();
        startButton.Text = "Pause";
        secondsUpDown.Enabled = false;
        phaseLabel.Text = PhaseText();
        Invalidate();
    }

    private void Pause()
    {
        running = false;
        ticker.Stop();
        startButton.Text = "Start";
        secondsUpDown.Enabled = true;
        phaseLabel.Text = "Paused";
    }

    private void ResetButton_Click(object sender, EventArgs e)
    {
        Pause();
        phase = BreathPhase.Inhale;
        tenths = 0;
        cycles = 0;
        phaseLabel.Text = "Ready";
        UpdateCount();
        Invalidate();
    }

    private void UpdateCount()
    {
        if (cycles == 1)
        {
            countLabel.Text = "1 breath";
            return;
        }

        countLabel.Text = cycles + " breaths";
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new BreathingForm());
    }
}
