using System;
using System.Drawing;
using System.Windows.Forms;

public class StreakGridForm : Form
{
    private string[] habits = { "Meds", "Water", "Move", "Sleep", "Tidy" };
    private string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

    private bool[,] done;        // done[habit, day] - the real data
    private Button[,] cells;     // the squares on screen showing that data
    private Label totalLabel;
    private Button resetButton;

    private static readonly Color DoneColor = Color.FromArgb(120, 190, 130);
    private static readonly Color TodoColor = Color.FromArgb(235, 235, 235);

    public StreakGridForm()
    {
        Text = "Habit Streak Grid";
        ClientSize = new Size(520, 320);
        BackColor = Color.White;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        done = new bool[habits.Length, days.Length];
        cells = new Button[habits.Length, days.Length];

        // Column headings, one per day
        for (int d = 0; d < days.Length; d++)
        {
            Label dayLabel = new Label();
            dayLabel.Text = days[d];
            dayLabel.Location = new Point(110 + d * 55, 20);
            dayLabel.Size = new Size(50, 20);
            dayLabel.TextAlign = ContentAlignment.MiddleCenter;
            dayLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            Controls.Add(dayLabel);
        }

        // One row per habit: a name label, then seven clickable squares
        for (int h = 0; h < habits.Length; h++)
        {
            Label habitLabel = new Label();
            habitLabel.Text = habits[h];
            habitLabel.Location = new Point(20, 48 + h * 45);
            habitLabel.Size = new Size(85, 35);
            habitLabel.TextAlign = ContentAlignment.MiddleLeft;
            habitLabel.Font = new Font("Segoe UI", 10);
            Controls.Add(habitLabel);

            for (int d = 0; d < days.Length; d++)
            {
                Button cell = new Button();
                cell.Location = new Point(110 + d * 55, 45 + h * 45);
                cell.Size = new Size(50, 38);
                cell.FlatStyle = FlatStyle.Flat;
                cell.BackColor = TodoColor;

                // Tag remembers which square this is, so one handler serves all 35
                cell.Tag = new Point(h, d);
                cell.Click += Cell_Click;

                cells[h, d] = cell;
                Controls.Add(cell);
            }
        }

        totalLabel = new Label();
        totalLabel.Location = new Point(20, 275);
        totalLabel.Size = new Size(350, 24);
        totalLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        resetButton = new Button();
        resetButton.Text = "New Week";
        resetButton.Location = new Point(390, 272);
        resetButton.Size = new Size(110, 30);
        resetButton.Click += ResetButton_Click;

        Controls.Add(totalLabel);
        Controls.Add(resetButton);

        UpdateTotal();
    }

    // One handler for all 35 squares. 'sender' is whichever one was clicked.
    private void Cell_Click(object sender, EventArgs e)
    {
        Button clicked = (Button)sender;
        Point where = (Point)clicked.Tag;
        int h = where.X;
        int d = where.Y;

        done[h, d] = !done[h, d];        // flip that square
        PaintCell(h, d);
        UpdateTotal();
    }

    // Make one square on screen match the data behind it
    private void PaintCell(int h, int d)
    {
        if (done[h, d])
        {
            cells[h, d].BackColor = DoneColor;
            cells[h, d].Text = "X";
        }
        else
        {
            cells[h, d].BackColor = TodoColor;
            cells[h, d].Text = "";
        }
    }

    private void ResetButton_Click(object sender, EventArgs e)
    {
        for (int h = 0; h < habits.Length; h++)
        {
            for (int d = 0; d < days.Length; d++)
            {
                done[h, d] = false;
                PaintCell(h, d);
            }
        }

        UpdateTotal();
    }

    private void UpdateTotal()
    {
        int ticked = 0;
        int best = 0;

        for (int h = 0; h < habits.Length; h++)
        {
            int run = 0;

            for (int d = 0; d < days.Length; d++)
            {
                if (done[h, d])
                {
                    ticked = ticked + 1;
                    run = run + 1;

                    if (run > best)
                    {
                        best = run;
                    }
                }
                else
                {
                    run = 0;             // a missed day breaks the streak
                }
            }
        }

        int slots = habits.Length * days.Length;
        totalLabel.Text = ticked + " of " + slots + " squares filled   |   longest streak: "
                        + best + " days";
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new StreakGridForm());
    }
}
