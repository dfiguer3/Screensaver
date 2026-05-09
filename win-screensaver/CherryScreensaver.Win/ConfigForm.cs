namespace CherryScreensaver;

internal sealed class ConfigForm : Form
{
  public ConfigForm()
  {
    Text = "Cherry Screensaver";
    StartPosition = FormStartPosition.CenterScreen;
    FormBorderStyle = FormBorderStyle.FixedDialog;
    MaximizeBox = false;
    MinimizeBox = false;
    ShowInTaskbar = true;
    ClientSize = new Size(420, 170);

    var title = new Label
    {
      AutoSize = false,
      Dock = DockStyle.Top,
      Height = 54,
      TextAlign = ContentAlignment.MiddleLeft,
      Padding = new Padding(14, 12, 14, 0),
      Font = new Font(Font.FontFamily, 11, FontStyle.Bold),
      Text = "Cherry Screensaver",
    };

    var desc = new Label
    {
      AutoSize = false,
      Dock = DockStyle.Top,
      Height = 60,
      TextAlign = ContentAlignment.TopLeft,
      Padding = new Padding(14, 0, 14, 0),
      Text = "No settings yet.\r\nSelect this .scr in Windows Screen Saver settings.",
    };

    var close = new Button
    {
      Text = "Close",
      Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
      Size = new Size(100, 30),
      Location = new Point(ClientSize.Width - 114, ClientSize.Height - 44),
      DialogResult = DialogResult.OK,
    };

    AcceptButton = close;
    Controls.Add(close);
    Controls.Add(desc);
    Controls.Add(title);
  }
}

