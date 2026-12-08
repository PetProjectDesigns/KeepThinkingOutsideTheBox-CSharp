using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

public class DeclutterForm : Form
{
    private TextBox folderBox;
    private Button browseButton;
    private NumericUpDown daysUpDown;
    private Button scanButton;
    private Button archiveButton;
    private ProgressBar progressBar;
    private ListBox resultList;
    private Label summaryLabel;
    private Label statusLabel;

    private List<FileInfo> oldFiles = new List<FileInfo>();

    public DeclutterForm()
    {
        Text = "Downloads Declutterer";
        ClientSize = new Size(640, 480);
        BackColor = Color.FromArgb(250, 250, 245);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Label titleLabel = new Label();
        titleLabel.Text = "Nothing is deleted. Old files just move into an _Archive folder.";
        titleLabel.Font = new Font("Segoe UI", 9, FontStyle.Italic);
        titleLabel.ForeColor = Color.Gray;
        titleLabel.Location = new Point(20, 15);
        titleLabel.Size = new Size(600, 20);

        folderBox = new TextBox();
        folderBox.Location = new Point(20, 42);
        folderBox.Size = new Size(490, 25);
        folderBox.Font = new Font("Segoe UI", 9);
        folderBox.Text = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

        browseButton = new Button();
        browseButton.Text = "Browse...";
        browseButton.Location = new Point(520, 40);
        browseButton.Size = new Size(100, 28);
        browseButton.Click += BrowseButton_Click;

        Label daysLabel = new Label();
        daysLabel.Text = "Older than";
        daysLabel.Font = new Font("Segoe UI", 10);
        daysLabel.Location = new Point(20, 82);
        daysLabel.AutoSize = true;

        daysUpDown = new NumericUpDown();
        daysUpDown.Location = new Point(105, 79);
        daysUpDown.Size = new Size(70, 25);
        daysUpDown.Font = new Font("Segoe UI", 10);
        daysUpDown.Minimum = 7;
        daysUpDown.Maximum = 365;
        daysUpDown.Increment = 7;
        daysUpDown.Value = 30;

        Label daysLabel2 = new Label();
        daysLabel2.Text = "days";
        daysLabel2.Font = new Font("Segoe UI", 10);
        daysLabel2.Location = new Point(183, 82);
        daysLabel2.AutoSize = true;

        scanButton = new Button();
        scanButton.Text = "Scan";
        scanButton.Location = new Point(240, 78);
        scanButton.Size = new Size(120, 30);
        scanButton.Click += ScanButton_Click;

        archiveButton = new Button();
        archiveButton.Text = "Move Them To _Archive";
        archiveButton.Location = new Point(370, 78);
        archiveButton.Size = new Size(180, 30);
        archiveButton.Enabled = false;
        archiveButton.Click += ArchiveButton_Click;

        progressBar = new ProgressBar();
        progressBar.Location = new Point(20, 120);
        progressBar.Size = new Size(600, 18);
        progressBar.Maximum = 100;

        resultList = new ListBox();
        resultList.Location = new Point(20, 150);
        resultList.Size = new Size(600, 240);
        resultList.Font = new Font("Consolas", 9);

        summaryLabel = new Label();
        summaryLabel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        summaryLabel.ForeColor = Color.FromArgb(40, 90, 60);
        summaryLabel.Location = new Point(20, 400);
        summaryLabel.Size = new Size(600, 26);

        statusLabel = new Label();
        statusLabel.Font = new Font("Segoe UI", 9);
        statusLabel.ForeColor = Color.Gray;
        statusLabel.Location = new Point(20, 432);
        statusLabel.Size = new Size(600, 34);

        Controls.Add(titleLabel);
        Controls.Add(folderBox);
        Controls.Add(browseButton);
        Controls.Add(daysLabel);
        Controls.Add(daysUpDown);
        Controls.Add(daysLabel2);
        Controls.Add(scanButton);
        Controls.Add(archiveButton);
        Controls.Add(progressBar);
        Controls.Add(resultList);
        Controls.Add(summaryLabel);
        Controls.Add(statusLabel);

        summaryLabel.Text = "Pick a folder and press Scan.";
    }

    private void BrowseButton_Click(object sender, EventArgs e)
    {
        using (FolderBrowserDialog picker = new FolderBrowserDialog())
        {
            picker.SelectedPath = folderBox.Text;

            if (picker.ShowDialog() == DialogResult.OK)
            {
                folderBox.Text = picker.SelectedPath;
            }
        }
    }

    // ---- The scan ----

    // async void is allowed here, and ONLY here: event handlers
    private async void ScanButton_Click(object sender, EventArgs e)
    {
        await ScanAsync();
    }

