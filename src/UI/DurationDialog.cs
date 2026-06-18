using System.Drawing;

namespace Amphetamine.UI;

/// <summary>Small modal dialog to enter a custom session length.</summary>
internal sealed class DurationDialog : Form
{
    private readonly NumericUpDown _hours;
    private readonly NumericUpDown _minutes;

    public TimeSpan SelectedDuration =>
        TimeSpan.FromMinutes((double)_hours.Value * 60 + (double)_minutes.Value);

    public DurationDialog()
    {
        Text = "自定义会话时长";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(300, 130);

        var lblH = new Label { Text = "小时", Left = 24, Top = 28, AutoSize = true };
        _hours = new NumericUpDown { Left = 70, Top = 25, Width = 60, Minimum = 0, Maximum = 24, Value = 1 };

        var lblM = new Label { Text = "分钟", Left = 160, Top = 28, AutoSize = true };
        _minutes = new NumericUpDown { Left = 210, Top = 25, Width = 60, Minimum = 0, Maximum = 59, Value = 0 };

        var ok = new Button { Text = "开始", Left = 112, Top = 80, Width = 75, DialogResult = DialogResult.OK };
        var cancel = new Button { Text = "取消", Left = 197, Top = 80, Width = 75, DialogResult = DialogResult.Cancel };

        ok.Click += (_, _) =>
        {
            if (SelectedDuration <= TimeSpan.Zero)
            {
                MessageBox.Show("请输入大于 0 的时长。", "Amphetamine",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.None; // keep dialog open
            }
        };

        Controls.AddRange(new Control[] { lblH, _hours, lblM, _minutes, ok, cancel });
        AcceptButton = ok;
        CancelButton = cancel;
    }
}
