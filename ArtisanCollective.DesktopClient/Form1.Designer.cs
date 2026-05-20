namespace ArtisanCollective.DesktopClient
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
            getAllOrdersbutton = new Button();
            getAllOrdersListBox = new ListBox();
            processLabel = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // getAllOrdersbutton
            // 
            getAllOrdersbutton.Location = new Point(33, 517);
            getAllOrdersbutton.Name = "getAllOrdersbutton";
            getAllOrdersbutton.Size = new Size(175, 41);
            getAllOrdersbutton.TabIndex = 1;
            getAllOrdersbutton.Text = "Hent alle ordre";
            getAllOrdersbutton.UseVisualStyleBackColor = true;
            getAllOrdersbutton.Click += getAllOrdersbutton_Click;
            // 
            // getAllOrdersListBox
            // 
            getAllOrdersListBox.FormattingEnabled = true;
            getAllOrdersListBox.Location = new Point(33, 87);
            getAllOrdersListBox.Name = "getAllOrdersListBox";
            getAllOrdersListBox.Size = new Size(864, 424);
            getAllOrdersListBox.TabIndex = 2;
            // 
            // processLabel
            // 
            processLabel.AutoSize = true;
            processLabel.Location = new Point(230, 522);
            processLabel.Name = "processLabel";
            processLabel.Size = new Size(138, 30);
            processLabel.TabIndex = 3;
            processLabel.Text = "Proces status";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 42);
            label1.Name = "label1";
            label1.Size = new Size(155, 30);
            label1.TabIndex = 4;
            label1.Text = "Ordre oversigt";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1054, 652);
            Controls.Add(label1);
            Controls.Add(processLabel);
            Controls.Add(getAllOrdersListBox);
            Controls.Add(getAllOrdersbutton);
            Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Amin - Order";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button getAllOrdersbutton;
        private ListBox getAllOrdersListBox;
        private Label processLabel;
        private Label label1;
    }
}
