namespace SecurityAppLR3.UI
{
	partial class AlgorithmForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlgorithmForm));
			txtInfo = new TextBox();
			SuspendLayout();
			// 
			// txtInfo
			// 
			txtInfo.Dock = DockStyle.Fill;
			txtInfo.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
			txtInfo.Location = new Point(0, 0);
			txtInfo.Margin = new Padding(3, 4, 3, 4);
			txtInfo.Multiline = true;
			txtInfo.Name = "txtInfo";
			txtInfo.ReadOnly = true;
			txtInfo.ScrollBars = ScrollBars.Vertical;
			txtInfo.Size = new Size(622, 541);
			txtInfo.TabIndex = 0;
			txtInfo.Text = resources.GetString("txtInfo.Text");
			// 
			// AlgorithmForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(622, 541);
			Controls.Add(txtInfo);
			Margin = new Padding(3, 4, 3, 4);
			Name = "AlgorithmForm";
			Text = "AlgirithmForm";
			ResumeLayout(false);
			PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox txtInfo;
	}
}