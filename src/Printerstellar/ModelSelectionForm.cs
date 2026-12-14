namespace Printerstellar;

public class ModelSelectionForm : Form
{
    private readonly ListBox _listBox;
    public string SelectedModel => _listBox.SelectedItem?.ToString() ?? string.Empty;

    public ModelSelectionForm(IReadOnlyList<string> models)
    {
        Text = "Select Printer Model";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(420, 320);

        var label = new Label
        {
            Text = "Driver contains multiple models. Select one:",
            Location = new Point(15, 15),
            Size = new Size(390, 20)
        };

        _listBox = new ListBox
        {
            Location = new Point(15, 45),
            Size = new Size(390, 220)
        };
        foreach (var m in models)
            _listBox.Items.Add(m);
        if (_listBox.Items.Count > 0)
            _listBox.SelectedIndex = 0;

        var okButton = new Button
        {
            Text = "OK",
            Location = new Point(240, 275),
            Size = new Size(75, 30),
            DialogResult = DialogResult.OK
        };

        var cancelButton = new Button
        {
            Text = "Cancel",
            Location = new Point(330, 275),
            Size = new Size(75, 30),
            DialogResult = DialogResult.Cancel
        };

        _listBox.DoubleClick += (_, _) =>
        {
            if (_listBox.SelectedItem != null)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        };

        Controls.Add(label);
        Controls.Add(_listBox);
        Controls.Add(okButton);
        Controls.Add(cancelButton);
        AcceptButton = okButton;
        CancelButton = cancelButton;
    }
}