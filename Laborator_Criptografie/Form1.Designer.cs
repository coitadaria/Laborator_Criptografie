namespace Laborator_Criptografie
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
            this.lblInputFile = new System.Windows.Forms.Label();
            this.lblOutputFile = new System.Windows.Forms.Label();
            this.lblAlgorithm = new System.Windows.Forms.Label();
            this.lblKey = new System.Windows.Forms.Label();
            this.lblIV = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.lblPadding = new System.Windows.Forms.Label();
            this.txtInputFile = new System.Windows.Forms.TextBox();
            this.txtOutputFile = new System.Windows.Forms.TextBox();
            this.txtKey = new System.Windows.Forms.TextBox();
            this.txtIV = new System.Windows.Forms.TextBox();
            this.btnBrowseInput = new System.Windows.Forms.Button();
            this.btnBrowseOutput = new System.Windows.Forms.Button();
            this.bntEncrypt = new System.Windows.Forms.Button();
            this.bntDecrypt = new System.Windows.Forms.Button();
            this.cmbAlgorithm = new System.Windows.Forms.ComboBox();
            this.cmbMode = new System.Windows.Forms.ComboBox();
            this.cmbPadding = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // lblInputFile
            // 
            this.lblInputFile.AutoSize = true;
            this.lblInputFile.Location = new System.Drawing.Point(20, 30);
            this.lblInputFile.Name = "lblInputFile";
            this.lblInputFile.Size = new System.Drawing.Size(83, 20);
            this.lblInputFile.TabIndex = 0;
            this.lblInputFile.Text = "Input File: ";
            // 
            // lblOutputFile
            // 
            this.lblOutputFile.AutoSize = true;
            this.lblOutputFile.Location = new System.Drawing.Point(20, 63);
            this.lblOutputFile.Name = "lblOutputFile";
            this.lblOutputFile.Size = new System.Drawing.Size(91, 20);
            this.lblOutputFile.TabIndex = 1;
            this.lblOutputFile.Text = "Output File:";
            // 
            // lblAlgorithm
            // 
            this.lblAlgorithm.AutoSize = true;
            this.lblAlgorithm.Location = new System.Drawing.Point(20, 120);
            this.lblAlgorithm.Name = "lblAlgorithm";
            this.lblAlgorithm.Size = new System.Drawing.Size(67, 20);
            this.lblAlgorithm.TabIndex = 2;
            this.lblAlgorithm.Text = "Algoritm";
            // 
            // lblKey
            // 
            this.lblKey.AutoSize = true;
            this.lblKey.Location = new System.Drawing.Point(400, 120);
            this.lblKey.Name = "lblKey";
            this.lblKey.Size = new System.Drawing.Size(39, 20);
            this.lblKey.TabIndex = 3;
            this.lblKey.Text = "Key:";
            // 
            // lblIV
            // 
            this.lblIV.AutoSize = true;
            this.lblIV.Location = new System.Drawing.Point(400, 160);
            this.lblIV.Name = "lblIV";
            this.lblIV.Size = new System.Drawing.Size(29, 20);
            this.lblIV.TabIndex = 4;
            this.lblIV.Text = "IV:";
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(20, 200);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(125, 20);
            this.lblMode.TabIndex = 5;
            this.lblMode.Text = "Mod de operare:";
            // 
            // lblPadding
            // 
            this.lblPadding.AutoSize = true;
            this.lblPadding.Location = new System.Drawing.Point(20, 250);
            this.lblPadding.Name = "lblPadding";
            this.lblPadding.Size = new System.Drawing.Size(127, 20);
            this.lblPadding.TabIndex = 6;
            this.lblPadding.Text = "Mod de padding:";
            // 
            // txtInputFile
            // 
            this.txtInputFile.Location = new System.Drawing.Point(120, 27);
            this.txtInputFile.Name = "txtInputFile";
            this.txtInputFile.Size = new System.Drawing.Size(500, 26);
            this.txtInputFile.TabIndex = 7;
            // 
            // txtOutputFile
            // 
            this.txtOutputFile.Location = new System.Drawing.Point(120, 67);
            this.txtOutputFile.Name = "txtOutputFile";
            this.txtOutputFile.Size = new System.Drawing.Size(500, 26);
            this.txtOutputFile.TabIndex = 8;
            // 
            // txtKey
            // 
            this.txtKey.Location = new System.Drawing.Point(450, 117);
            this.txtKey.Name = "txtKey";
            this.txtKey.Size = new System.Drawing.Size(280, 26);
            this.txtKey.TabIndex = 9;
            // 
            // txtIV
            // 
            this.txtIV.Location = new System.Drawing.Point(450, 157);
            this.txtIV.Name = "txtIV";
            this.txtIV.Size = new System.Drawing.Size(280, 26);
            this.txtIV.TabIndex = 10;
            // 
            // btnBrowseInput
            // 
            this.btnBrowseInput.Location = new System.Drawing.Point(640, 25);
            this.btnBrowseInput.Name = "btnBrowseInput";
            this.btnBrowseInput.Size = new System.Drawing.Size(100, 27);
            this.btnBrowseInput.TabIndex = 11;
            this.btnBrowseInput.Text = "Browse";
            this.btnBrowseInput.UseVisualStyleBackColor = true;
            this.btnBrowseInput.Click += new System.EventHandler(this.btnBrowseInput_Click);
            // 
            // btnBrowseOutput
            // 
            this.btnBrowseOutput.Location = new System.Drawing.Point(640, 65);
            this.btnBrowseOutput.Name = "btnBrowseOutput";
            this.btnBrowseOutput.Size = new System.Drawing.Size(100, 27);
            this.btnBrowseOutput.TabIndex = 12;
            this.btnBrowseOutput.Text = "Browse";
            this.btnBrowseOutput.UseVisualStyleBackColor = true;
            this.btnBrowseOutput.Click += new System.EventHandler(this.btnBrowseOutput_Click);
            // 
            // bntEncrypt
            // 
            this.bntEncrypt.Location = new System.Drawing.Point(150, 350);
            this.bntEncrypt.Name = "bntEncrypt";
            this.bntEncrypt.Size = new System.Drawing.Size(150, 40);
            this.bntEncrypt.TabIndex = 13;
            this.bntEncrypt.Text = "Encrypt";
            this.bntEncrypt.UseVisualStyleBackColor = true;
            this.bntEncrypt.Click += new System.EventHandler(this.bntEncrypt_Click);
            // 
            // bntDecrypt
            // 
            this.bntDecrypt.Location = new System.Drawing.Point(350, 350);
            this.bntDecrypt.Name = "bntDecrypt";
            this.bntDecrypt.Size = new System.Drawing.Size(150, 40);
            this.bntDecrypt.TabIndex = 14;
            this.bntDecrypt.Text = "Decrypt";
            this.bntDecrypt.UseVisualStyleBackColor = true;
            this.bntDecrypt.Click += new System.EventHandler(this.bntDecrypt_Click);
            // 
            // cmbAlgorithm
            // 
            this.cmbAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgorithm.FormattingEnabled = true;
            this.cmbAlgorithm.Location = new System.Drawing.Point(120, 117);
            this.cmbAlgorithm.Name = "cmbAlgorithm";
            this.cmbAlgorithm.Size = new System.Drawing.Size(200, 28);
            this.cmbAlgorithm.TabIndex = 15;
            // 
            // cmbMode
            // 
            this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMode.FormattingEnabled = true;
            this.cmbMode.Location = new System.Drawing.Point(160, 197);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.Size = new System.Drawing.Size(200, 28);
            this.cmbMode.TabIndex = 16;
            // 
            // cmbPadding
            // 
            this.cmbPadding.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPadding.FormattingEnabled = true;
            this.cmbPadding.Location = new System.Drawing.Point(160, 247);
            this.cmbPadding.Name = "cmbPadding";
            this.cmbPadding.Size = new System.Drawing.Size(350, 28);
            this.cmbPadding.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(798, 424);
            this.Controls.Add(this.cmbPadding);
            this.Controls.Add(this.cmbMode);
            this.Controls.Add(this.cmbAlgorithm);
            this.Controls.Add(this.bntDecrypt);
            this.Controls.Add(this.bntEncrypt);
            this.Controls.Add(this.btnBrowseOutput);
            this.Controls.Add(this.btnBrowseInput);
            this.Controls.Add(this.txtIV);
            this.Controls.Add(this.txtKey);
            this.Controls.Add(this.txtOutputFile);
            this.Controls.Add(this.txtInputFile);
            this.Controls.Add(this.lblPadding);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.lblIV);
            this.Controls.Add(this.lblKey);
            this.Controls.Add(this.lblAlgorithm);
            this.Controls.Add(this.lblOutputFile);
            this.Controls.Add(this.lblInputFile);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Laborator Criptografie";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInputFile;
        private System.Windows.Forms.Label lblOutputFile;
        private System.Windows.Forms.Label lblAlgorithm;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.Label lblIV;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblPadding;
        private System.Windows.Forms.TextBox txtInputFile;
        private System.Windows.Forms.TextBox txtOutputFile;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.TextBox txtIV;
        private System.Windows.Forms.Button btnBrowseInput;
        private System.Windows.Forms.Button btnBrowseOutput;
        private System.Windows.Forms.Button bntEncrypt;
        private System.Windows.Forms.Button bntDecrypt;
        private System.Windows.Forms.ComboBox cmbAlgorithm;
        private System.Windows.Forms.ComboBox cmbMode;
        private System.Windows.Forms.ComboBox cmbPadding;
    }
}

