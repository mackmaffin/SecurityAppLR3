namespace SecurityAppLR3.UI
{
	partial class StepForm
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
			cmbRound = new ComboBox();
			label1 = new Label();
			btnCalc = new Button();
			grid = new DataGridView();
			((System.ComponentModel.ISupportInitialize)grid).BeginInit();
			SuspendLayout();
			// 
			// cmbRound
			// 
			cmbRound.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbRound.FormattingEnabled = true;
			cmbRound.Location = new Point(12, 45);
			cmbRound.Margin = new Padding(3, 4, 3, 4);
			cmbRound.Name = "cmbRound";
			cmbRound.Size = new Size(102, 28);
			cmbRound.TabIndex = 0;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(12, 21);
			label1.Name = "label1";
			label1.Size = new Size(45, 20);
			label1.TabIndex = 1;
			label1.Text = "Шаг i";
			// 
			// btnCalc
			// 
			btnCalc.Location = new Point(135, 45);
			btnCalc.Margin = new Padding(3, 4, 3, 4);
			btnCalc.Name = "btnCalc";
			btnCalc.Size = new Size(112, 29);
			btnCalc.TabIndex = 2;
			btnCalc.Text = "Рассчитать";
			btnCalc.UseVisualStyleBackColor = true;
			// 
			// grid
			// 
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grid.Location = new Point(12, 98);
			grid.Margin = new Padding(3, 4, 3, 4);
			grid.Name = "grid";
			grid.ReadOnly = true;
			grid.RowHeadersWidth = 51;
			grid.RowTemplate.Height = 24;
			grid.Size = new Size(818, 504);
			grid.TabIndex = 3;
			// 
			// StepForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(842, 616);
			Controls.Add(grid);
			Controls.Add(btnCalc);
			Controls.Add(label1);
			Controls.Add(cmbRound);
			Margin = new Padding(3, 4, 3, 4);
			Name = "StepForm";
			Text = "StepForm";
			((System.ComponentModel.ISupportInitialize)grid).EndInit();
			ResumeLayout(false);
			PerformLayout();

		}

		#endregion

		private System.Windows.Forms.ComboBox cmbRound;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnCalc;
		private System.Windows.Forms.DataGridView grid;
	}
}