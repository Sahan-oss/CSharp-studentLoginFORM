namespace WindowsFormsApplication1
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblStdID = new System.Windows.Forms.Label();
            this.lblStdName = new System.Windows.Forms.Label();
            this.StdAge = new System.Windows.Forms.Label();
            this.btnAddDB = new System.Windows.Forms.Button();
            this.txtStdID = new System.Windows.Forms.TextBox();
            this.txtStdName = new System.Windows.Forms.TextBox();
            this.txtStdAge = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(233, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Add Student";
            // 
            // lblStdID
            // 
            this.lblStdID.AutoSize = true;
            this.lblStdID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStdID.Location = new System.Drawing.Point(120, 105);
            this.lblStdID.Name = "lblStdID";
            this.lblStdID.Size = new System.Drawing.Size(106, 24);
            this.lblStdID.TabIndex = 1;
            this.lblStdID.Text = "Student ID :";
            // 
            // lblStdName
            // 
            this.lblStdName.AutoSize = true;
            this.lblStdName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStdName.Location = new System.Drawing.Point(120, 153);
            this.lblStdName.Name = "lblStdName";
            this.lblStdName.Size = new System.Drawing.Size(140, 24);
            this.lblStdName.TabIndex = 2;
            this.lblStdName.Text = "Student Name :";
            // 
            // StdAge
            // 
            this.StdAge.AutoSize = true;
            this.StdAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StdAge.Location = new System.Drawing.Point(120, 210);
            this.StdAge.Name = "StdAge";
            this.StdAge.Size = new System.Drawing.Size(124, 24);
            this.StdAge.TabIndex = 3;
            this.StdAge.Text = "Student Age :";
            // 
            // btnAddDB
            // 
            this.btnAddDB.BackColor = System.Drawing.Color.Cyan;
            this.btnAddDB.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddDB.Location = new System.Drawing.Point(115, 290);
            this.btnAddDB.Name = "btnAddDB";
            this.btnAddDB.Size = new System.Drawing.Size(371, 54);
            this.btnAddDB.TabIndex = 4;
            this.btnAddDB.Text = "Add Student to Database";
            this.btnAddDB.UseVisualStyleBackColor = false;
            this.btnAddDB.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtStdID
            // 
            this.txtStdID.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStdID.Location = new System.Drawing.Point(316, 98);
            this.txtStdID.Name = "txtStdID";
            this.txtStdID.Size = new System.Drawing.Size(181, 29);
            this.txtStdID.TabIndex = 5;
            // 
            // txtStdName
            // 
            this.txtStdName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStdName.Location = new System.Drawing.Point(316, 146);
            this.txtStdName.Name = "txtStdName";
            this.txtStdName.Size = new System.Drawing.Size(181, 29);
            this.txtStdName.TabIndex = 6;
            // 
            // txtStdAge
            // 
            this.txtStdAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStdAge.Location = new System.Drawing.Point(316, 203);
            this.txtStdAge.Name = "txtStdAge";
            this.txtStdAge.Size = new System.Drawing.Size(181, 29);
            this.txtStdAge.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 463);
            this.Controls.Add(this.txtStdAge);
            this.Controls.Add(this.txtStdName);
            this.Controls.Add(this.txtStdID);
            this.Controls.Add(this.btnAddDB);
            this.Controls.Add(this.StdAge);
            this.Controls.Add(this.lblStdName);
            this.Controls.Add(this.lblStdID);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblStdID;
        private System.Windows.Forms.Label lblStdName;
        private System.Windows.Forms.Label StdAge;
        private System.Windows.Forms.Button btnAddDB;
        private System.Windows.Forms.TextBox txtStdID;
        private System.Windows.Forms.TextBox txtStdName;
        private System.Windows.Forms.TextBox txtStdAge;
    }
}

