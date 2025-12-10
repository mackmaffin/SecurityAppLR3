using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SecurityAppLR3.Core;

namespace SecurityAppLR3.UI
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();

			btnBrowseInput.Click += OnBrowseInput;
			btnBrowseOutput.Click += OnBrowseOutput;
			btnEncrypt.Click += OnEncrypt;
			btnDecrypt.Click += OnDecrypt;
			btnLoadKeyFile.Click += OnLoadKeyFile;
			btnGenerateIv.Click += OnGenerateIv;
			btnAlgo.Click += (s, e) => new AlgorithmForm().ShowDialog(this);
			btnOneStep.Click += OnOneStep;

			AllowDrop = true;
			DragEnter += OnDragEnter;
			DragDrop += OnDragDrop;
		}

		void OnBrowseInput(object sender, EventArgs e)
		{
			var ofd = new OpenFileDialog
			{
				Title = "Выберите исходный файл (≥ 1 КБ)",
				Filter = "Все файлы|*.*"
			};
			if (ofd.ShowDialog(this) == DialogResult.OK)
			{
				txtInputPath.Text = ofd.FileName;
				var len = new FileInfo(ofd.FileName).Length;
				if (len < 1024)
					MessageBox.Show(this, "Рекомендуется файл не менее 1 КБ", "Предупреждение");
			}
		}

		void OnBrowseOutput(object sender, EventArgs e)
		{
			var sfd = new SaveFileDialog
			{
				Title = "Выберите файл назначения",
				Filter = "Все файлы|*.*",
				FileName = "encrypted.bin"
			};
			if (sfd.ShowDialog(this) == DialogResult.OK)
				txtOutputPath.Text = sfd.FileName;
		}

		void OnEncrypt(object sender, EventArgs e)
		{
			if (!CheckPaths())
				return;

			byte[] key;
			byte[] iv;
			if (!TryGetKey(out key))
				return;
			if (!TryGetIv(out iv))
				return;

			try
			{
				DesCbc.EncryptFile(txtInputPath.Text, txtOutputPath.Text, key, iv);
				MessageBox.Show(this, "Шифрование завершено", "Готово");
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Ошибка");
			}
		}

		void OnDecrypt(object sender, EventArgs e)
		{
			if (!CheckPaths())
				return;

			byte[] key;
			byte[] iv;
			if (!TryGetKey(out key))
				return;
			if (!TryGetIv(out iv))
				return;

			try
			{
				DesCbc.DecryptFile(txtInputPath.Text, txtOutputPath.Text, key, iv);
				MessageBox.Show(this, "Расшифрование завершено", "Готово");
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Ошибка");
			}
		}

		void OnLoadKeyFile(object sender, EventArgs e)
		{
			var ofd = new OpenFileDialog
			{
				Title = "Выберите файл с ключом",
				Filter = "Все файлы|*.*"
			};
			if (ofd.ShowDialog(this) == DialogResult.OK)
			{
				var bytes = File.ReadAllBytes(ofd.FileName);
				txtKey.Text = BitConverter.ToString(bytes).Replace("-", "");
			}
		}

		void OnGenerateIv(object sender, EventArgs e)
		{
			var rng = new Random();
			var iv = new byte[8];
			rng.NextBytes(iv);
			txtIv.Text = BitConverter.ToString(iv).Replace("-", "").ToLower();
		}

		void OnOneStep(object sender, EventArgs e)
		{
			if (!File.Exists(txtInputPath.Text))
			{
				MessageBox.Show(this, "Выберите файл для анализа", "Ошибка");
				return;
			}

			byte[] block = File.ReadAllBytes(txtInputPath.Text);
			if (block.Length < 8)
			{
				MessageBox.Show(this, "Файл должен содержать хотя бы 8 байт", "Ошибка");
				return;
			}

			byte[] keyBytes;
			if (!TryGetKey(out keyBytes))
				return;

			byte[] firstBlock = new byte[8];
			Buffer.BlockCopy(block, 0, firstBlock, 0, 8);

			new StepForm(firstBlock, keyBytes).ShowDialog(this);
		}


		bool CheckPaths()
		{
			if (string.IsNullOrWhiteSpace(txtInputPath.Text) || !File.Exists(txtInputPath.Text))
			{
				MessageBox.Show(this, "Выберите исходный файл", "Ошибка");
				return false;
			}

			if (string.IsNullOrWhiteSpace(txtOutputPath.Text))
			{
				var sfd = new SaveFileDialog
				{
					Title = "Выберите файл назначения",
					Filter = "Все файлы|*.*",
					FileName = "output.bin"
				};
				if (sfd.ShowDialog(this) != DialogResult.OK)
					return false;
				txtOutputPath.Text = sfd.FileName;
			}

			return true;
		}

		bool TryGetKey(out byte[]? key)
		{
			key = null;
			var text = txtKey.Text.Trim();
			if (string.IsNullOrEmpty(text))
			{
				MessageBox.Show(this, "Введите пароль/ключ или загрузите его из файла", "Ошибка");
				return false;
			}

			if (IsHexString(text))
			{
				try
				{
					key = HexToBytes(text);
					return true;
				}
				catch
				{
					MessageBox.Show(this, "Некорректный формат ключа (hex)", "Ошибка");
					return false;
				}
			}
			else
			{
				key = Encoding.UTF8.GetBytes(text);
				return true;
			}
		}

		bool TryGetIv(out byte[]? iv)
		{
			iv = null;
			var text = txtIv.Text.Trim();
			if (string.IsNullOrEmpty(text))
			{
				var rng = new Random();
				iv = new byte[8];
				rng.NextBytes(iv);
				txtIv.Text = BitConverter.ToString(iv).Replace("-", "").ToLower();
				return true;
			}

			if (!IsHexString(text))
			{
				MessageBox.Show(this, "IV должен быть в hex-формате", "Ошибка");
				return false;
			}

			try
			{
				iv = HexToBytes(text);
				return true;
			}
			catch
			{
				MessageBox.Show(this, "Некорректный формат IV", "Ошибка");
				return false;
			}
		}

		bool IsHexString(string s)
		{
			if (s.Length == 0 || s.Length % 2 != 0)
				return false;
			for (int i = 0; i < s.Length; i++)
			{
				char c = s[i];
				bool ok = (c >= '0' && c <= '9') ||
						  (c >= 'a' && c <= 'f') ||
						  (c >= 'A' && c <= 'F');
				if (!ok) return false;
			}
			return true;
		}

		byte[] HexToBytes(string hex)
		{
			int len = hex.Length / 2;
			byte[] result = new byte[len];
			for (int i = 0; i < len; i++)
			{
				string chunk = hex.Substring(i * 2, 2);
				result[i] = Convert.ToByte(chunk, 16);
			}
			return result;
		}

		void OnDragEnter(object sender, DragEventArgs e)
		{
			if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
				e.Effect = DragDropEffects.Copy;
		}

		void OnDragDrop(object sender, DragEventArgs e)
		{
			if (e.Data == null) return;
			var files = (string[])e.Data.GetData(DataFormats.FileDrop);
			if (files.Length > 0)
				txtInputPath.Text = files[0];
		}
	}
}
