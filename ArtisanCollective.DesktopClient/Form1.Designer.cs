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
            SuspendLayout();
            // 
            // getAllOrdersbutton
            // 
            getAllOrdersbutton.Location = new Point(27, 404);
            getAllOrdersbutton.Name = "getAllOrdersbutton";
            getAllOrdersbutton.Size = new Size(145, 34);
            getAllOrdersbutton.TabIndex = 1;
            getAllOrdersbutton.Text = "Hent alle ordre";
            getAllOrdersbutton.UseVisualStyleBackColor = true;
            getAllOrdersbutton.Click += getAllOrdersbutton_Click;
            // 
            // getAllOrdersListBox
            // 
            getAllOrdersListBox.FormattingEnabled = true;
            getAllOrdersListBox.Location = new Point(27, 22);
            getAllOrdersListBox.Name = "getAllOrdersListBox";
            getAllOrdersListBox.Size = new Size(387, 354);
            getAllOrdersListBox.TabIndex = 2;
            // 
            // processLabel
            // 
            processLabel.AutoSize = true;
            processLabel.Location = new Point(192, 408);
            processLabel.Name = "processLabel";
            processLabel.Size = new Size(116, 25);
            processLabel.TabIndex = 3;
            processLabel.Text = "Proces status";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(processLabel);
            Controls.Add(getAllOrdersListBox);
            Controls.Add(getAllOrdersbutton);
            Name = "Form1";
            Text = "Amin - Order";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button getAllOrdersbutton;
        private ListBox getAllOrdersListBox;
        private Label processLabel;
    }
}
