namespace NetLanLab.App.Views;

partial class MainView
{
    /// <summary>
    /// Clean up any resources being used.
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        _menuStrip = new MenuStrip();
        _tsmFile = new ToolStripMenuItem();
        mainViewModelBindingSource = new BindingSource(components);
        quitToolStripMenuItem = new ToolStripMenuItem();
        _tsmTools = new ToolStripMenuItem();
        _tsmOptions = new ToolStripMenuItem();
        _tsmHelp = new ToolStripMenuItem();
        _tsmInfo = new ToolStripMenuItem();
        _statusStrip = new StatusStrip();
        _tslStatusInfo = new ToolStripStatusLabel();
        toolStripStatusLabel2 = new ToolStripStatusLabel();
        _menuStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)mainViewModelBindingSource).BeginInit();
        _statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // _menuStrip
        // 
        _menuStrip.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        _menuStrip.ImageScalingSize = new Size(24, 24);
        _menuStrip.Items.AddRange(new ToolStripItem[] { _tsmFile, _tsmTools, _tsmHelp });
        _menuStrip.Location = new Point(0, 0);
        _menuStrip.Name = "_menuStrip";
        _menuStrip.Padding = new Padding(7, 2, 0, 2);
        _menuStrip.Size = new Size(1089, 49);
        _menuStrip.TabIndex = 0;
        _menuStrip.Text = "menuStrip1";
        // 
        // _tsmFile
        // 
        _tsmFile.DataBindings.Add(new Binding("Command", mainViewModelBindingSource, "TopLevelMenuCommandCommand", true));
        _tsmFile.DropDownItems.AddRange(new ToolStripItem[] { quitToolStripMenuItem });
        _tsmFile.Name = "_tsmFile";
        _tsmFile.Size = new Size(83, 45);
        _tsmFile.Text = "&File";
        // 
        // mainViewModelBindingSource
        // 
        mainViewModelBindingSource.DataSource = typeof(ViewModels.MainViewModel);
        // 
        // quitToolStripMenuItem
        // 
        quitToolStripMenuItem.Name = "quitToolStripMenuItem";
        quitToolStripMenuItem.Size = new Size(212, 50);
        quitToolStripMenuItem.Text = "Quit";
        // 
        // _tsmTools
        // 
        _tsmTools.DataBindings.Add(new Binding("Command", mainViewModelBindingSource, "TopLevelMenuCommandCommand", true));
        _tsmTools.DropDownItems.AddRange(new ToolStripItem[] { _tsmOptions });
        _tsmTools.Name = "_tsmTools";
        _tsmTools.Size = new Size(107, 45);
        _tsmTools.Text = "&Tools";
        // 
        // _tsmOptions
        // 
        _tsmOptions.DataBindings.Add(new Binding("Command", mainViewModelBindingSource, "ShowOptionsCommand", true));
        _tsmOptions.Name = "_tsmOptions";
        _tsmOptions.Size = new Size(282, 50);
        _tsmOptions.Text = "&Options...";
        // 
        // _tsmHelp
        // 
        _tsmHelp.DataBindings.Add(new Binding("Command", mainViewModelBindingSource, "TopLevelMenuCommandCommand", true));
        _tsmHelp.DropDownItems.AddRange(new ToolStripItem[] { _tsmInfo });
        _tsmHelp.Name = "_tsmHelp";
        _tsmHelp.Size = new Size(100, 45);
        _tsmHelp.Text = "&Help";
        // 
        // _tsmInfo
        // 
        _tsmInfo.Name = "_tsmInfo";
        _tsmInfo.Size = new Size(228, 50);
        _tsmInfo.Text = "&Info...";
        // 
        // _statusStrip
        // 
        _statusStrip.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        _statusStrip.ImageScalingSize = new Size(24, 24);
        _statusStrip.Items.AddRange(new ToolStripItem[] { _tslStatusInfo, toolStripStatusLabel2 });
        _statusStrip.Location = new Point(0, 461);
        _statusStrip.Name = "_statusStrip";
        _statusStrip.Padding = new Padding(1, 0, 17, 0);
        _statusStrip.Size = new Size(1089, 51);
        _statusStrip.TabIndex = 1;
        _statusStrip.Text = "statusStrip1";
        // 
        // toolStripStatusLabel1
        // 
        _tslStatusInfo.DataBindings.Add(new Binding("Text", mainViewModelBindingSource, "StatusInfo", true));
        _tslStatusInfo.Name = "toolStripStatusLabel1";
        _tslStatusInfo.Size = new Size(854, 41);
        _tslStatusInfo.Spring = true;
        _tslStatusInfo.Text = "#Info";
        _tslStatusInfo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // toolStripStatusLabel2
        // 
        toolStripStatusLabel2.DataBindings.Add(new Binding("Text", mainViewModelBindingSource, "DateAndTime", true, DataSourceUpdateMode.OnPropertyChanged));
        toolStripStatusLabel2.Name = "toolStripStatusLabel2";
        toolStripStatusLabel2.Size = new Size(217, 41);
        toolStripStatusLabel2.Text = "#DateAndTime";
        // 
        // MainView
        // 
        AutoScaleDimensions = new SizeF(16F, 40F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1089, 512);
        Controls.Add(_statusStrip);
        Controls.Add(_menuStrip);
        Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
        MainMenuStrip = _menuStrip;
        Margin = new Padding(4);
        Name = "MainView";
        Text = "Form1";
        _menuStrip.ResumeLayout(false);
        _menuStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)mainViewModelBindingSource).EndInit();
        _statusStrip.ResumeLayout(false);
        _statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip _menuStrip;
    private ToolStripMenuItem _tsmFile;
    private ToolStripMenuItem quitToolStripMenuItem;
    private ToolStripMenuItem _tsmTools;
    private ToolStripMenuItem _tsmOptions;
    private ToolStripMenuItem _tsmHelp;
    private ToolStripMenuItem _tsmInfo;
    private StatusStrip _statusStrip;
    private ToolStripStatusLabel _tslStatusInfo;
    private ToolStripStatusLabel toolStripStatusLabel2;
    private BindingSource mainViewModelBindingSource;
}
