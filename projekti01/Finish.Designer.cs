namespace projekti01
{
    partial class Finish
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Finish));
            btnRetry = new Button();
            SuspendLayout();
            // 
            // btnRetry
            // 
            btnRetry.BackColor = Color.Transparent;
            btnRetry.BackgroundImage = (Image)resources.GetObject("btnRetry.BackgroundImage");
            btnRetry.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRetry.ForeColor = Color.Chocolate;
            btnRetry.Location = new Point(178, 486);
            btnRetry.Name = "btnRetry";
            btnRetry.Size = new Size(313, 70);
            btnRetry.TabIndex = 0;
            btnRetry.Text = "RETRY";
            btnRetry.UseVisualStyleBackColor = false;
            btnRetry.Click += btnRetry_Click;
            // 
            // Finish
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(661, 568);
            Controls.Add(btnRetry);
            Name = "Finish";
            Text = "Finish";
            ResumeLayout(false);
        }

        #endregion

        private Button btnRetry;
    }
}