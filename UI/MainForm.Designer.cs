namespace DigitalScale
{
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
            groupBoxInput = new GroupBox();
            textBoxPort = new TextBox();
            labelDevice = new Label();
            labelPort = new Label();
            comboBoxDevice = new ComboBox();
            labelCom = new Label();
            comboBoxCom = new ComboBox();
            btnStart = new Button();
            groupBoxInput.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(textBoxPort);
            groupBoxInput.Controls.Add(labelDevice);
            groupBoxInput.Controls.Add(labelPort);
            groupBoxInput.Controls.Add(comboBoxDevice);
            groupBoxInput.Controls.Add(labelCom);
            groupBoxInput.Controls.Add(comboBoxCom);
            groupBoxInput.Location = new Point(12, 12);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(496, 182);
            groupBoxInput.TabIndex = 0;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Input";
            // 
            // textBoxPort
            // 
            textBoxPort.Location = new Point(164, 125);
            textBoxPort.Name = "textBoxPort";
            textBoxPort.Size = new Size(292, 31);
            textBoxPort.TabIndex = 7;
            // 
            // labelDevice
            // 
            labelDevice.AutoSize = true;
            labelDevice.Location = new Point(15, 77);
            labelDevice.Name = "labelDevice";
            labelDevice.Size = new Size(68, 25);
            labelDevice.TabIndex = 5;
            labelDevice.Text = "Device:";
            // 
            // labelPort
            // 
            labelPort.AutoSize = true;
            labelPort.Location = new Point(15, 128);
            labelPort.Name = "labelPort";
            labelPort.Size = new Size(48, 25);
            labelPort.TabIndex = 6;
            labelPort.Text = "Port:";
            // 
            // comboBoxDevice
            // 
            comboBoxDevice.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDevice.FormattingEnabled = true;
            comboBoxDevice.Location = new Point(164, 74);
            comboBoxDevice.Name = "comboBoxDevice";
            comboBoxDevice.Size = new Size(292, 33);
            comboBoxDevice.TabIndex = 2;
            // 
            // labelCom
            // 
            labelCom.AutoSize = true;
            labelCom.Location = new Point(15, 33);
            labelCom.Name = "labelCom";
            labelCom.Size = new Size(57, 25);
            labelCom.TabIndex = 1;
            labelCom.Text = "COM:";
            // 
            // comboBoxCom
            // 
            comboBoxCom.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCom.FormattingEnabled = true;
            comboBoxCom.Location = new Point(164, 30);
            comboBoxCom.Name = "comboBoxCom";
            comboBoxCom.Size = new Size(292, 33);
            comboBoxCom.TabIndex = 0;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(396, 210);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 34);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 256);
            Controls.Add(btnStart);
            Controls.Add(groupBoxInput);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            Text = "Digital Scale";
            Load += MainForm_Load;
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxInput;
        private Button btnStart;
        private ComboBox comboBoxCom;
        private ComboBox comboBoxDevice;
        private Label labelCom;
        private Label labelDevice;
        private TextBox textBoxPort;
        private Label labelPort;
    }
}
