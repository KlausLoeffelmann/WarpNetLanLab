namespace NetLanLab.App.Views
{
    partial class OptionsView
    {

        private readonly IServiceProvider _serviceProvider;

        private System.ComponentModel.IContainer components = null;

        object IServiceProvider.GetService(Type serviceType)
        {
            ArgumentNullException.ThrowIfNull(serviceType);

            return _serviceProvider.GetService(serviceType)
                ?? throw new InvalidOperationException(
                    $"Service of type '{serviceType.Name}' is not registered.");
        }

#pragma warning disable WFO3001
        /// <summary>
        ///  Defers service resolution until a Designer-created component requests it.
        /// </summary>
        private sealed class DeferredServiceProvider : IServiceProvider
        {
            private readonly Func<IServiceProvider> _serviceProviderFactory;

            public DeferredServiceProvider(IServiceProvider serviceProvider)
            {
                _serviceProviderFactory = () => serviceProvider;
            }

            public object GetService(Type serviceType)
            {
                return _serviceProviderFactory().GetService(serviceType)
                    ?? throw new InvalidOperationException(
                        $"Service of type '{serviceType.Name}' is not registered.");
            }
        }
#pragma warning restore WFO3001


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
            _tlpMain = new TableLayoutPanel();
            _btnOK = new Button();
            _btnCancel = new Button();
            _grpMainGroup = new GroupBox();
            _tlpOptions = new TableLayoutPanel();
            label2 = new Label();
            label1 = new Label();
            textBox1 = new TextBox();
            _btnFileSelector = new Button();
            numericUpDown1 = new NumericUpDown();
            checkBox1 = new CheckBox();
            label3 = new Label();
            comboBox1 = new ComboBox();
            _tlpMain.SuspendLayout();
            _grpMainGroup.SuspendLayout();
            _tlpOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // _tlpMain
            // 
            _tlpMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _tlpMain.ColumnCount = 2;
            _tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tlpMain.ColumnStyles.Add(new ColumnStyle());
            _tlpMain.Controls.Add(_btnOK, 1, 1);
            _tlpMain.Controls.Add(_btnCancel, 1, 2);
            _tlpMain.Controls.Add(_grpMainGroup, 0, 0);
            _tlpMain.Location = new Point(13, 13);
            _tlpMain.Margin = new Padding(4);
            _tlpMain.Name = "_tlpMain";
            _tlpMain.RowCount = 3;
            _tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            _tlpMain.RowStyles.Add(new RowStyle());
            _tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _tlpMain.Size = new Size(751, 267);
            _tlpMain.TabIndex = 0;
            // 
            // _btnOK
            // 
            _btnOK.Location = new Point(587, 24);
            _btnOK.Margin = new Padding(4);
            _btnOK.Name = "_btnOK";
            _btnOK.Size = new Size(160, 50);
            _btnOK.TabIndex = 0;
            _btnOK.Text = "OK";
            _btnOK.UseVisualStyleBackColor = true;
            // 
            // _btnCancel
            // 
            _btnCancel.Location = new Point(587, 82);
            _btnCancel.Margin = new Padding(4);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new Size(160, 50);
            _btnCancel.TabIndex = 1;
            _btnCancel.Text = "Cancel";
            _btnCancel.UseVisualStyleBackColor = true;
            // 
            // _grpMainGroup
            // 
            _grpMainGroup.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _grpMainGroup.Controls.Add(_tlpOptions);
            _grpMainGroup.Location = new Point(4, 4);
            _grpMainGroup.Margin = new Padding(4);
            _grpMainGroup.Name = "_grpMainGroup";
            _grpMainGroup.Padding = new Padding(4);
            _tlpMain.SetRowSpan(_grpMainGroup, 3);
            _grpMainGroup.Size = new Size(575, 259);
            _grpMainGroup.TabIndex = 2;
            _grpMainGroup.TabStop = false;
            _grpMainGroup.Text = "Options";
            // 
            // _tlpOptions
            // 
            _tlpOptions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _tlpOptions.ColumnCount = 3;
            _tlpOptions.ColumnStyles.Add(new ColumnStyle());
            _tlpOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _tlpOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48F));
            _tlpOptions.Controls.Add(label2, 0, 1);
            _tlpOptions.Controls.Add(label1, 0, 0);
            _tlpOptions.Controls.Add(textBox1, 1, 0);
            _tlpOptions.Controls.Add(_btnFileSelector, 2, 0);
            _tlpOptions.Controls.Add(numericUpDown1, 1, 1);
            _tlpOptions.Controls.Add(checkBox1, 1, 2);
            _tlpOptions.Controls.Add(label3, 0, 3);
            _tlpOptions.Controls.Add(comboBox1, 1, 3);
            _tlpOptions.Location = new Point(7, 34);
            _tlpOptions.Name = "_tlpOptions";
            _tlpOptions.RowCount = 5;
            _tlpOptions.RowStyles.Add(new RowStyle());
            _tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            _tlpOptions.RowStyles.Add(new RowStyle());
            _tlpOptions.RowStyles.Add(new RowStyle());
            _tlpOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 239F));
            _tlpOptions.Size = new Size(550, 218);
            _tlpOptions.TabIndex = 0;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(3, 51);
            label2.Name = "label2";
            label2.Size = new Size(192, 23);
            label2.TabIndex = 3;
            label2.Text = "Numeric option:";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(3, 7);
            label1.Name = "label1";
            label1.Size = new Size(192, 23);
            label1.TabIndex = 0;
            label1.Text = "File path option:";
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Location = new Point(201, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(298, 30);
            textBox1.TabIndex = 1;
            // 
            // _btnFileSelector
            // 
            _btnFileSelector.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _btnFileSelector.Location = new Point(505, 3);
            _btnFileSelector.Name = "_btnFileSelector";
            _btnFileSelector.Size = new Size(42, 32);
            _btnFileSelector.TabIndex = 2;
            _btnFileSelector.Text = "...";
            _btnFileSelector.UseVisualStyleBackColor = true;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numericUpDown1.BorderStyle = BorderStyle.FixedSingle;
            _tlpOptions.SetColumnSpan(numericUpDown1, 2);
            numericUpDown1.Location = new Point(201, 48);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(346, 30);
            numericUpDown1.TabIndex = 4;
            // 
            // checkBox1
            // 
            checkBox1.Anchor = AnchorStyles.Left;
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(201, 91);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(169, 27);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "Check box Option";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(3, 126);
            label3.Name = "label3";
            label3.Size = new Size(192, 23);
            label3.TabIndex = 7;
            label3.Text = "Multiple choice options:";
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(201, 124);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(298, 31);
            comboBox1.TabIndex = 6;
            // 
            // OptionsView
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 303);
            Controls.Add(_tlpMain);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MinimumSize = new Size(800, 350);
            Name = "OptionsView";
            Text = "Options";
            _tlpMain.ResumeLayout(false);
            _grpMainGroup.ResumeLayout(false);
            _tlpOptions.ResumeLayout(false);
            _tlpOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel _tlpMain;
        private Button _btnOK;
        private Button _btnCancel;
        private GroupBox _grpMainGroup;
        private TableLayoutPanel _tlpOptions;
        private Label label1;
        private TextBox textBox1;
        private Button _btnFileSelector;
        private Label label2;
        private NumericUpDown numericUpDown1;
        private CheckBox checkBox1;
        private ComboBox comboBox1;
        private Label label3;
    }
}
