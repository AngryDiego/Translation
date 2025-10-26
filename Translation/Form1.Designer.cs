namespace Translation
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
            panel1 = new Panel();
            txtInput = new TextBox();
            cmbFrom = new ComboBox();
            panel2 = new Panel();
            txtOutput = new TextBox();
            cmbTo = new ComboBox();
            btnTranslate = new Button();
            labelStatus = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(txtInput);
            panel1.Controls.Add(cmbFrom);
            panel1.Location = new Point(12, 82);
            panel1.Name = "panel1";
            panel1.Size = new Size(411, 328);
            panel1.TabIndex = 0;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(61, 92);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(280, 153);
            txtInput.TabIndex = 2;
            // 
            // cmbFrom
            // 
            cmbFrom.FormattingEnabled = true;
            cmbFrom.Location = new Point(70, 40);
            cmbFrom.Name = "cmbFrom";
            cmbFrom.Size = new Size(254, 28);
            cmbFrom.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(txtOutput);
            panel2.Controls.Add(cmbTo);
            panel2.Location = new Point(443, 82);
            panel2.Name = "panel2";
            panel2.Size = new Size(411, 328);
            panel2.TabIndex = 3;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(61, 92);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(280, 153);
            txtOutput.TabIndex = 2;
            // 
            // cmbTo
            // 
            cmbTo.FormattingEnabled = true;
            cmbTo.Location = new Point(70, 40);
            cmbTo.Name = "cmbTo";
            cmbTo.Size = new Size(254, 28);
            cmbTo.TabIndex = 1;
            // 
            // btnTranslate
            // 
            btnTranslate.Location = new Point(386, 47);
            btnTranslate.Name = "btnTranslate";
            btnTranslate.Size = new Size(94, 29);
            btnTranslate.TabIndex = 4;
            btnTranslate.Text = "Translate";
            btnTranslate.UseVisualStyleBackColor = true;
            btnTranslate.Click += btnTranslate_Click;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(527, 52);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(50, 20);
            labelStatus.TabIndex = 5;
            labelStatus.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(886, 450);
            Controls.Add(labelStatus);
            Controls.Add(btnTranslate);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private ComboBox cmbFrom;
        private TextBox txtInput;
        private Panel panel2;
        private TextBox txtOutput;
        private ComboBox cmbTo;
        private Button btnTranslate;
        private Label labelStatus;
    }
}
