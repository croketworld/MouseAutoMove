using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using MouseAutoMove.Core;

namespace MouseAutoMove;

/// <summary>Small window, always on top, that starts and stops the movement of the mouse.</summary>
[SuppressMessage("Reliability", "CA2213", Justification = "The form's control hierarchy disposes these child controls.")]
internal sealed class MainForm : Form
{
    private const string SupportUrl = "https://github.com/croketworld/MouseAutoMove/issues/new";

    private readonly MouseMover _mover;
    private readonly Label _status = new() { Name = "lblStatus", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, AutoSize = true, Margin = new Padding(3, 3, 3, 9) };
    private readonly Button _startStop = new() { Name = "btnStartStop", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat };
    private readonly CheckBox _stopOver = new() { Name = "chkStopOver", AutoSize = true, Margin = new Padding(3, 9, 3, 9) };
    private readonly Label _languageLabel = new() { Name = "lblLanguage", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly ComboBox _language = new() { Name = "comboLanguage", DropDownStyle = ComboBoxStyle.DropDownList, Width = 110 };
    private readonly Button _support = new() { Name = "btnSupport", AutoSize = true };
    private readonly Font _bigFont;
    private CancellationTokenSource? _running;
    private Func<string> _message = static () => Local.T("Pulsa el botón para empezar a mover el ratón.", "Press the button to start moving the mouse.");

    /// <summary>Creates the window.</summary>
    /// <param name="mover">Moves the mouse.</param>
    public MainForm(MouseMover mover)
    {
        ArgumentNullException.ThrowIfNull(mover);
        _mover = mover;
        _bigFont = new Font("Segoe UI", 14F, FontStyle.Bold);

        // Until the end, so that the scale of the screen also reaches the controls.
        SuspendLayout();
        Name = "MainForm";
        Text = ProductName;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96, 96);
        StartPosition = FormStartPosition.CenterScreen;
        TopMost = true;
        MaximizeBox = false;
        ClientSize = new Size(460, 240);
        MinimumSize = Size;
        AcceptButton = _startStop;
        _startStop.Font = _bigFont;
        BuildLayout();
        _language.Items.AddRange(["Español", "English"]);
        _language.SelectedIndex = Local.IsSpanish ? 0 : 1;
        ApplyTexts();
        ResumeLayout(performLayout: false);
        PerformLayout();

        _mover.StopArea = () => _stopOver.Checked ? Bounds : null;
        _startStop.Click += async (_, _) => await StartOrStopAsync().ConfigureAwait(true);
        _support.Click += (_, _) => ShowSupport();
        _language.SelectedIndexChanged += (_, _) => ApplyTexts();
        FormClosing += (_, _) => _running?.Cancel();
    }

    /// <summary>Opens a web page. The tests change it.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal Action<string> OpenPage { get; set; } = static address => Process.Start(new ProcessStartInfo(address) { UseShellExecute = true })?.Dispose();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _bigFont.Dispose();
        base.Dispose(disposing);
    }

    [SuppressMessage("Reliability", "CA2000", Justification = "The parent controls own and dispose the panels.")]
    private void BuildLayout()
    {
        var footer = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.Controls.Add(_languageLabel, 0, 0);
        footer.Controls.Add(_language, 1, 0);
        footer.Controls.Add(_support, 2, 0);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
        foreach (var style in new RowStyle[] { new(SizeType.AutoSize), new(SizeType.Percent, 100), new(SizeType.AutoSize), new(SizeType.AutoSize) })
            root.RowStyles.Add(style);
        root.Controls.Add(_status, 0, 0);
        root.Controls.Add(_startStop, 0, 1);
        root.Controls.Add(_stopOver, 0, 2);
        root.Controls.Add(footer, 0, 3);
        Controls.Add(root);
    }

    private void ApplyTexts()
    {
        // An await brings back the language that was in use when it began, so the chosen one is set each time.
        Local.TryUse(_language.SelectedIndex == 0 ? "es" : "en");
        var isMoving = _running is not null;
        _status.Text = _message();
        _startStop.Text = isMoving ? Local.T("&Parar", "&Stop") : Local.T("&Empezar", "&Start");
        _startStop.BackColor = isMoving ? Color.SaddleBrown : Color.MediumAquamarine;
        _startStop.ForeColor = isMoving ? Color.White : Color.Black;
        _stopOver.Text = Local.T("Parar cuando el ratón &vuelva a esta ventana", "Stop when the mouse comes &back to this window");
        _languageLabel.Text = Local.T("Idioma:", "Language:");
        _support.Text = Local.T("&Informar de un problema", "&Report a problem");
    }

    private async Task StartOrStopAsync()
    {
        if (_running is not null)
        {
            await _running.CancelAsync().ConfigureAwait(true);
            return;
        }

        using var running = new CancellationTokenSource();
        _running = running;
        var started = TimeOnly.FromDateTime(DateTime.Now);
        _message = () => MovementMessages.Started(started);
        ApplyTexts();
        var end = await _mover.RunAsync(running.Token).ConfigureAwait(true);
        _running = null;
        if (IsDisposed)
            return;
        _message = () => MovementMessages.Ended(end);
        ApplyTexts();
    }

    private void ShowSupport()
    {
        try
        {
            OpenPage(SupportUrl);
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
        {
            MessageBox.Show(this, SupportUrl, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
