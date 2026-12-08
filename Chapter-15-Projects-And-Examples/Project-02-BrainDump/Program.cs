using System;
using System.Drawing;
using System.Windows.Forms;

public class BrainDumpForm : Form
{
    private Label promptLabel;
    private TextBox thoughtBox;
    private Button addButton;
    private ListBox dumpList;
    private Button removeButton;
    private Button clearButton;
    private Label countLabel;

    public BrainDumpForm()
    {
        Text = "Brain Dump Box";
        ClientSize = new Size(460, 400);
        BackColor = Color.FromArgb(252, 250, 245);
        MinimumSize = new Size(400, 350);

        promptLabel = new Label();
        promptLabel.Text = "What is rattling around in there? Type it, park it, move on.";
        promptLabel.Location = new Point(20, 15);
        promptLabel.AutoSize = true;

        thoughtBox = new TextBox();
        thoughtBox.Location = new Point(20, 42);
        thoughtBox.Size = new Size(310, 25);
        thoughtBox.Font = new Font("Segoe UI", 10);
        thoughtBox.KeyDown += ThoughtBox_KeyDown;

        addButton = new Button();
        addButton.Text = "Park It";
        addButton.Location = new Point(340, 40);
        addButton.Size = new Size(100, 28);
        addButton.Click += AddButton_Click;

        dumpList = new ListBox();
        dumpList.Location = new Point(20, 82);
        dumpList.Size = new Size(420, 250);
        dumpList.Font = new Font("Segoe UI", 10);

        removeButton = new Button();
        removeButton.Text = "Remove Selected";
        removeButton.Location = new Point(20, 345);
        removeButton.Size = new Size(140, 32);
        removeButton.Click += RemoveButton_Click;

        clearButton = new Button();
        clearButton.Text = "Clear All";
        clearButton.Location = new Point(170, 345);
        clearButton.Size = new Size(100, 32);
        clearButton.Click += ClearButton_Click;

        countLabel = new Label();
        countLabel.Text = "0 thoughts parked";
        countLabel.Location = new Point(285, 352);
        countLabel.AutoSize = true;
        countLabel.ForeColor = Color.Gray;

        Controls.Add(promptLabel);
        Controls.Add(thoughtBox);
        Controls.Add(addButton);
        Controls.Add(dumpList);
        Controls.Add(removeButton);
        Controls.Add(clearButton);
        Controls.Add(countLabel);
    }

    // Pressing Enter in the text box does the same job as clicking Park It
    private void ThoughtBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            AddThought();
            e.SuppressKeyPress = true;   // stops Windows playing the error ding
        }
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        AddThought();
    }

    // Both the button and the Enter key call this, so the rule lives in one place
    private void AddThought()
    {
        string thought = thoughtBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(thought))
        {
            return;                      // nothing typed, nothing to park
        }

        dumpList.Items.Add(thought);
        thoughtBox.Text = "";
        thoughtBox.Focus();
        UpdateCount();
    }

    private void RemoveButton_Click(object sender, EventArgs e)
    {
        if (dumpList.SelectedIndex < 0)
        {
            MessageBox.Show("Click a thought in the list first.", "Nothing selected");
            return;
        }

        dumpList.Items.RemoveAt(dumpList.SelectedIndex);
        UpdateCount();
    }

    private void ClearButton_Click(object sender, EventArgs e)
    {
        if (dumpList.Items.Count == 0)
        {
            return;
        }

        DialogResult answer = MessageBox.Show("Clear the whole list?", "Are you sure?",
                                              MessageBoxButtons.YesNo);

        if (answer == DialogResult.Yes)
        {
            dumpList.Items.Clear();
            UpdateCount();
        }
    }

    private void UpdateCount()
    {
        int n = dumpList.Items.Count;

        if (n == 1)
        {
            countLabel.Text = "1 thought parked";
        }
        else
        {
            countLabel.Text = n + " thoughts parked";
        }
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new BrainDumpForm());
    }
}
