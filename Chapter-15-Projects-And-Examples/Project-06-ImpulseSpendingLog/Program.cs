using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

// One purchase, and the honest bit: what set it off, and how you felt after.
public class Purchase
{
    public string Item { get; set; }
    public decimal Amount { get; set; }        // decimal, never double, for money
    public DateTime When { get; set; }
    public string Trigger { get; set; }
    public bool Regretted { get; set; }

    public Purchase(string item, decimal amount, DateTime when,
                    string trigger, bool regretted)
    {
        Item = item;
        Amount = amount;
        When = when;
        Trigger = trigger;
        Regretted = regretted;
    }

    // One line of the file. InvariantCulture keeps the decimal point a POINT.
    public string ToCsv()
    {
        return Item + ","
             + Amount.ToString("0.00", CultureInfo.InvariantCulture) + ","
             + When.ToString("yyyy-MM-dd HH:mm") + ","
             + Trigger + ","
             + Regretted;
    }

    // Turns a line back into a Purchase, or null if the line is damaged.
    public static Purchase FromCsv(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        string[] parts = line.Split(',');

        if (parts.Length != 5)
        {
            return null;
        }

        decimal amount;
        DateTime when;
        bool regretted;

        // Every one of these can fail, and none of them is allowed to crash
        if (!decimal.TryParse(parts[1], NumberStyles.Number,
                              CultureInfo.InvariantCulture, out amount))
        {
            return null;
        }

        if (!DateTime.TryParse(parts[2], out when))
        {
            return null;
        }

        if (!bool.TryParse(parts[4], out regretted))
        {
            return null;
        }

        return new Purchase(parts[0], amount, when, parts[3], regretted);
    }

    public override string ToString()
    {
        string flag = "    ";

        if (Regretted)
        {
            flag = " !  ";
        }

        return flag + When.ToString("MMM dd") + "  "
             + Amount.ToString("0.00").PadLeft(8) + "  "
             + Item + "  (" + Trigger + ")";
    }
}

public class SpendingForm : Form
{
    private TextBox itemBox;
    private TextBox amountBox;
    private ComboBox triggerBox;
    private CheckBox regretCheck;
    private Button addButton;
    private Button saveButton;
    private Button loadButton;
    private Button removeButton;
    private ListBox logList;
    private Label totalLabel;
    private Label statusLabel;

    private List<Purchase> purchases = new List<Purchase>();
    private string logPath;

    private static readonly string[] Triggers =
    {
        "Bored", "Tired", "Stressed", "It was on sale", "Excited"
    };

    public SpendingForm()
    {
        Text = "Impulse Spending Log";
        ClientSize = new Size(620, 455);
        BackColor = Color.FromArgb(250, 250, 245);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        // The file sits next to the program itself
        logPath = Path.Combine(Application.StartupPath, "impulse-spending-log.csv");

        Label promptLabel = new Label();
        promptLabel.Text = "No judgement. Just the number, and what set it off.";
        promptLabel.Font = new Font("Segoe UI", 9, FontStyle.Italic);
        promptLabel.ForeColor = Color.Gray;
        promptLabel.Location = new Point(20, 15);
        promptLabel.Size = new Size(580, 20);

        itemBox = new TextBox();
        itemBox.Location = new Point(20, 40);
        itemBox.Size = new Size(220, 25);
        itemBox.Font = new Font("Segoe UI", 10);
        itemBox.MaxLength = 40;

        // A plain TextBox on purpose - this is where TryParse earns its keep
        amountBox = new TextBox();
        amountBox.Location = new Point(250, 40);
        amountBox.Size = new Size(80, 25);
        amountBox.Font = new Font("Segoe UI", 10);

        triggerBox = new ComboBox();
        triggerBox.Location = new Point(340, 40);
        triggerBox.Size = new Size(130, 25);
        triggerBox.Font = new Font("Segoe UI", 10);
        triggerBox.DropDownStyle = ComboBoxStyle.DropDownList;

        foreach (string trigger in Triggers)
        {
            triggerBox.Items.Add(trigger);
        }

        triggerBox.SelectedIndex = 0;

        regretCheck = new CheckBox();
        regretCheck.Text = "I regret it";
        regretCheck.Font = new Font("Segoe UI", 10);
        regretCheck.Location = new Point(485, 42);
        regretCheck.Size = new Size(115, 24);

        addButton = new Button();
        addButton.Text = "Log It";
        addButton.Location = new Point(20, 78);
        addButton.Size = new Size(110, 30);
        addButton.Click += AddButton_Click;

        saveButton = new Button();
        saveButton.Text = "Save";
        saveButton.Location = new Point(140, 78);
        saveButton.Size = new Size(100, 30);
        saveButton.Click += SaveButton_Click;

        loadButton = new Button();
        loadButton.Text = "Load";
        loadButton.Location = new Point(250, 78);
        loadButton.Size = new Size(100, 30);
        loadButton.Click += LoadButton_Click;

        removeButton = new Button();
        removeButton.Text = "Remove Selected";
        removeButton.Location = new Point(360, 78);
        removeButton.Size = new Size(140, 30);
        removeButton.Click += RemoveButton_Click;

        logList = new ListBox();
        logList.Location = new Point(20, 120);
        logList.Size = new Size(580, 230);
        logList.Font = new Font("Consolas", 10);

        totalLabel = new Label();
        totalLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        totalLabel.ForeColor = Color.FromArgb(40, 90, 60);
        totalLabel.Location = new Point(20, 360);
        totalLabel.Size = new Size(580, 26);

        statusLabel = new Label();
        statusLabel.Font = new Font("Segoe UI", 8);
        statusLabel.ForeColor = Color.Gray;
        statusLabel.Location = new Point(20, 392);
        statusLabel.Size = new Size(580, 50);

        Controls.Add(promptLabel);
        Controls.Add(itemBox);
        Controls.Add(amountBox);
        Controls.Add(triggerBox);
        Controls.Add(regretCheck);
        Controls.Add(addButton);
        Controls.Add(saveButton);
        Controls.Add(loadButton);
        Controls.Add(removeButton);
        Controls.Add(logList);
        Controls.Add(totalLabel);
        Controls.Add(statusLabel);

        RefreshList();
        statusLabel.Text = "File: " + logPath;
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        AddPurchase();
    }

