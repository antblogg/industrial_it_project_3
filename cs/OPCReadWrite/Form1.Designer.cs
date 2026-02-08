namespace OPCReadWrite
{
    partial class Form1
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
            buttonWrite = new Button();
            buttonSetServer = new Button();
            buttonRestoreDefaults = new Button();
            textBoxServerID = new TextBox();
            textBoxNodeID = new TextBox();
            textBoxWriteValue = new TextBox();
            infoBoxServerID = new TextBox();
            infoBoxNodeID = new TextBox();
            infoBoxNewValue = new TextBox();
            infoBoxStoredValue = new TextBox();
            textBoxReadValue = new TextBox();
            infoBoxTitle = new TextBox();
            infoBoxClientConnected = new TextBox();
            colorDialog1 = new ColorDialog();
            colorBoxConnected = new TextBox();
            SuspendLayout();
            // 
            // buttonWrite
            // 
            buttonWrite.Location = new Point(312, 128);
            buttonWrite.Name = "buttonWrite";
            buttonWrite.Size = new Size(108, 23);
            buttonWrite.TabIndex = 0;
            buttonWrite.Text = "Write value";
            buttonWrite.UseVisualStyleBackColor = true;
            buttonWrite.Click += buttonWrite_Click;
            // 
            // buttonSetServer
            // 
            buttonSetServer.Location = new Point(312, 73);
            buttonSetServer.Name = "buttonSetServer";
            buttonSetServer.Size = new Size(108, 23);
            buttonSetServer.TabIndex = 1;
            buttonSetServer.Text = "Set server";
            buttonSetServer.UseVisualStyleBackColor = true;
            buttonSetServer.Click += buttonSetServer_Click;
            // 
            // buttonRestoreDefaults
            // 
            buttonRestoreDefaults.Location = new Point(312, 102);
            buttonRestoreDefaults.Name = "buttonRestoreDefaults";
            buttonRestoreDefaults.Size = new Size(108, 23);
            buttonRestoreDefaults.TabIndex = 3;
            buttonRestoreDefaults.Text = "Restore defaults";
            buttonRestoreDefaults.UseVisualStyleBackColor = true;
            buttonRestoreDefaults.Click += buttonRestoreDefaults_Click;
            // 
            // textBoxServerID
            // 
            textBoxServerID.Location = new Point(88, 44);
            textBoxServerID.Name = "textBoxServerID";
            textBoxServerID.Size = new Size(218, 23);
            textBoxServerID.TabIndex = 4;
            // 
            // textBoxNodeID
            // 
            textBoxNodeID.Location = new Point(88, 74);
            textBoxNodeID.Name = "textBoxNodeID";
            textBoxNodeID.Size = new Size(218, 23);
            textBoxNodeID.TabIndex = 5;
            // 
            // textBoxWriteValue
            // 
            textBoxWriteValue.Location = new Point(88, 131);
            textBoxWriteValue.Name = "textBoxWriteValue";
            textBoxWriteValue.Size = new Size(218, 23);
            textBoxWriteValue.TabIndex = 6;
            // 
            // infoBoxServerID
            // 
            infoBoxServerID.BackColor = SystemColors.Control;
            infoBoxServerID.BorderStyle = BorderStyle.None;
            infoBoxServerID.HideSelection = false;
            infoBoxServerID.Location = new Point(27, 48);
            infoBoxServerID.Name = "infoBoxServerID";
            infoBoxServerID.ReadOnly = true;
            infoBoxServerID.Size = new Size(55, 16);
            infoBoxServerID.TabIndex = 7;
            infoBoxServerID.Text = "Server ID:";
            infoBoxServerID.TextAlign = HorizontalAlignment.Right;
            // 
            // infoBoxNodeID
            // 
            infoBoxNodeID.BackColor = SystemColors.Control;
            infoBoxNodeID.BorderStyle = BorderStyle.None;
            infoBoxNodeID.HideSelection = false;
            infoBoxNodeID.Location = new Point(15, 77);
            infoBoxNodeID.Name = "infoBoxNodeID";
            infoBoxNodeID.ReadOnly = true;
            infoBoxNodeID.Size = new Size(67, 16);
            infoBoxNodeID.TabIndex = 8;
            infoBoxNodeID.Text = "Node ID:";
            infoBoxNodeID.TextAlign = HorizontalAlignment.Right;
            // 
            // infoBoxNewValue
            // 
            infoBoxNewValue.BackColor = SystemColors.Control;
            infoBoxNewValue.BorderStyle = BorderStyle.None;
            infoBoxNewValue.HideSelection = false;
            infoBoxNewValue.Location = new Point(15, 134);
            infoBoxNewValue.Name = "infoBoxNewValue";
            infoBoxNewValue.ReadOnly = true;
            infoBoxNewValue.Size = new Size(67, 16);
            infoBoxNewValue.TabIndex = 9;
            infoBoxNewValue.Text = "New value:";
            infoBoxNewValue.TextAlign = HorizontalAlignment.Right;
            // 
            // infoBoxStoredValue
            // 
            infoBoxStoredValue.BackColor = SystemColors.Control;
            infoBoxStoredValue.BorderStyle = BorderStyle.None;
            infoBoxStoredValue.HideSelection = false;
            infoBoxStoredValue.Location = new Point(4, 102);
            infoBoxStoredValue.Name = "infoBoxStoredValue";
            infoBoxStoredValue.ReadOnly = true;
            infoBoxStoredValue.Size = new Size(78, 16);
            infoBoxStoredValue.TabIndex = 10;
            infoBoxStoredValue.Text = "Stored Value:";
            infoBoxStoredValue.TextAlign = HorizontalAlignment.Right;
            // 
            // textBoxReadValue
            // 
            textBoxReadValue.Location = new Point(88, 102);
            textBoxReadValue.Name = "textBoxReadValue";
            textBoxReadValue.Size = new Size(218, 23);
            textBoxReadValue.TabIndex = 11;
            // 
            // infoBoxTitle
            // 
            infoBoxTitle.BackColor = SystemColors.Control;
            infoBoxTitle.BorderStyle = BorderStyle.None;
            infoBoxTitle.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            infoBoxTitle.HideSelection = false;
            infoBoxTitle.Location = new Point(4, 12);
            infoBoxTitle.Name = "infoBoxTitle";
            infoBoxTitle.ReadOnly = true;
            infoBoxTitle.Size = new Size(207, 26);
            infoBoxTitle.TabIndex = 12;
            infoBoxTitle.Text = "Simple OPC UA client";
            infoBoxTitle.TextAlign = HorizontalAlignment.Right;
            // 
            // infoBoxClientConnected
            // 
            infoBoxClientConnected.BackColor = SystemColors.Control;
            infoBoxClientConnected.BorderStyle = BorderStyle.None;
            infoBoxClientConnected.HideSelection = false;
            infoBoxClientConnected.Location = new Point(340, 47);
            infoBoxClientConnected.Name = "infoBoxClientConnected";
            infoBoxClientConnected.ReadOnly = true;
            infoBoxClientConnected.Size = new Size(62, 16);
            infoBoxClientConnected.TabIndex = 13;
            infoBoxClientConnected.Text = "Connected?";
            infoBoxClientConnected.TextAlign = HorizontalAlignment.Right;
            // 
            // colorBoxConnected
            // 
            colorBoxConnected.BackColor = Color.IndianRed;
            colorBoxConnected.BorderStyle = BorderStyle.FixedSingle;
            colorBoxConnected.Location = new Point(312, 44);
            colorBoxConnected.MaximumSize = new Size(30, 35);
            colorBoxConnected.MinimumSize = new Size(10, 22);
            colorBoxConnected.Name = "colorBoxConnected";
            colorBoxConnected.ReadOnly = true;
            colorBoxConnected.Size = new Size(22, 23);
            colorBoxConnected.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(456, 179);
            Controls.Add(colorBoxConnected);
            Controls.Add(infoBoxClientConnected);
            Controls.Add(infoBoxTitle);
            Controls.Add(textBoxReadValue);
            Controls.Add(infoBoxStoredValue);
            Controls.Add(infoBoxNewValue);
            Controls.Add(infoBoxNodeID);
            Controls.Add(infoBoxServerID);
            Controls.Add(textBoxWriteValue);
            Controls.Add(textBoxNodeID);
            Controls.Add(textBoxServerID);
            Controls.Add(buttonRestoreDefaults);
            Controls.Add(buttonSetServer);
            Controls.Add(buttonWrite);
            Name = "Form1";
            Text = "Simple OPC UA client";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonWrite;
        private Button buttonSetServer;
        private Button buttonRestoreDefaults;
        private TextBox textBoxServerID;
        private TextBox textBoxNodeID;
        private TextBox textBoxWriteValue;
        protected TextBox infoBoxServerID;
        protected TextBox infoBoxNodeID;
        protected TextBox infoBoxNewValue;
        protected TextBox infoBoxStoredValue;
        private TextBox textBoxReadValue;
        protected TextBox infoBoxTitle;
        protected TextBox infoBoxClientConnected;
        private ColorDialog colorDialog1;
        private TextBox colorBoxConnected;
    }
}
