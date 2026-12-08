using System;
using System.Drawing;
using System.Windows.Forms;

public class SpinnerForm : Form
{
    private Label promptLabel;
    private TextBox optionBox;
    private Button addButton;
    private ListBox optionList;
    private Button removeButton;
    private Button spinButton;
    private Label resultLabel;
    private Timer spinTimer;

    private Random random;
    private int ticksLeft;

    public SpinnerForm()
    {
        Text = "Decision Spinner";
        ClientSize = new Size(440, 400);
        BackColor = Color.FromArgb(250, 248, 252);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        random = new Random();

        promptLabel = new Label();
        promptLabel.Text = "Too many options? Put them in, let the machine choose.";
        promptLabel.Location = new Point(20, 15);
        promptLabel.AutoSize = true;

        optionBox = new TextBox();
        optionBox.Location = new Point(20, 42);
        optionBox.Size = new Size(290, 25);
        optionBox.Font = new Font("Segoe UI", 10);

        addButton = new Button();
        addButton.Text = "Add";
        addButton.Location = new Point(320, 40);
        addButton.Size = new Size(100, 28);
        addButton.Click += AddButton_Click;

        optionList = new ListBox();
        optionList.Location = new Point(20, 82);
        optionList.Size = new Size(400, 160);
        optionList.Font = new Font("Segoe UI", 10);

        removeButton = new Button();
        removeButton.Text = "Remove Selected";
        removeButton.Location = new Point(20, 252);
        removeButton.Size = new Size(140, 30);
        removeButton.Click += RemoveButton_Click;

        spinButton = new Button();
        spinButton.Text = "SPIN";
        spinButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        spinButton.Location = new Point(280, 252);
        spinButton.Size = new Size(140, 30);
        spinButton.Click += SpinButton_Click;

        resultLabel = new Label();
        resultLabel.Text = "";
        resultLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
        resultLabel.ForeColor = Color.FromArgb(70, 40, 110);
        resultLabel.Location = new Point(20, 300);
        resultLabel.Size = new Size(400, 80);
        resultLabel.TextAlign = ContentAlignment.MiddleCenter;

        // Fires quickly so the list flickers like a slot machine
        spinTimer = new Timer();
        spinTimer.Interval = 80;
        spinTimer.Tick += SpinTimer_Tick;

        Controls.Add(promptLabel);
        Controls.Add(optionBox);
        Controls.Add(addButton);
        Controls.Add(optionList);
        Controls.Add(removeButton);
        Controls.Add(spinButton);
        Controls.Add(resultLabel);
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        string option = optionBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(option))
        {
            return;
        }

        optionList.Items.Add(option);
        optionBox.Text = "";
        optionBox.Focus();
    }

    private void RemoveButton_Click(object sender, EventArgs e)
    {
        if (optionList.SelectedIndex >= 0)
        {
            optionList.Items.RemoveAt(optionList.SelectedIndex);
        }
    }

    private void SpinButton_Click(object sender, EventArgs e)
    {
        if (optionList.Items.Count < 2)
        {
            MessageBox.Show("Add at least two options to choose between.",
                            "Not much of a decision");
            return;
        }

        resultLabel.Text = "";
        ticksLeft = 18;              // 18 ticks at 80ms is roughly 1.5 seconds
        spinButton.Enabled = false;
        spinTimer.Start();
    }

    private void SpinTimer_Tick(object sender, EventArgs e)
    {
        // Jump the highlight to a random option to fake the spinning motion
        optionList.SelectedIndex = random.Next(optionList.Items.Count);
        ticksLeft = ticksLeft - 1;

        if (ticksLeft <= 0)
        {
            spinTimer.Stop();
            spinButton.Enabled = true;
            resultLabel.Text = optionList.SelectedItem.ToString();
        }
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new SpinnerForm());
    }
}