    private void AddPurchase()
    {
        string item = itemBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(item))
        {
            statusLabel.Text = "What did you buy?";
            return;
        }

        // A comma would split this row in two when it is written to the file
        item = item.Replace(',', ' ');

        decimal amount;

        // User input, so parse it the way THIS computer writes numbers
        if (!decimal.TryParse(amountBox.Text.Trim(), out amount))
        {
            statusLabel.Text = "That amount does not look like a number. Try 12.99";
            return;
        }

        if (amount <= 0)
        {
            statusLabel.Text = "An amount has to be more than zero.";
            return;
        }

        purchases.Add(new Purchase(item, amount, DateTime.Now,
                                   (string)triggerBox.SelectedItem,
                                   regretCheck.Checked));

        itemBox.Text = "";
        amountBox.Text = "";
        regretCheck.Checked = false;
        itemBox.Focus();
        RefreshList();
        statusLabel.Text = "Logged. Nothing bad happens next.";
    }

    private void RemoveButton_Click(object sender, EventArgs e)
    {
        RemovePurchase(logList.SelectedIndex);
    }

    private void RemovePurchase(int index)
    {
        if (index < 0 || index >= purchases.Count)
        {
            statusLabel.Text = "Pick a line in the list first.";
            return;
        }

        purchases.RemoveAt(index);
        RefreshList();
        statusLabel.Text = "Removed.";
    }

    // ---- The file, and everything that can go wrong with it ----

    private void SaveButton_Click(object sender, EventArgs e)
    {
        SaveToFile();
    }

    // Not called Save/Load: a Form already HAS a Load, and hiding it warns
    private void SaveToFile()
    {
        List<string> lines = new List<string>();

        foreach (Purchase purchase in purchases)
        {
            lines.Add(purchase.ToCsv());
        }

        try
        {
            File.WriteAllLines(logPath, lines);
            statusLabel.Text = "Saved " + lines.Count + " lines to " + logPath;
        }
        catch (UnauthorizedAccessException)
        {
            statusLabel.Text = "Windows would not let me write there. Try another folder.";
        }
        catch (IOException error)
        {
            statusLabel.Text = "Could not save: " + error.Message;
        }
    }

    private void LoadButton_Click(object sender, EventArgs e)
    {
        LoadFromFile();
    }

    private void LoadFromFile()
    {
        if (!File.Exists(logPath))
        {
            statusLabel.Text = "No file yet. Log something and press Save.";
            return;
        }

        string[] lines;

        try
        {
            lines = File.ReadAllLines(logPath);
        }
        catch (IOException error)
        {
            statusLabel.Text = "Could not read the file: " + error.Message;
            return;
        }

        purchases.Clear();
        int skipped = 0;

        foreach (string line in lines)
        {
            Purchase purchase = Purchase.FromCsv(line);

            if (purchase == null)
            {
                skipped = skipped + 1;      // one bad line must not lose the rest
            }
            else
            {
                purchases.Add(purchase);
            }
        }

        RefreshList();

        if (skipped == 0)
        {
            statusLabel.Text = "Loaded " + purchases.Count + " purchases.";
            return;
        }

        string lineWord = " damaged lines.";

        if (skipped == 1)
        {
            lineWord = " damaged line.";
        }

        statusLabel.Text = "Loaded " + purchases.Count + " purchases, skipped "
                         + skipped + lineWord;
    }

    // ---- What it all adds up to ----

    private decimal TotalSpent()
    {
        decimal total = 0;

        foreach (Purchase purchase in purchases)
        {
            total = total + purchase.Amount;
        }

        return total;
    }

    private decimal TotalRegretted()
    {
        decimal total = 0;

        foreach (Purchase purchase in purchases)
        {
            if (purchase.Regretted)
            {
                total = total + purchase.Amount;
            }
        }

        return total;
    }

    private int RegretPercent()
    {
        decimal spent = TotalSpent();

        if (spent == 0)
        {
            return 0;         // no dividing by nothing
        }

        return (int)Math.Round(TotalRegretted() / spent * 100,
                               MidpointRounding.AwayFromZero);
    }

    private void RefreshList()
    {
        logList.Items.Clear();

        foreach (Purchase purchase in purchases)
        {
            logList.Items.Add(purchase);
        }

        if (purchases.Count == 0)
        {
            totalLabel.Text = "Nothing logged yet.";
            return;
        }

        totalLabel.Text = purchases.Count + " purchases   |   "
                        + TotalSpent().ToString("C") + " spent   |   "
                        + TotalRegretted().ToString("C") + " regretted ("
                        + RegretPercent() + "%)";
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new SpendingForm());
    }
}
