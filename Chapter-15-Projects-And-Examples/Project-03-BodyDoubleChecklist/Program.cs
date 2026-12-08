using System;
using System.Drawing;
using System.Windows.Forms;

public class ChecklistForm : Form
{
    private Label promptLabel;
    private TextBox stepBox;
    private Button addButton;
    private CheckedListBox stepList;
    private ProgressBar progressBar;
    private Label statusLabel;
    private Button clearDoneButton;

    public ChecklistForm()
    {
        Text = "Body-Double Checklist";
        ClientSize = new Size(460, 425);
        BackColor = Color.FromArgb(248, 252, 249);
        MinimumSize = new Size(420, 400);

        promptLabel = new Label();
        promptLabel.Text = "Break the scary task into steps so small they feel silly.";
        promptLabel.Location = new Point(20, 15);
        promptLabel.AutoSize = true;

        stepBox = new TextBox();
        stepBox.Location = new Point(20, 42);
        stepBox.Size = new Size(310, 25);
        stepBox.Font = new Font("Segoe UI", 10);

        addButton = new Button();
        addButton.Text = "Add Step";
        addButton.Location = new Point(340, 40);
        addButton.Size = new Size(100, 28);
        addButton.Click += AddButton_Click;

        stepList = new CheckedListBox();
        stepList.Location = new Point(20, 82);
        stepList.Size = new Size(420, 240);
        stepList.Font = new Font("Segoe UI", 10);
        stepList.CheckOnClick = true;
        stepList.ItemCheck += StepList_ItemCheck;

        progressBar = new ProgressBar();
        progressBar.Location = new Point(20, 335);
        progressBar.Size = new Size(420, 24);
        progressBar.Minimum = 0;
        progressBar.Maximum = 100;

        statusLabel = new Label();
        statusLabel.Text = "Add your first step above.";
        statusLabel.Location = new Point(20, 366);
        statusLabel.Size = new Size(420, 20);
        statusLabel.TextAlign = ContentAlignment.MiddleCenter;

        clearDoneButton = new Button();
        clearDoneButton.Text = "Clear Finished Steps";
        clearDoneButton.Location = new Point(150, 390);
        clearDoneButton.Size = new Size(160, 28);
        clearDoneButton.Click += ClearDoneButton_Click;

        Controls.Add(promptLabel);
        Controls.Add(stepBox);
        Controls.Add(addButton);
        Controls.Add(stepList);
        Controls.Add(progressBar);
        Controls.Add(statusLabel);
        Controls.Add(clearDoneButton);
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        string step = stepBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(step))
        {
            return;
        }

        stepList.Items.Add(step);
        stepBox.Text = "";
        stepBox.Focus();
        UpdateProgress(stepList.CheckedItems.Count);
    }

    // WARNING: ItemCheck fires BEFORE the tick is applied, so at this moment
    // CheckedItems.Count is still the old number. e.NewValue tells us what the
    // box is about to become, so we adjust by one ourselves.
    private void StepList_ItemCheck(object sender, ItemCheckEventArgs e)
    {
        int done = stepList.CheckedItems.Count;

        if (e.NewValue == CheckState.Checked)
        {
            done = done + 1;
        }
        else
        {
            done = done - 1;
        }

        UpdateProgress(done);
    }

    private void ClearDoneButton_Click(object sender, EventArgs e)
    {
        // Walk backwards: removing an item shifts everything after it down,
        // which would make a forwards loop skip entries.
        for (int i = stepList.Items.Count - 1; i >= 0; i--)
        {
            if (stepList.GetItemChecked(i))
            {
                stepList.Items.RemoveAt(i);
            }
        }

        UpdateProgress(stepList.CheckedItems.Count);
    }

    private void UpdateProgress(int done)
    {
        int total = stepList.Items.Count;

        if (total == 0)
        {
            progressBar.Value = 0;
            statusLabel.Text = "Add your first step above.";
            return;
        }

        int percent = done * 100 / total;
        progressBar.Value = percent;

        if (done == total)
        {
            statusLabel.Text = "All " + total + " steps done. That counts. Go celebrate.";
        }
        else
        {
            statusLabel.Text = done + " of " + total + " done  (" + percent + "%)";
        }
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new ChecklistForm());
    }
}
