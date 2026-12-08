using System;
using System.Drawing;
using System.Windows.Forms;

public class RulerForm : Form
{
    private Label hintLabel;

    // Drag state: are we dragging, and where inside the band did the grab start?
    private bool dragging;
    private Point grabPoint;

    // Limits, so the band can never become invisible or swallow the screen
    private const int MinBandHeight = 24;
    private const int MaxBandHeight = 200;
    private const int HeightStep = 10;

    private const double MinFade = 0.10;
    private const double MaxFade = 0.90;
    private const double FadeStep = 0.05;

    public RulerForm()
    {
        // ---- A window with no frame at all ----
        FormBorderStyle = FormBorderStyle.None;
        TopMost = true;                       // floats above every other window
        Opacity = 0.35;                       // 0.0 invisible, 1.0 solid
        BackColor = Color.FromArgb(255, 245, 150);
        ClientSize = new Size(760, 60);
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;                 // so Alt+Tab can still find it
        KeyPreview = true;                    // the form sees keys first

        // ---- The only thing on it: a reminder of the controls ----
        hintLabel = new Label();
        hintLabel.Text = "Drag me over the line you are reading    "
                       + "Up/Down = taller or shorter    "
                       + "Left/Right = fainter or bolder    Esc = close";
        hintLabel.Font = new Font("Segoe UI", 9);
        hintLabel.ForeColor = Color.FromArgb(90, 80, 40);
        hintLabel.TextAlign = ContentAlignment.MiddleCenter;
        hintLabel.Dock = DockStyle.Fill;

        // A control sitting on the form receives the mouse INSTEAD of the form,
        // so the label needs the very same three handlers or dragging dies.
        hintLabel.MouseDown += Ruler_MouseDown;
        hintLabel.MouseMove += Ruler_MouseMove;
        hintLabel.MouseUp += Ruler_MouseUp;

        Controls.Add(hintLabel);

        MouseDown += Ruler_MouseDown;
        MouseMove += Ruler_MouseMove;
        MouseUp += Ruler_MouseUp;
        KeyDown += Ruler_KeyDown;
    }

    // ---- Dragging a window that has no title bar to drag ----

    private void Ruler_MouseDown(object sender, MouseEventArgs e)
    {
        dragging = true;
        grabPoint = new Point(e.X, e.Y);      // where inside the band the grab began
    }

    private void Ruler_MouseMove(object sender, MouseEventArgs e)
    {
        if (dragging)
        {
            // e.X and e.Y are measured from the band's own top-left corner,
            // so the difference from the grab point is how far the mouse moved.
            Location = new Point(Location.X + e.X - grabPoint.X,
                                 Location.Y + e.Y - grabPoint.Y);
        }
    }

    private void Ruler_MouseUp(object sender, MouseEventArgs e)
    {
        dragging = false;
    }

    // ---- Keyboard, because there are no buttons to click ----

    private void Ruler_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Up)
        {
            SetBandHeight(Height - HeightStep);
        }
        else if (e.KeyCode == Keys.Down)
        {
            SetBandHeight(Height + HeightStep);
        }
        else if (e.KeyCode == Keys.Left)
        {
            SetFade(Opacity - FadeStep);
        }
        else if (e.KeyCode == Keys.Right)
        {
            SetFade(Opacity + FadeStep);
        }
        else if (e.KeyCode == Keys.Escape)
        {
            Close();
        }
    }

    // ---- The two rules that keep the band usable ----

    private void SetBandHeight(int wanted)
    {
        if (wanted < MinBandHeight)
        {
            wanted = MinBandHeight;
        }

        if (wanted > MaxBandHeight)
        {
            wanted = MaxBandHeight;
        }

        Height = wanted;
    }

    private void SetFade(double wanted)
    {
        // Rounding keeps 0.35 + 0.05 from becoming 0.39999999999999997
        wanted = Math.Round(wanted, 2);

        if (wanted < MinFade)
        {
            wanted = MinFade;
        }

        if (wanted > MaxFade)
        {
            wanted = MaxFade;
        }

        Opacity = wanted;
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new RulerForm());
    }
}
