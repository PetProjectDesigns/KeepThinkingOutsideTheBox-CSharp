# Chapter 14 example projects, and the screenshots to take

These two solutions exist for one reason: so the four images Chapter 14 asks
for can be **real screenshots of Visual Studio on your machine** rather than
drawings of it.

They are **not** book project chapters. They sit outside the `Project-NN-*`
naming on purpose, so `!-BUILD-ALL.bat`, the verify harness and
`!-verify-drift.py` all ignore them (every one of those keys off `Project-*`).

Both build at **0 warnings / 0 errors** on the .NET 9 SDK, and both were
verified headlessly: 15 assertions covering the Designer's event wiring, the
four calculator operations, the divide-by-zero guard and the non-numeric
guard. **The code in these projects is the code Chapter 14 prints**, so a
screenshot taken here cannot disagree with the page.

Unlike the sixteen book projects, these are **Designer-based** (`Form1.cs` +
`Form1.Designer.cs`). That is deliberate and necessary: the chapter teaches
dragging controls from the Toolbox and editing them in the Properties window,
and a form built in code shows an **empty Designer surface**, so there would
be nothing to photograph.

---

## Example-01-ButtonAndLabel

Open **`Example-01-ButtonAndLabel\ButtonAndLabel.sln`**.

A window with a label reading "Enter a number:", a textbox, a button reading
"Click Me", and a second label that changes. Control names match the chapter
exactly: `button1`, `textBox1`, `label1`.

### Screenshot 1 - the Properties window, Button selected

*(Chapter 14, item 2: "Use the `Properties` window to change its `Text`
property")*

1. In Solution Explorer, double-click **`Form1.cs`** to open the Designer.
2. Click once on the **Click Me** button so it is selected (resize handles
   appear around it).
3. If the Properties window is not showing, press **F4**.
4. In the Properties window, scroll to the **Text** row. It reads `Click Me`.
5. Capture the Designer **and** the Properties window together, with the
   **Text** row visible. Pressing the **A-Z** (alphabetical) sort button at
   the top of the Properties window makes `Text` easy to find.

Save as: `Chapter-14-Properties-Button.png`

### Screenshot 2 - the Properties window, Label selected

*(Chapter 14, item 2: "Add a `label` and set its Text property")*

Same again, but click the **"Enter a number:"** label first. The **Text** row
reads `Enter a number:`.

Save as: `Chapter-14-Properties-Label.png`

### Screenshot 3 - the Toolbox and the Properties window together

*(Chapter 14, item 2, second half: the "A hands on example: Adding Controls"
step 03, "adjust their `position`, `size`, and `text`")*

With the Designer open, press **Ctrl+Alt+X** to show the **Toolbox**, and
**F4** for Properties. Click the textbox. Capture all three panels in one
shot: Toolbox on the left, form in the middle, Properties on the right, with
**Location**, **Size** and **Text** visible in the Properties list.

Save as: `Chapter-14-Adding-Controls.png`

### Screenshot 4 - the generated event handler

*(Chapter 14, item 3: an image under "Write code inside this method")*

1. In the Designer, **double-click the Click Me button**.
2. Visual Studio switches to the code editor with the cursor inside
   `button1_Click`.
3. Capture the code editor showing the `button1_Click` method with
   `label1.Text = "Button clicked!";` inside it.

Save as: `Chapter-14-Event-Handler.png`

**Note:** because the Click event is already wired in this project,
double-clicking jumps to the existing handler rather than creating a new one.
That is exactly what the reader sees the second time they double-click a
button, and the method shown is the one the chapter prints.

---

## Example-02-SimpleCalculator

Open **`Example-02-SimpleCalculator\SimpleCalculator.sln`**.

Two textboxes, four operator buttons (`+`, `-`, `*`, `/`) and a result label.
Control names match the chapter exactly: `textBox1`, `textBox2`, `buttonAdd`,
`buttonSubtract`, `buttonMultiply`, `buttonDivide`, `labelResult`. All four
handlers are **verbatim** the code printed in "Designing A Simple Calculator
App".

### Screenshot 5 - the finished calculator, running

*(Chapter 14, item 4: "needs an image from the ms visual studio")*

1. Press **F5** to run it.
2. Type `10` in the first box and `4` in the second.
3. Click **+**. The label reads `Result: 14`.
4. Capture the running window.

Save as: `Chapter-14-Calculator-Running.png`

### Screenshot 6 - optional, the calculator in the Designer

If you would rather the image show how it was *built* than how it *runs*,
open `Form1.cs` in the Designer and capture the laid-out form with the
Toolbox and Properties windows visible.

Save as: `Chapter-14-Calculator-Designer.png`

Either one works for item 4. If you take both, I will use the running window
in the chapter and keep the Designer shot in reserve.

---

## Where to put them

Leave each `.png` in **this** folder
(`Source\!-Chapter-14-Examples\`). Tell me they are there and I will place
them in the chapter, scaled to the text column and centred, with captions.

## One thing to watch while capturing

Visual Studio's **dark theme** gives a very dark screenshot, which prints as
a near-solid black block in a black-and-white paperback and costs ink without
showing detail. For print, **Tools > Theme > Blue** or **Light** reads far
better on the page. The colour Kindle edition is fine either way.
