using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using SecurityAppLR3.Core;

namespace SecurityAppLR3.UI
{
	public partial class StepForm : Form
	{
		readonly byte[] data;
		readonly byte[] key;

		public StepForm(byte[] blockData, byte[] keyBytes)
		{
			InitializeComponent();
			data = blockData;
			key = keyBytes;
			Load += (s, e) => InitAndCalc();
			btnCalc.Click += (s, e) => Calc();
		}

		void InitAndCalc()
		{
			cmbRound.Items.Clear();
			for (int i = 0; i < 16; i++)
				cmbRound.Items.Add(i);

			cmbRound.SelectedIndex = 0;
			Calc();
		}

		void Calc()
		{
			int r = (int)cmbRound.SelectedItem;

			var res = DesCbc.AnalyzeRound(data, key, r);

			var dt = new DataTable();
			dt.Columns.Add("Параметр", typeof(string));
			dt.Columns.Add("Значение", typeof(string));

			dt.Rows.Add("Раунд", res.Round);
			dt.Rows.Add("L до", Hex32(res.L_before));
			dt.Rows.Add("R до", Hex32(res.R_before));
			dt.Rows.Add("E(R)", Hex48(res.E_R));
			dt.Rows.Add("E(R) XOR K", Hex48(res.E_R_xor_K));
			dt.Rows.Add("S-блоки", Hex32(res.S_output));
			dt.Rows.Add("P выход", Hex32(res.P_output));
			dt.Rows.Add("F(R,K)", Hex32(res.F_output));
			dt.Rows.Add("L после", Hex32(res.L_after));
			dt.Rows.Add("R после", Hex32(res.R_after));

			grid.DataSource = dt;
		}

		string Hex32(uint v) => v.ToString("x8");
		string Hex48(ulong v) => v.ToString("x12");
	}
}
