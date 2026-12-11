
namespace Postavljanje_n_dama_na_tabli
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pbxSlikaTable = new System.Windows.Forms.PictureBox();
            this.btnGenerisi = new System.Windows.Forms.Button();
            this.nudN = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.hsbTable = new System.Windows.Forms.HScrollBar();
            this.lblBrojTable = new System.Windows.Forms.Label();
            this.btnSacuvaj = new System.Windows.Forms.Button();
            this.sfd = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pbxSlikaTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudN)).BeginInit();
            this.SuspendLayout();
            // 
            // pbxSlikaTable
            // 
            this.pbxSlikaTable.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pbxSlikaTable.BackColor = System.Drawing.Color.White;
            this.pbxSlikaTable.BackgroundImage = global::Postavljanje_n_dama_na_tabli.Properties.Resources.Belo;
            this.pbxSlikaTable.Location = new System.Drawing.Point(12, 41);
            this.pbxSlikaTable.Name = "pbxSlikaTable";
            this.pbxSlikaTable.Size = new System.Drawing.Size(580, 580);
            this.pbxSlikaTable.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbxSlikaTable.TabIndex = 0;
            this.pbxSlikaTable.TabStop = false;
            // 
            // btnGenerisi
            // 
            this.btnGenerisi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnGenerisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerisi.Location = new System.Drawing.Point(622, 98);
            this.btnGenerisi.Name = "btnGenerisi";
            this.btnGenerisi.Size = new System.Drawing.Size(137, 32);
            this.btnGenerisi.TabIndex = 1;
            this.btnGenerisi.Text = "Generiši";
            this.btnGenerisi.UseVisualStyleBackColor = true;
            this.btnGenerisi.Click += new System.EventHandler(this.btnGenerisi_Click);
            // 
            // nudN
            // 
            this.nudN.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.nudN.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudN.Location = new System.Drawing.Point(707, 39);
            this.nudN.Maximum = new decimal(new int[] {
            14,
            0,
            0,
            0});
            this.nudN.Minimum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.nudN.Name = "nudN";
            this.nudN.Size = new System.Drawing.Size(52, 26);
            this.nudN.TabIndex = 3;
            this.nudN.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(618, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Unesite N:";
            // 
            // hsbTable
            // 
            this.hsbTable.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.hsbTable.Enabled = false;
            this.hsbTable.LargeChange = 1;
            this.hsbTable.Location = new System.Drawing.Point(12, 624);
            this.hsbTable.Maximum = 0;
            this.hsbTable.Name = "hsbTable";
            this.hsbTable.Size = new System.Drawing.Size(580, 19);
            this.hsbTable.TabIndex = 6;
            this.hsbTable.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hsbTable_Scroll);
            // 
            // lblBrojTable
            // 
            this.lblBrojTable.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.lblBrojTable.Font = new System.Drawing.Font("Modern No. 20", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrojTable.Location = new System.Drawing.Point(12, 7);
            this.lblBrojTable.Name = "lblBrojTable";
            this.lblBrojTable.Size = new System.Drawing.Size(580, 31);
            this.lblBrojTable.TabIndex = 7;
            this.lblBrojTable.Text = "0";
            this.lblBrojTable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBrojTable.Visible = false;
            // 
            // btnSacuvaj
            // 
            this.btnSacuvaj.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSacuvaj.Enabled = false;
            this.btnSacuvaj.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSacuvaj.Location = new System.Drawing.Point(622, 136);
            this.btnSacuvaj.Name = "btnSacuvaj";
            this.btnSacuvaj.Size = new System.Drawing.Size(137, 49);
            this.btnSacuvaj.TabIndex = 8;
            this.btnSacuvaj.Text = "Sačuvaj kao sliku";
            this.btnSacuvaj.UseVisualStyleBackColor = true;
            this.btnSacuvaj.Click += new System.EventHandler(this.btnSacuvaj_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(804, 673);
            this.Controls.Add(this.btnSacuvaj);
            this.Controls.Add(this.lblBrojTable);
            this.Controls.Add(this.hsbTable);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudN);
            this.Controls.Add(this.btnGenerisi);
            this.Controls.Add(this.pbxSlikaTable);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(360, 260);
            this.Name = "Form1";
            this.Text = "Rasporedjivanje n dama na tabli";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbxSlikaTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudN)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbxSlikaTable;
        private System.Windows.Forms.Button btnGenerisi;
        private System.Windows.Forms.NumericUpDown nudN;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.HScrollBar hsbTable;
        private System.Windows.Forms.Label lblBrojTable;
        private System.Windows.Forms.Button btnSacuvaj;
        private System.Windows.Forms.SaveFileDialog sfd;
    }
}

