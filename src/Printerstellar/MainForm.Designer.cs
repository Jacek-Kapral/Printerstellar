namespace Printerstellar;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        labelIp = new Label();
        textBoxIp = new TextBox();
        labelPrinterName = new Label();
        textBoxPrinterName = new TextBox();
        labelDriver = new Label();
        textBoxDriver = new TextBox();
        buttonBrowse = new Button();
        checkBoxUseModelAsName = new CheckBox();
        buttonInstall = new Button();
        labelStatus = new Label();
        SuspendLayout();

        // labelIp
        labelIp.AutoSize = true;
        labelIp.Location = new Point(20, 20);
        labelIp.Name = "labelIp";
        labelIp.Size = new Size(70, 15);
        labelIp.TabIndex = 0;
        labelIp.Text = "IP Address:";

        // textBoxIp
        textBoxIp.Location = new Point(20, 40);
        textBoxIp.Name = "textBoxIp";
        textBoxIp.Size = new Size(480, 23);
        textBoxIp.TabIndex = 1;

        // labelPrinterName
        labelPrinterName.AutoSize = true;
        labelPrinterName.Location = new Point(20, 80);
        labelPrinterName.Name = "labelPrinterName";
        labelPrinterName.Size = new Size(80, 15);
        labelPrinterName.TabIndex = 2;
        labelPrinterName.Text = "Printer Name:";

        // textBoxPrinterName
        textBoxPrinterName.Location = new Point(20, 100);
        textBoxPrinterName.Name = "textBoxPrinterName";
        textBoxPrinterName.Size = new Size(480, 23);
        textBoxPrinterName.TabIndex = 3;

        // labelDriver
        labelDriver.AutoSize = true;
        labelDriver.Location = new Point(20, 140);
        labelDriver.Name = "labelDriver";
        labelDriver.Size = new Size(80, 15);
        labelDriver.TabIndex = 4;
        labelDriver.Text = "Driver (.INF):";

        // textBoxDriver
        textBoxDriver.Location = new Point(20, 160);
        textBoxDriver.Name = "textBoxDriver";
        textBoxDriver.Size = new Size(380, 23);
        textBoxDriver.TabIndex = 5;

        // buttonBrowse
        buttonBrowse.Location = new Point(410, 159);
        buttonBrowse.Name = "buttonBrowse";
        buttonBrowse.Size = new Size(90, 25);
        buttonBrowse.TabIndex = 6;
        buttonBrowse.Text = "Browse...";
        buttonBrowse.UseVisualStyleBackColor = true;

        // checkBoxUseModelAsName
        checkBoxUseModelAsName.AutoSize = true;
        checkBoxUseModelAsName.Location = new Point(20, 200);
        checkBoxUseModelAsName.Name = "checkBoxUseModelAsName";
        checkBoxUseModelAsName.Size = new Size(290, 19);
        checkBoxUseModelAsName.TabIndex = 7;
        checkBoxUseModelAsName.Text = "Use selected driver model as printer name";
        checkBoxUseModelAsName.UseVisualStyleBackColor = true;

        // buttonInstall
        buttonInstall.Location = new Point(330, 240);
        buttonInstall.Name = "buttonInstall";
        buttonInstall.Size = new Size(170, 35);
        buttonInstall.TabIndex = 8;
        buttonInstall.Text = "INSTALL PRINTER";
        buttonInstall.UseVisualStyleBackColor = true;

        // labelStatus
        labelStatus.AutoSize = true;
        labelStatus.Location = new Point(20, 290);
        labelStatus.Name = "labelStatus";
        labelStatus.Size = new Size(90, 15);
        labelStatus.TabIndex = 9;
        labelStatus.Text = "Status: Ready";

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(520, 320);
        Controls.Add(labelStatus);
        Controls.Add(buttonInstall);
        Controls.Add(checkBoxUseModelAsName);
        Controls.Add(buttonBrowse);
        Controls.Add(textBoxDriver);
        Controls.Add(labelDriver);
        Controls.Add(textBoxPrinterName);
        Controls.Add(labelPrinterName);
        Controls.Add(textBoxIp);
        Controls.Add(labelIp);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Printerstellar";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label labelIp;
    private TextBox textBoxIp;
    private Label labelPrinterName;
    private TextBox textBoxPrinterName;
    private Label labelDriver;
    private TextBox textBoxDriver;
    private Button buttonBrowse;
    private CheckBox checkBoxUseModelAsName;
    private Button buttonInstall;
    private Label labelStatus;
}