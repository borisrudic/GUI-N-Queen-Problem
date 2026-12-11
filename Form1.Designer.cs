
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
            this.pbxSlikaTable = new System.Windows.Forms.PictureBox();
            this.btnGenerisi = new System.Windows.Forms.Button();
            this.lblTrenutna = new System.Windows.Forms.Label();
            this.nudN = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbxSlikaTable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudN)).BeginInit();
            this.SuspendLayout();
            // 
            // pbxSlikaTable
            // 
            this.pbxSlikaTable.BackColor = System.Drawing.Color.White;
            this.pbxSlikaTable.Location = new System.Drawing.Point(12, 39);
            this.pbxSlikaTable.Name = "pbxSlikaTable";
            this.pbxSlikaTable.Size = new System.Drawing.Size(600, 600);
            this.pbxSlikaTable.TabIndex = 0;
            this.pbxSlikaTable.TabStop = false;
            // 
            // btnGenerisi
            // 
            this.btnGenerisi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerisi.Location = new System.Drawing.Point(640, 98);
            this.btnGenerisi.Name = "btnGenerisi";
            this.btnGenerisi.Size = new System.Drawing.Size(137, 32);
            this.btnGenerisi.TabIndex = 1;
            this.btnGenerisi.Text = "Generiši";
            this.btnGenerisi.UseVisualStyleBackColor = true;
            this.btnGenerisi.Click += new System.EventHandler(this.btnGenerisi_Click);
            // 
            // lblTrenutna
            // 
            this.lblTrenutna.AutoSize = true;
            this.lblTrenutna.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrenutna.Location = new System.Drawing.Point(8, 9);
            this.lblTrenutna.Name = "lblTrenutna";
            this.lblTrenutna.Size = new System.Drawing.Size(148, 20);
            this.lblTrenutna.TabIndex = 2;
            this.lblTrenutna.Text = "Broj trenutne table: ";
            // 
            // nudN
            // 
            this.nudN.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudN.Location = new System.Drawing.Point(725, 39);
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
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(636, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Unesite N:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nudN);
            this.Controls.Add(this.lblTrenutna);
            this.Controls.Add(this.btnGenerisi);
            this.Controls.Add(this.pbxSlikaTable);
            this.Name = "Form1";
            this.Text = "Rasporedjivanje n dama na tabli";
            ((System.ComponentModel.ISupportInitialize)(this.pbxSlikaTable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudN)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbxSlikaTable;
        private System.Windows.Forms.Button btnGenerisi;
        private System.Windows.Forms.Label lblTrenutna;
        private System.Windows.Forms.NumericUpDown nudN;
        private System.Windows.Forms.Label label1;
    }
}

