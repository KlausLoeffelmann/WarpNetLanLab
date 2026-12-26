# Declarative adaptive layouts

## Contents

- [Canonical modal footer](#canonical-modal-footer)
- [Resizable viewport](#resizable-viewport)
- [Runtime minima](#runtime-minima)

## Canonical modal footer

Use this hierarchy for a fixed-border or resizable dialog:

```text
Form (AutoSize=false; AutoScroll=false; AutoScaleMode=Font)
  TableLayoutPanel (Dock=Fill; Percent100 row, then AutoSize row)
    Body viewport (Dock=Fill; the only scrolling surface)
      Options/input: AutoScroll panel with a Dock=Top content table
      Long messages: read-only multiline TextBox with vertical scrollbar
    Footer (non-scrolling; spans content columns)
      AutoSize outer table with a percent spacer and an AutoSize action cell
      AutoSize inner table with equal-percent button columns
```

Serialize controls, table styles, `AcceptButton`, `CancelButton`, and button
`DialogResult` in the Designer pair. Set `Button.AutoSizeMode = GrowAndShrink`;
minimum size must fit the captions measured in the effective font. A long
caption can wrap at a deliberate line break. Do not position buttons with
pixels computed before the Form is sized. Transpose the inner table for a
vertical footer; do not use a flow panel for commands.

At runtime, after the owner, font, and DPI are known:

1. Get the owner monitor's working area. Subtract non-client chrome when
   turning that outer size cap into a `ClientSize` cap.
2. Choose a useful wrapping width before measuring height. Include margins,
   padding, scrollbar, and footer minima. Preserve paragraph breaks; test a
   long path or an unbroken diagnostic token, not just a short English prompt.
3. Measure the body at the chosen width, and limit its height to the space
   left after the footer. Center over the owner and clamp the outer rectangle
   to the working area. Overflow belongs to the body, never the footer.
4. On a confirmation, focus the safe action without selecting the whole body.
   Verify Enter, Escape, keyboard scrolling, complete captions, and localization.

An AutoSize Form around docked content, an unconstrained preferred size used
as a viewport minimum, or a second percent spring each defeats this contract.
See [layout-rules.md](layout-rules.md) and [window-state.md](window-state.md).

## Resizable viewport

A resizable form uses `Dock = Fill` on the root. Bounded inputs use AutoSize rows, then one empty Percent 100 spring, then the AutoSize footer row. The footer is still the nested pair above, column 0, spanning every column.

A grid or tab viewport that must fill spare height is that single Percent row. Do not add another Percent 100 row in front of the footer. Two 100% rows split the client and can halve the grid. Do not set the grid row to AutoSize so an empty spring can exist. Nest the viewport in one content region if the page also needs a gap. A content-sized dialog has no spring. Do not leave `InitializeComponent` in the logic partial.

## Runtime minima

Editor minimum widths run in the main partial after font and layout have settled. Call `EditorWidths.Apply(root)`. It is not serialized. The callable API is that one method.

Do not derive chrome from `GetPreferredSize`, from `child.Text`, or from the previous `MinimumSize.Width`. `GetPreferredSize` applies `MinimumSize`, so a filled or already-minimum control undercounts chrome and the next pass can grow. Do not construct a probe control: its `DeviceDpi` can be the system DPI rather than the host. Do not clear live `Text`. Measure capacity with `TextRenderer.MeasureText` and the control's settled `Font` only. Do not multiply that font by `DeviceDpi`.

Chrome is the realized non-client difference, not the allocated width. `TextBox` and `MaskedTextBox` use `Width - ClientSize.Width`. `NumericUpDown` uses `Width -` the inner `TextBoxBase.ClientSize.Width`, which includes the buttons. Walk `Controls`; do not use reflection. `ComboBox` has no separate public button metric, so add `PreferredHeight` as the font-native chrome allowance. A 1..100 `NumericUpDown` measures `"WWWW"` because 100 has three integer digits plus one air `W`. A masked editor measures the longer of `TextCapacity` and `Mask`, so a long date or currency mask is not stuck at six `W`s. `IntegerDigits` divides the truncated value while it is outside -10..10. It does not call `decimal.Abs`, which overflows `decimal.MinValue`. A non-positive measured width throws rather than leaving the previous minimum.

Matched editors are leaves. Do not set a minimum on the up-down edit or a combo's inner child. Replace `MinimumSize.Width`. Never add to the previous width. If the client width is still 0, chrome is 0 rather than a guessed constant. Apply again after the handle and layout exist. `PreferredSize` is read-only. A specialized masked editor may override `GetPreferredSize` and `SetBoundsCore` instead of joining a new base class.

```csharp
internal static class EditorWidths
{
    public const string TextCapacity = "WWWWWW";

    public static void Apply(Control root)
    {
        ArgumentNullException.ThrowIfNull(root);
        Visit(root);
    }

    private static void Visit(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            switch (child)
            {
                case NumericUpDown numeric:
                    AssignWidth(numeric, NumericWidth(numeric));
                    break;
                case ComboBox combo:
                    AssignWidth(combo, Measure(combo, TextCapacity) + combo.PreferredHeight);
                    break;
                case MaskedTextBox masked:
                    int capacity = Math.Max(TextCapacity.Length, masked.Mask.Length);
                    AssignWidth(masked, Measure(masked, new string('W', capacity)) + HorizontalChrome(masked));
                    break;
                case TextBox box:
                    AssignWidth(box, Measure(box, TextCapacity) + HorizontalChrome(box));
                    break;
                default:
                    Visit(child);
                    break;
            }
        }
    }

    private static void AssignWidth(Control child, int width)
    {
        if (width <= 0)
        {
            throw new InvalidOperationException("The input width measurement must be positive.");
        }

        child.MinimumSize = new Size(width, child.MinimumSize.Height);
    }

    private static int Measure(Control child, string sample)
        => TextRenderer.MeasureText(sample, child.Font).Width;

    private static int HorizontalChrome(Control child)
    {
        if (child.ClientSize.Width <= 0)
        {
            return 0;
        }

        return Math.Max(0, child.Width - child.ClientSize.Width);
    }

    private static int NumericWidth(NumericUpDown numeric)
    {
        int digits = Math.Max(IntegerDigits(numeric.Minimum), IntegerDigits(numeric.Maximum));
        int count = digits + 1;
        if (numeric.Minimum < 0)
        {
            count++;
        }

        string sample = new string('W', count);
        if (numeric.DecimalPlaces > 0)
        {
            sample = sample + "." + new string('W', numeric.DecimalPlaces);
        }

        return Measure(numeric, sample) + NumericChrome(numeric);
    }

    private static int NumericChrome(NumericUpDown numeric)
    {
        foreach (Control child in numeric.Controls)
        {
            if (child is TextBoxBase edit && edit.ClientSize.Width > 0)
            {
                return Math.Max(0, numeric.Width - edit.ClientSize.Width);
            }
        }

        return 0;
    }

    private static int IntegerDigits(decimal value)
    {
        decimal whole = decimal.Truncate(value);
        int digits = 1;
        while (whole >= 10m || whole <= -10m)
        {
            whole /= 10m;
            digits++;
        }

        return digits;
    }
}
```
