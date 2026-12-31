using System.Globalization;

namespace KalkulatorBetonu;

internal sealed class MainForm : Form
{
    private const decimal AreaMm2 = 150m * 150m;
    private readonly TextBox _strengthInput = new();
    private readonly Label _forceOutput = new();
    private readonly Label _status = new();
    private bool _formattingInput;

    public MainForm()
    {
        Text = "Kalkulator ściskania betonu";
        var iconPath = Path.Combine(AppContext.BaseDirectory, "app.ico");
        if (File.Exists(iconPath))
        {
            Icon = new Icon(iconPath);
        }

        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = true;
        ClientSize = new Size(520, 415);
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(245, 247, 250);

        var title = new Label
        {
            Text = "Przelicznik MPa → kN",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.FromArgb(24, 49, 83),
            AutoSize = true,
            Location = new Point(32, 24)
        };
        var description = new Label
        {
            Text = "Badanie ściskania betonowej kostki 150 × 150 mm",
            AutoSize = true,
            ForeColor = Color.FromArgb(83, 96, 112),
            Location = new Point(35, 72)
        };

        var card = new Panel
        {
            Location = new Point(32, 116),
            Size = new Size(456, 228),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var inputLabel = new Label
        {
            Text = "Wytrzymałość na ściskanie",
            AutoSize = true,
            Location = new Point(20, 20)
        };
        _strengthInput.Location = new Point(20, 50);
        _strengthInput.Size = new Size(300, 32);
        _strengthInput.Font = new Font("Segoe UI", 16F);
        _strengthInput.Text = "30,00";
        _strengthInput.AccessibleName = "Wytrzymałość w MPa";
        var unit = new Label
        {
            Text = "MPa",
            AutoSize = true,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(83, 96, 112),
            Location = new Point(334, 54)
        };

        var divider = new Label
        {
            Text = "Wymagana siła prasy",
            AutoSize = true,
            Location = new Point(20, 102)
        };
        _forceOutput.Text = "675 kN";
        _forceOutput.AutoSize = true;
        _forceOutput.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
        _forceOutput.ForeColor = Color.FromArgb(18, 123, 92);
        _forceOutput.Location = new Point(20, 128);
        _forceOutput.AccessibleName = "Obliczona siła w kN";

        card.Controls.Add(inputLabel);
        card.Controls.Add(_strengthInput);
        card.Controls.Add(unit);
        card.Controls.Add(divider);
        card.Controls.Add(_forceOutput);

        _status.AutoSize = true;
        _status.ForeColor = Color.FromArgb(176, 54, 54);
        _status.Location = new Point(35, 350);

        var formula = new Label
        {
            Text = "Wzór: siła [kN] = MPa × 150 × 150 / 1000",
            AutoSize = true,
            ForeColor = Color.FromArgb(83, 96, 112),
            Location = new Point(35, 380)
        };

        Controls.Add(title);
        Controls.Add(description);
        Controls.Add(card);
        Controls.Add(_status);
        Controls.Add(formula);
        _strengthInput.TextChanged += HandleInputChanged;
        _strengthInput.KeyPress += HandleDigitAfterCompletedValue;
        AcceptButton = null;
        Recalculate();
    }

    private void HandleInputChanged(object? sender, EventArgs e)
    {
        if (_formattingInput)
        {
            return;
        }

        var value = _strengthInput.Text;
        if (value.Length == 2 && value.All(char.IsDigit)
            && _strengthInput.SelectionStart == value.Length)
        {
            _formattingInput = true;
            _strengthInput.Text = $"{value},";
            _strengthInput.SelectionStart = _strengthInput.TextLength;
            _formattingInput = false;
        }

        Recalculate();
    }

    private void HandleDigitAfterCompletedValue(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsDigit(e.KeyChar) || _strengthInput.SelectionLength > 0
            || _strengthInput.SelectionStart != _strengthInput.TextLength
            || !HasTwoDecimalPlaces(_strengthInput.Text))
        {
            return;
        }

        _strengthInput.Clear();
    }

    private static bool HasTwoDecimalPlaces(string value)
    {
        var separatorIndex = Math.Max(value.LastIndexOf('.'), value.LastIndexOf(','));
        if (separatorIndex <= 0 || value.Length - separatorIndex - 1 != 2)
        {
            return false;
        }

        return value[..separatorIndex].All(char.IsDigit)
            && value[(separatorIndex + 1)..].All(char.IsDigit);
    }

    private void Recalculate()
    {
        var text = _strengthInput.Text.Trim();
        var normalizedText = text.Replace(',', '.');
        if (!decimal.TryParse(
                normalizedText,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out var strength))
        {
            ShowInputError("Wpisz poprawną wartość liczbową.");
            return;
        }

        if (strength < 0)
        {
            ShowInputError("Wytrzymałość nie może być ujemna.");
            return;
        }

        var maxStrength = decimal.MaxValue / AreaMm2 * 1000m;
        if (strength > maxStrength)
        {
            ShowInputError("Podana wartość jest zbyt duża do przeliczenia.");
            return;
        }

        var forceKn = strength * AreaMm2 / 1000m;
        _forceOutput.Text = $"{forceKn.ToString("0.###", CultureInfo.CurrentCulture)} kN";
        _status.Text = "";
    }

    private void ShowInputError(string message)
    {
        _forceOutput.Text = "— kN";
        _status.Text = message;
    }
}
