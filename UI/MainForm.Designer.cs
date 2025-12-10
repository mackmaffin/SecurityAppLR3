namespace SecurityAppLR3.UI
{
	partial class MainForm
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
			txtStudent = new TextBox();
			label1 = new Label();
			label2 = new Label();
			txtGroup = new TextBox();
			label3 = new Label();
			txtVariant = new TextBox();
			label4 = new Label();
			txtInputPath = new TextBox();
			btnBrowseInput = new Button();
			label5 = new Label();
			txtOutputPath = new TextBox();
			btnEncrypt = new Button();
			btnOneStep = new Button();
			btnAlgo = new Button();
			btnBrowseOutput = new Button();
			label6 = new Label();
			txtKey = new TextBox();
			label7 = new Label();
			txtIv = new TextBox();
			btnDecrypt = new Button();
			btnLoadKeyFile = new Button();
			btnGenerateIv = new Button();
			SuspendLayout();
			// 
			// txtStudent
			// 
			txtStudent.Location = new Point(12, 48);
			txtStudent.Margin = new Padding(3, 4, 3, 4);
			txtStudent.Name = "txtStudent";
			txtStudent.ReadOnly = true;
			txtStudent.Size = new Size(213, 27);
			txtStudent.TabIndex = 0;
			txtStudent.Text = "Яшин Артём Александрович";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(12, 24);
			label1.Name = "label1";
			label1.Size = new Size(42, 20);
			label1.TabIndex = 1;
			label1.Text = "ФИО";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(230, 24);
			label2.Name = "label2";
			label2.Size = new Size(58, 20);
			label2.TabIndex = 3;
			label2.Text = "Группа";
			// 
			// txtGroup
			// 
			txtGroup.Location = new Point(231, 48);
			txtGroup.Margin = new Padding(3, 4, 3, 4);
			txtGroup.Name = "txtGroup";
			txtGroup.ReadOnly = true;
			txtGroup.Size = new Size(68, 27);
			txtGroup.TabIndex = 2;
			txtGroup.Text = "ПИбд-43";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(305, 24);
			label3.Name = "label3";
			label3.Size = new Size(67, 20);
			label3.TabIndex = 5;
			label3.Text = "Вариант";
			// 
			// txtVariant
			// 
			txtVariant.Location = new Point(305, 48);
			txtVariant.Margin = new Padding(3, 4, 3, 4);
			txtVariant.Name = "txtVariant";
			txtVariant.ReadOnly = true;
			txtVariant.Size = new Size(98, 27);
			txtVariant.TabIndex = 4;
			txtVariant.Text = "2 (DES+CBC)";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(12, 112);
			label4.Name = "label4";
			label4.Size = new Size(108, 20);
			label4.TabIndex = 7;
			label4.Text = "Входной файл";
			// 
			// txtInputPath
			// 
			txtInputPath.Location = new Point(12, 136);
			txtInputPath.Margin = new Padding(3, 4, 3, 4);
			txtInputPath.Name = "txtInputPath";
			txtInputPath.ReadOnly = true;
			txtInputPath.Size = new Size(336, 27);
			txtInputPath.TabIndex = 6;
			// 
			// btnBrowseInput
			// 
			btnBrowseInput.Location = new Point(354, 136);
			btnBrowseInput.Margin = new Padding(3, 4, 3, 4);
			btnBrowseInput.Name = "btnBrowseInput";
			btnBrowseInput.Size = new Size(207, 27);
			btnBrowseInput.TabIndex = 8;
			btnBrowseInput.Text = "Выбрать входной файл";
			btnBrowseInput.UseVisualStyleBackColor = true;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(12, 177);
			label5.Name = "label5";
			label5.Size = new Size(119, 20);
			label5.TabIndex = 10;
			label5.Text = "Выходной файл";
			// 
			// txtOutputPath
			// 
			txtOutputPath.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
			txtOutputPath.Location = new Point(12, 201);
			txtOutputPath.Margin = new Padding(3, 4, 3, 4);
			txtOutputPath.Name = "txtOutputPath";
			txtOutputPath.ReadOnly = true;
			txtOutputPath.Size = new Size(336, 27);
			txtOutputPath.TabIndex = 9;
			// 
			// btnEncrypt
			// 
			btnEncrypt.Location = new Point(8, 448);
			btnEncrypt.Margin = new Padding(3, 4, 3, 4);
			btnEncrypt.Name = "btnEncrypt";
			btnEncrypt.Size = new Size(123, 46);
			btnEncrypt.TabIndex = 11;
			btnEncrypt.Text = "Зашифровать\r\n";
			btnEncrypt.UseVisualStyleBackColor = true;
			// 
			// btnOneStep
			// 
			btnOneStep.Location = new Point(440, 448);
			btnOneStep.Margin = new Padding(3, 4, 3, 4);
			btnOneStep.Name = "btnOneStep";
			btnOneStep.Size = new Size(121, 46);
			btnOneStep.TabIndex = 14;
			btnOneStep.Text = "Один цикл";
			btnOneStep.UseVisualStyleBackColor = true;
			// 
			// btnAlgo
			// 
			btnAlgo.Location = new Point(266, 448);
			btnAlgo.Margin = new Padding(3, 4, 3, 4);
			btnAlgo.Name = "btnAlgo";
			btnAlgo.Size = new Size(166, 46);
			btnAlgo.TabIndex = 15;
			btnAlgo.Text = "Алгоритм DES+CBC";
			btnAlgo.UseVisualStyleBackColor = true;
			// 
			// btnBrowseOutput
			// 
			btnBrowseOutput.Location = new Point(354, 201);
			btnBrowseOutput.Margin = new Padding(3, 4, 3, 4);
			btnBrowseOutput.Name = "btnBrowseOutput";
			btnBrowseOutput.Size = new Size(207, 27);
			btnBrowseOutput.TabIndex = 17;
			btnBrowseOutput.Text = "Выбрать файл назначения";
			btnBrowseOutput.UseVisualStyleBackColor = true;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(12, 243);
			label6.Name = "label6";
			label6.Size = new Size(141, 20);
			label6.TabIndex = 19;
			label6.Text = "Ключ шифрования";
			// 
			// txtKey
			// 
			txtKey.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
			txtKey.Location = new Point(12, 267);
			txtKey.Margin = new Padding(3, 4, 3, 4);
			txtKey.Name = "txtKey";
			txtKey.Size = new Size(336, 27);
			txtKey.TabIndex = 18;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(12, 311);
			label7.Name = "label7";
			label7.Size = new Size(140, 20);
			label7.TabIndex = 21;
			label7.Text = "Начальный вектор";
			// 
			// txtIv
			// 
			txtIv.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
			txtIv.Location = new Point(12, 335);
			txtIv.Margin = new Padding(3, 4, 3, 4);
			txtIv.Name = "txtIv";
			txtIv.Size = new Size(336, 27);
			txtIv.TabIndex = 20;
			// 
			// btnDecrypt
			// 
			btnDecrypt.Location = new Point(137, 448);
			btnDecrypt.Margin = new Padding(3, 4, 3, 4);
			btnDecrypt.Name = "btnDecrypt";
			btnDecrypt.Size = new Size(123, 46);
			btnDecrypt.TabIndex = 22;
			btnDecrypt.Text = "Расшифровать";
			btnDecrypt.UseVisualStyleBackColor = true;
			// 
			// btnLoadKeyFile
			// 
			btnLoadKeyFile.Location = new Point(354, 267);
			btnLoadKeyFile.Margin = new Padding(3, 4, 3, 4);
			btnLoadKeyFile.Name = "btnLoadKeyFile";
			btnLoadKeyFile.Size = new Size(207, 27);
			btnLoadKeyFile.TabIndex = 23;
			btnLoadKeyFile.Text = "Загрузить ключ из файла";
			btnLoadKeyFile.UseVisualStyleBackColor = true;
			// 
			// btnGenerateIv
			// 
			btnGenerateIv.Location = new Point(354, 335);
			btnGenerateIv.Margin = new Padding(3, 4, 3, 4);
			btnGenerateIv.Name = "btnGenerateIv";
			btnGenerateIv.Size = new Size(207, 27);
			btnGenerateIv.TabIndex = 24;
			btnGenerateIv.Text = "Сгенерировать IV";
			btnGenerateIv.UseVisualStyleBackColor = true;
			// 
			// MainForm
			// 
			AllowDrop = true;
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(570, 513);
			Controls.Add(btnGenerateIv);
			Controls.Add(btnLoadKeyFile);
			Controls.Add(btnDecrypt);
			Controls.Add(label7);
			Controls.Add(txtIv);
			Controls.Add(label6);
			Controls.Add(txtKey);
			Controls.Add(btnBrowseOutput);
			Controls.Add(btnAlgo);
			Controls.Add(btnOneStep);
			Controls.Add(btnEncrypt);
			Controls.Add(label5);
			Controls.Add(txtOutputPath);
			Controls.Add(btnBrowseInput);
			Controls.Add(label4);
			Controls.Add(txtInputPath);
			Controls.Add(label3);
			Controls.Add(txtVariant);
			Controls.Add(label2);
			Controls.Add(txtGroup);
			Controls.Add(label1);
			Controls.Add(txtStudent);
			Margin = new Padding(3, 4, 3, 4);
			Name = "MainForm";
			Text = "Главная форма";
			ResumeLayout(false);
			PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox txtStudent;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtGroup;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtVariant;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox txtInputPath;
		private System.Windows.Forms.Button btnBrowseInput;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.TextBox txtOutputPath;
		private System.Windows.Forms.Button btnEncrypt;
		private System.Windows.Forms.Button btnOneStep;
		private System.Windows.Forms.Button btnAlgo;
		private Button btnBrowseOutput;
		private Label label6;
		private TextBox txtKey;
		private Label label7;
		private TextBox txtIv;
		private Button btnDecrypt;
		private Button btnLoadKeyFile;
		private Button btnGenerateIv;
	}
}