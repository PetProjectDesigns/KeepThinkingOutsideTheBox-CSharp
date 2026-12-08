using System;
using System.Drawing;
using System.Windows.Forms;

public class IntentionForm : Form
{
    // The controls are fields so every method in the class can reach them
    private Label dateLabel;
    private Label promptLabel;
    private TextBox intentionBox;
    private Button lockButton;
    private Label displayLabel;
    private Button resetButton;

    public IntentionForm()
    {
        // ---- The window itself ----
        Text = "Daily Intention";
        ClientSize = new Size(460, 300);
        BackColor = Color.FromArgb(250, 250, 245);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // ---- Today's date, so the card feels like "today" ----
        dateLabel = new Label();
        dateLabel.Text = DateTime.Now.ToString("dddd, MMMM d");
        dateLabel.Font = new Font("Segoe UI", 10, FontStyle.Italic);
        dateLabel.ForeColor = Color.Gray;
        dateLabel.Location = new Point(20, 15);
        dateLabel.AutoSize = true;

        // ---- The question ----
        promptLabel = new Label();
        promptLabel.Text = "What is the ONE thing that would make today a win?";
        promptLabel.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        promptLabel.Location = new Point(20, 45);
        promptLabel.AutoSize = true;

        // ---- Where the answer gets typed ----
        intentionBox = new TextBox();
        intentionBox.Location = new Point(20, 72);
        intentionBox.Size = new Size(415, 25);
        intentionBox.Font = new Font("Segoe UI", 11);
        intentionBox.MaxLength = 80;

        // ---- The commit button ----
        lockButton = new Button();
        lockButton.Text = "Lock It In";
        lockButton.Location = new Point(20, 108);
        lockButton.Size = new Size(110, 32);
        lockButton.Click += LockButton_Click;

        // ---- The big, calm display ----
        displayLabel = new Label();
        displayLabel.Text = "";
        displayLabel.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        displayLabel.ForeColor = Color.FromArgb(40, 90, 60);
        displayLabel.Location = new Point(20, 160);
        displayLabel.Size = new Size(415, 90);
        displayLabel.TextAlign = ContentAlignment.MiddleCenter;

        // ---- Start over ----
        resetButton = new Button();
        resetButton.Text = "Start Over";
        resetButton.Location = new Point(140, 108);
        resetButton.Size = new Size(110, 32);
        resetButton.Click += ResetButton_Click;

        // Nothing appears on screen until it is added to the form
        Controls.Add(dateLabel);
        Controls.Add(promptLabel);
        Controls.Add(intentionBox);
        Controls.Add(lockButton);
        Controls.Add(displayLabel);
        Controls.Add(resetButton);
    }

    // Runs when "Lock It In" is clicked
    private void LockButton_Click(object sender, EventArgs e)
    {
        string intention = intentionBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(intention))
        {
            MessageBox.Show("Type one thing first - even a small one counts.",
                            "Nothing to lock in");
            return;
        }

        displayLabel.Text = "Today: " + intention;
        intentionBox.Enabled = false;
        lockButton.Enabled = false;
    }

    // Runs when "Start Over" is clicked
    private void ResetButton_Click(object sender, EventArgs e)
    {
        intentionBox.Text = "";
        intentionBox.Enabled = true;
        lockButton.Enabled = true;
        displayLabel.Text = "";
        intentionBox.Focus();
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new IntentionForm());
    }
}
