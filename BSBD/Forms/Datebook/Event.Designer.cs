namespace BSBD.Forms.Datebook
{
    partial class Event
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
            dataGridView_Events = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView_Events).BeginInit();
            SuspendLayout();
            // 
            // dataGridView_Events
            // 
            dataGridView_Events.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_Events.Location = new Point(12, 85);
            dataGridView_Events.Name = "dataGridView_Events";
            dataGridView_Events.RowHeadersWidth = 51;
            dataGridView_Events.Size = new Size(776, 353);
            dataGridView_Events.TabIndex = 0;
            // 
            // Event
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView_Events);
            Name = "Event";
            Text = "Event";
            ((System.ComponentModel.ISupportInitialize)dataGridView_Events).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView_Events;
    }
}