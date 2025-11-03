namespace Windows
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
            servicesCheckedListBox1 = new CheckedListBox();
            oneDriveCheckBox = new CheckBox();
            ApplyButton = new Button();
            ExplorerSearchCheckBox = new CheckBox();
            SuspendLayout();
            // 
            // servicesCheckedListBox1
            // 
            servicesCheckedListBox1.FormattingEnabled = true;
            servicesCheckedListBox1.Items.AddRange(new object[] { "telemetry", "updates", "smthelse" });
            servicesCheckedListBox1.Location = new Point(2, 296);
            servicesCheckedListBox1.Name = "servicesCheckedListBox1";
            servicesCheckedListBox1.Size = new Size(152, 130);
            servicesCheckedListBox1.TabIndex = 0;
            // 
            // oneDriveCheckBox
            // 
            oneDriveCheckBox.AutoSize = true;
            oneDriveCheckBox.Location = new Point(160, 296);
            oneDriveCheckBox.Name = "oneDriveCheckBox";
            oneDriveCheckBox.Size = new Size(115, 19);
            oneDriveCheckBox.TabIndex = 1;
            oneDriveCheckBox.Text = "disable OneDrive";
            oneDriveCheckBox.UseVisualStyleBackColor = true;
            // 
            // ApplyButton
            // 
            ApplyButton.Location = new Point(703, 406);
            ApplyButton.Name = "ApplyButton";
            ApplyButton.Size = new Size(75, 23);
            ApplyButton.TabIndex = 2;
            ApplyButton.Text = "Apply";
            ApplyButton.UseVisualStyleBackColor = true;
            ApplyButton.Click += ApplyButton_click;
            // 
            // ExplorerSearchCheckBox
            // 
            ExplorerSearchCheckBox.AutoSize = true;
            ExplorerSearchCheckBox.Location = new Point(160, 321);
            ExplorerSearchCheckBox.Name = "ExplorerSearchCheckBox";
            ExplorerSearchCheckBox.Size = new Size(187, 19);
            ExplorerSearchCheckBox.TabIndex = 3;
            ExplorerSearchCheckBox.Text = "Disable Web Search in Explorer";
            ExplorerSearchCheckBox.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(790, 438);
            Controls.Add(ExplorerSearchCheckBox);
            Controls.Add(ApplyButton);
            Controls.Add(oneDriveCheckBox);
            Controls.Add(servicesCheckedListBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckedListBox servicesCheckedListBox1;
        private CheckBox oneDriveCheckBox;
        private Button ApplyButton;
        private CheckBox ExplorerSearchCheckBox;
    }
}
