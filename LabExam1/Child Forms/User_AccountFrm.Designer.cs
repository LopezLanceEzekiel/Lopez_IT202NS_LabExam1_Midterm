namespace LabExam1.Child_Forms
{
    partial class User_AccountFrm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            textBox16 = new TextBox();
            label16 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBox16
            // 
            textBox16.Location = new Point(52, 173);
            textBox16.Name = "textBox16";
            textBox16.Size = new Size(132, 23);
            textBox16.TabIndex = 66;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(8, 176);
            label16.Name = "label16";
            label16.Size = new Size(42, 15);
            label16.TabIndex = 65;
            label16.Text = "Name:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(172, 155);
            pictureBox1.TabIndex = 67;
            pictureBox1.TabStop = false;
            // 
            // User_AccountFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(194, 204);
            Controls.Add(pictureBox1);
            Controls.Add(textBox16);
            Controls.Add(label16);
            Name = "User_AccountFrm";
            Text = "User_AccountFrm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox16;
        private Label label16;
        private PictureBox pictureBox1;
    }
}