    private async Task ScanAsync()
    {
        string folder = folderBox.Text.Trim();

        if (!Directory.Exists(folder))
        {
            statusLabel.Text = "That folder does not exist.";
            return;
        }

        int days = (int)daysUpDown.Value;

        scanButton.Enabled = false;
        archiveButton.Enabled = false;
        progressBar.Value = 0;
        resultList.Items.Clear();
        statusLabel.Text = "Scanning...";

        // Progress<int> hands each report back to the UI thread for you
        IProgress<int> progress = new Progress<int>(ShowProgress);

        try
        {
            // The await is what keeps the window alive while this runs
            oldFiles = await Task.Run(() => FindOldFiles(folder, days, progress));
        }
        catch (UnauthorizedAccessException)
        {
            statusLabel.Text = "Windows would not let me read that folder.";
            scanButton.Enabled = true;
            return;
        }
        catch (IOException error)
        {
            statusLabel.Text = "Could not read that folder: " + error.Message;
            scanButton.Enabled = true;
            return;
        }

        ShowResults();
        scanButton.Enabled = true;
    }

    // Ordinary synchronous code. It only becomes "background" because of Task.Run.
    private List<FileInfo> FindOldFiles(string folder, int days, IProgress<int> progress)
    {
        List<FileInfo> found = new List<FileInfo>();
        DirectoryInfo directory = new DirectoryInfo(folder);
        FileInfo[] everything = directory.GetFiles();
        DateTime cutoff = DateTime.Now.AddDays(-days);

        for (int i = 0; i < everything.Length; i++)
        {
            if (everything[i].LastWriteTime < cutoff)
            {
                found.Add(everything[i]);
            }

            if (progress != null)
            {
                progress.Report((i + 1) * 100 / everything.Length);
            }
        }

        return found;
    }

    private void ShowProgress(int percent)
    {
        progressBar.Value = percent;
    }

    private void ShowResults()
    {
        resultList.Items.Clear();
        long bytes = 0;

        foreach (FileInfo file in oldFiles)
        {
            resultList.Items.Add(DescribeFile(file));
            bytes = bytes + file.Length;
        }

        progressBar.Value = 100;

        if (oldFiles.Count == 0)
        {
            summaryLabel.Text = "Nothing that old. Enjoy the moment.";
            archiveButton.Enabled = false;
            statusLabel.Text = "Scan finished.";
            return;
        }

        string fileWord = " files, ";

        if (oldFiles.Count == 1)
        {
            fileWord = " file, ";
        }

        summaryLabel.Text = oldFiles.Count + fileWord + FormatSize(bytes)
                          + " you could put away";
        archiveButton.Enabled = true;
        statusLabel.Text = "Scan finished. Nothing has moved yet.";
    }

    private string DescribeFile(FileInfo file)
    {
        int age = (int)(DateTime.Now - file.LastWriteTime).TotalDays;
        return FormatSize(file.Length).PadLeft(10) + "   " + file.Name
             + "   (" + age + " days old)";
    }

    private string FormatSize(long bytes)
    {
        if (bytes >= 1024L * 1024L * 1024L)
        {
            return (bytes / (1024.0 * 1024.0 * 1024.0)).ToString("0.0") + " GB";
        }

        if (bytes >= 1024L * 1024L)
        {
            return (bytes / (1024.0 * 1024.0)).ToString("0.0") + " MB";
        }

        if (bytes >= 1024L)
        {
            return (bytes / 1024.0).ToString("0.0") + " KB";
        }

        return bytes + " bytes";
    }

    // ---- The move ----

    private async void ArchiveButton_Click(object sender, EventArgs e)
    {
        DialogResult answer = MessageBox.Show(
            "Move " + oldFiles.Count + " files into an _Archive folder?"
            + Environment.NewLine + Environment.NewLine + "Nothing is deleted.",
            "Tidy up", MessageBoxButtons.YesNo);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        await ArchiveAsync();
    }

    private async Task ArchiveAsync()
    {
        string folder = folderBox.Text.Trim();

        archiveButton.Enabled = false;
        scanButton.Enabled = false;
        progressBar.Value = 0;
        statusLabel.Text = "Moving...";

        IProgress<int> progress = new Progress<int>(ShowProgress);
        List<FileInfo> toMove = oldFiles;
        int moved = await Task.Run(() => ArchiveFiles(toMove, folder, progress));

        int skipped = toMove.Count - moved;
        oldFiles = new List<FileInfo>();
        resultList.Items.Clear();
        summaryLabel.Text = "Moved " + moved + " of " + toMove.Count + ".";

        if (skipped == 0)
        {
            statusLabel.Text = "Done. They are in the _Archive folder if you want them back.";
        }
        else
        {
            statusLabel.Text = "Done, but " + skipped
                             + " could not be moved (in use, or already there).";
        }

        scanButton.Enabled = true;
    }

    private int ArchiveFiles(List<FileInfo> files, string folder, IProgress<int> progress)
    {
        string archive = Path.Combine(folder, "_Archive");
        Directory.CreateDirectory(archive);      // does nothing if it already exists

        int moved = 0;

        for (int i = 0; i < files.Count; i++)
        {
            try
            {
                files[i].MoveTo(Path.Combine(archive, files[i].Name));
                moved = moved + 1;
            }
            catch (IOException)
            {
                // Locked, or a file of that name is already in the archive
            }
            catch (UnauthorizedAccessException)
            {
                // Read-only, or not ours to move
            }

            if (progress != null)
            {
                progress.Report((i + 1) * 100 / files.Count);
            }
        }

        return moved;
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new DeclutterForm());
    }
}
