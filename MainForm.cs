using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

internal sealed class MainForm : Form
{
	private readonly TextBox links = new TextBox();

	private readonly TextBox dest = new TextBox();

	private readonly TextBox name = new TextBox();

	private readonly TextBox log = new TextBox();

	private readonly Button browse = new Button();

	private readonly Button suggest = new Button();

	private readonly Button install = new Button();

	private readonly Button run = new Button();

	private readonly Button open = new Button();

	private readonly ComboBox mode = new ComboBox();

	private readonly Label status = new Label();

	private readonly Label hint = new Label();

	private readonly Label preview = new Label();

	private readonly Label nameLabel = new Label();

	private readonly Label titlesLabel = new Label();

	private readonly DataGridView titles = new DataGridView();

	private readonly System.Windows.Forms.Timer namingTimer = new System.Windows.Forms.Timer
	{
		Interval = 650
	};

	private CancellationTokenSource naming;

	private bool editingName;

	private bool applyingName;

	private bool namingNeeded;

	private List<string> shownJobs = new List<string>();

	private static readonly string ListFolder = "Vídeos do YouTube";

	private readonly ProgressBar progress = new ProgressBar();

	private readonly string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

	private readonly string app = AppDomain.CurrentDomain.BaseDirectory;

	private string finalDir;

	private bool busy;

	private static readonly string[,] components = new string[3, 3]
	{
		{ "yt-dlp.exe", "yt-dlp.yt-dlp", "yt-dlp" },
		{ "ffmpeg.exe", "Gyan.FFmpeg", "FFmpeg" },
		{ "deno.exe", "DenoLand.Deno", "Deno" }
	};

	private string Settings => Path.Combine(local, "BaixadorDeVideosPublico", "destino.txt");

	private string LinkDir => Path.Combine(local, "Microsoft", "WinGet", "Links");

	private string Winget => Path.Combine(local, "Microsoft", "WindowsApps", "winget.exe");

	public MainForm()
	{
		Text = "Baixador de Vídeos 1.2.2 | Edição pública";
		base.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		Font = new Font("Segoe UI", 10f);
		base.ClientSize = new Size(750, 658);
		MinimumSize = new Size(700, 565);
		base.StartPosition = FormStartPosition.CenterScreen;
		BackColor = Color.FromArgb(245, 248, 247);
		base.AutoScaleMode = AutoScaleMode.Font;
		TableLayoutPanel t = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(22),
			ColumnCount = 1,
			RowCount = 16
		};
		t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		int[] array = new int[15]
		{
			47, 37, 23, 32, 22, 36, 22, 36, 0, 0,
			25, 47, 27, 25, 46
		};
		foreach (int num in array)
		{
			t.RowStyles.Add(new RowStyle(SizeType.Absolute, num));
		}
		t.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		t.Controls.Add(new Label
		{
			Text = "Baixador de Vídeos",
			Font = new Font("Segoe UI", 22f, FontStyle.Bold),
			Dock = DockStyle.Fill,
			ForeColor = Color.FromArgb(18, 65, 56)
		}, 0, 0);
		mode.DropDownStyle = ComboBoxStyle.DropDownList;
		mode.Items.AddRange(new object[] { "YouTube  |  Playlist completa", "YouTube  |  Um vídeo", "YouTube  |  Vários vídeos", "Outros sites  |  Um vídeo", "Outros sites  |  Vários vídeos" });
		mode.Dock = DockStyle.Fill;
		t.Controls.Add(mode, 0, 1);
		hint.Dock = DockStyle.Fill;
		t.Controls.Add(hint, 0, 2);
		links.WordWrap = false;
		links.Dock = DockStyle.Fill;
		t.Controls.Add(links, 0, 3);
		t.Controls.Add(LabelFor("Local do arquivo"), 0, 4);
		browse.Text = "Escolher…";
		t.Controls.Add(Row(dest, browse, 120), 0, 5);
		nameLabel.Dock = DockStyle.Fill;
		nameLabel.TextAlign = ContentAlignment.BottomLeft;
		t.Controls.Add(nameLabel, 0, 6);
		suggest.Text = "Editar nome";
		name.MaxLength = 100;
		t.Controls.Add(Row(name, suggest, 120), 0, 7);
		titlesLabel.Dock = DockStyle.Fill;
		t.Controls.Add(titlesLabel, 0, 8);
		titles.Dock = DockStyle.Fill;
		titles.AllowUserToAddRows = false;
		titles.AllowUserToDeleteRows = false;
		titles.AllowUserToResizeRows = false;
		titles.RowHeadersVisible = false;
		titles.BackgroundColor = Color.White;
		titles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
		titles.Columns.Add(new DataGridViewTextBoxColumn
		{
			HeaderText = "Link do YouTube",
			ReadOnly = true,
			FillWeight = 62f,
			SortMode = DataGridViewColumnSortMode.NotSortable
		});
		titles.Columns.Add(new DataGridViewTextBoxColumn
		{
			HeaderText = "Nome do vídeo (editável)",
			MaxInputLength = 100,
			FillWeight = 100f,
			SortMode = DataGridViewColumnSortMode.NotSortable
		});
		t.Controls.Add(titles, 0, 9);
		preview.Dock = DockStyle.Fill;
		preview.AutoEllipsis = true;
		preview.ForeColor = Color.FromArgb(18, 65, 56);
		t.Controls.Add(preview, 0, 10);
		FlowLayoutPanel flowLayoutPanel = new FlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			WrapContents = false,
			Padding = new Padding(0, 4, 0, 0)
		};
		Style(install, "Instalar dependências", 171);
		Style(run, "Baixar vídeos", 142);
		Style(open, "Abrir local", 117);
		run.BackColor = Color.FromArgb(24, 95, 77);
		run.ForeColor = Color.White;
		run.FlatAppearance.BorderSize = 0;
		flowLayoutPanel.Controls.AddRange(new Control[3] { install, run, open });
		t.Controls.Add(flowLayoutPanel, 0, 11);
		progress.Dock = DockStyle.Fill;
		progress.Margin = new Padding(4, 4, 4, 4);
		t.Controls.Add(progress, 0, 12);
		status.Dock = DockStyle.Fill;
		status.AutoEllipsis = true;
		t.Controls.Add(status, 0, 13);
		log.Multiline = true;
		log.ReadOnly = true;
		log.WordWrap = true;
		log.ScrollBars = ScrollBars.Vertical;
		log.Dock = DockStyle.Fill;
		log.BackColor = Color.White;
		t.Controls.Add(new Label {
            Text = "USE SOMENTE CONTEÚDO AUTORIZADO. Acesso público não é permissão para baixar. Leia os termos do site e os avisos da licença.",
            Dock = DockStyle.Fill, ForeColor = Color.FromArgb(118,64,12),
            Font = new Font("Segoe UI",9f,FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft
        }, 0, 14);
        t.Controls.Add(log, 0, 15);
		base.Controls.Add(t);
		mode.SelectedIndexChanged += delegate
		{
			int selectedIndex = DownloadRules.Kind(mode.SelectedIndex);
            bool other = DownloadRules.Other(mode.SelectedIndex);
            finalDir = null;
			if (selectedIndex != 2 && links.Text.Any(char.IsWhiteSpace))
			{
				links.Clear();
			}
			t.SuspendLayout();
			links.Multiline = selectedIndex == 2;
			links.ScrollBars = ((selectedIndex == 2) ? ScrollBars.Vertical : ScrollBars.None);
			links.MaxLength = ((selectedIndex == 2) ? 120000 : 4096);
			t.RowStyles[3].Height = ((selectedIndex == 2) ? 66 : 32);
			t.RowStyles[8].Height = ((selectedIndex == 2) ? 24 : 0);
			t.RowStyles[9].Height = ((selectedIndex == 2) ? 110 : 0);
			DataGridView dataGridView = titles;
			bool visible = (titlesLabel.Visible = selectedIndex == 2);
			dataGridView.Visible = visible;
			MinimumSize = new Size(700, (selectedIndex == 2) ? 660 : 540);
			if (selectedIndex == 2 && base.ClientSize.Height < 640)
			{
				base.ClientSize = new Size(base.ClientSize.Width, 640);
			}
			titlesLabel.Text = "Nomes dos vídeos • clique duas vezes no nome para editar";
			hint.Text = other ? (selectedIndex == 2 ? "Cole links diretos autorizados, um por linha." : "Cole o link direto autorizado do arquivo de vídeo.") : selectedIndex switch
			{
				0 => "Cole o link da playlist do YouTube.", 
				2 => "Cole os links, um por linha.", 
				_ => "Cole o link de um vídeo do YouTube.", 
			};
			nameLabel.Text = selectedIndex switch
			{
				1 => "Nome do vídeo (sem extensão)", 
				0 => "Nome da playlist (pasta)", 
				_ => "Nome da pasta dos vídeos", 
			};
			run.Text = ((selectedIndex == 1) ? "Baixar vídeo" : "Baixar vídeos");
			shownJobs.Clear();
			titles.Rows.Clear();
			titles.Columns[0].HeaderText = other ? "Link direto do vídeo" : "Link do YouTube";
            SetName((selectedIndex == 2) ? (other ? "Vídeos de outros sites" : ListFolder) : "");
			NameLater(linksChanged: false);
			t.ResumeLayout(performLayout: true);
		};
		mode.SelectedIndex = 3;
		links.TextChanged += delegate
		{
			finalDir = null;
			NameLater(linksChanged: true);
		};
		dest.TextChanged += delegate
		{
			finalDir = null;
			Preview();
		};
		name.TextChanged += delegate
		{
			if (!applyingName)
			{
				editingName = true;
			}
			finalDir = null;
			Preview();
		};
		namingTimer.Tick += async delegate
		{
			namingTimer.Stop();
			await NameLinks();
		};
		try
		{
			if (File.Exists(Settings))
			{
				dest.Text = File.ReadAllText(Settings, Encoding.UTF8).Trim();
			}
		}
		catch (IOException)
		{
		}
		if (!Directory.Exists(dest.Text))
		{
			dest.Text = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
		}
		if (!Directory.Exists(dest.Text))
		{
			dest.Text = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		}
		browse.Click += delegate
		{
			using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = "Escolha onde salvar os vídeos";
			if (Directory.Exists(dest.Text))
			{
				folderBrowserDialog.SelectedPath = dest.Text;
			}
			if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK)
			{
				dest.Text = folderBrowserDialog.SelectedPath;
			}
		};
		open.Click += delegate
		{
			try
			{
				string text = finalDir ?? ((DownloadRules.Kind(mode.SelectedIndex) != 1 && DownloadRules.SafeName(name.Text.Trim())) ? Path.Combine(dest.Text, name.Text.Trim()) : dest.Text);
				if (!Directory.Exists(text))
				{
					text = dest.Text;
				}
				if (Directory.Exists(text))
				{
					Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"), DownloadRules.Arg(text));
				}
				else
				{
					status.Text = "Escolha uma pasta existente.";
				}
			}
			catch (Exception e)
			{
				Error(e);
			}
		};
		suggest.Click += delegate
		{
			editingName = true;
			name.Focus();
			name.SelectAll();
		};
		run.Click += async delegate
		{
			await Download();
		};
		install.Click += async delegate
		{
			await Install();
		};
		base.FormClosing += delegate(object a, FormClosingEventArgs b)
		{
			if (busy)
			{
				b.Cancel = true;
				MessageBox.Show(this, "Aguarde a etapa em andamento terminar antes de fechar.", "Baixador de Vídeos");
			}
			else
			{
				CancelNaming();
				namingTimer.Dispose();
			}
		};
		status.Text = "Escolha o modo e cole o link.";
		Append("Projeto gratuito • GPL v3 ou posterior. Use apenas conteúdo cujo download seja autorizado pelos titulares e pela plataforma. Não contorne proteções, não use conteúdo pago ou privado. Veja LEIA-ME.txt e AVISOS-TERCEIROS.txt.");
	}

	private static Label LabelFor(string value)
	{
		return new Label
		{
			Text = value,
			Dock = DockStyle.Fill,
			TextAlign = ContentAlignment.BottomLeft
		};
	}

	private static TableLayoutPanel Row(TextBox box, Button b, int width)
	{
		TableLayoutPanel obj = new TableLayoutPanel
		{
			ColumnCount = 2,
			Dock = DockStyle.Fill,
			ColumnStyles = 
			{
				new ColumnStyle(SizeType.Percent, 100f),
				new ColumnStyle(SizeType.Absolute, width)
			}
		};
		box.Dock = DockStyle.Fill;
		b.Dock = DockStyle.Fill;
		obj.Controls.Add(box, 0, 0);
		obj.Controls.Add(b, 1, 0);
		return obj;
	}

	private static void Style(Button b, string label, int width)
	{
		b.Text = label;
		b.Width = width;
		b.Height = 33;
		b.FlatStyle = FlatStyle.Flat;
		b.Margin = new Padding(3, 2, 8, 1);
	}

	private void SetName(string value)
	{
		applyingName = true;
		try
		{
			name.Text = value;
			editingName = false;
		}
		finally
		{
			applyingName = false;
		}
	}

	private void CancelNaming()
	{
		namingTimer.Stop();
		CancellationTokenSource cancellationTokenSource = naming;
		naming = null;
		cancellationTokenSource?.Cancel();
	}

	private void NameLater(bool linksChanged)
	{
		CancelNaming();
		if (linksChanged && DownloadRules.Kind(mode.SelectedIndex) != 2)
		{
			SetName("");
		}
		if (!busy)
		{
			if (string.IsNullOrWhiteSpace(links.Text))
			{
				namingNeeded = false;
				titles.Rows.Clear();
				shownJobs.Clear();
				SetProgress("Cole um link do modo selecionado.", 0);
			}
			else
			{
				namingNeeded = true;
				namingTimer.Start();
			}
		}
	}

	private void Preview()
	{
		try
		{
			string text = name.Text.Trim();
			preview.Text = "Salvar em: " + (DownloadRules.SafeName(text) ? Path.Combine(dest.Text, (DownloadRules.Kind(mode.SelectedIndex) == 1) ? (text + (DownloadRules.Other(mode.SelectedIndex) ? " (extensão original)" : ".mp4")) : text) : dest.Text);
		}
		catch (ArgumentException)
		{
			preview.Text = "Local inválido.";
		}
	}

	private void Popup(string message, MessageBoxIcon icon)
	{
		MessageBox.Show(this, message, "Baixador de Vídeos", MessageBoxButtons.OK, icon);
	}

	private void Ui(Action a)
	{
		if (!base.IsDisposed && base.IsHandleCreated)
		{
			if (base.InvokeRequired)
			{
				BeginInvoke(a);
			}
			else
			{
				a();
			}
		}
	}

	private void Append(string line)
	{
		if (log.TextLength > 53000)
		{
			log.Text = log.Text.Substring(log.TextLength - 30000);
		}
		log.AppendText(line + Environment.NewLine);
	}

	private void SetProgress(string text, int p = -1)
	{
		status.Text = text;
		progress.Style = ((p >= 0) ? ProgressBarStyle.Continuous : ProgressBarStyle.Marquee);
		if (p >= 0)
		{
			progress.Value = Math.Max(0, Math.Min(100, p));
		}
	}

	private void Busy(bool value)
	{
		busy = value;
		ComboBox comboBox = mode;
		Button button = browse;
		Button button2 = run;
		Button button3 = open;
		Button button4 = install;
		bool flag = (suggest.Enabled = !value);
		bool flag3 = (button4.Enabled = flag);
		bool flag5 = (button3.Enabled = flag3);
		bool flag7 = (button2.Enabled = flag5);
		bool enabled = (button.Enabled = flag7);
		comboBox.Enabled = enabled;
		TextBox textBox = links;
		TextBox textBox2 = dest;
		TextBox textBox3 = name;
		flag5 = (titles.ReadOnly = value);
		flag7 = (textBox3.ReadOnly = flag5);
		enabled = (textBox2.ReadOnly = flag7);
		textBox.ReadOnly = enabled;
		titles.Columns[0].ReadOnly = true;
	}

	private void Error(Exception e)
	{
		SetProgress("Não concluído. Veja os detalhes.", 0);
		Append(e.Message);
	}

	private IEnumerable<string> ToolDirs()
	{
		yield return LinkDir;
		EnvironmentVariableTarget[] array = new EnvironmentVariableTarget[3]
		{
			EnvironmentVariableTarget.User,
			EnvironmentVariableTarget.Machine,
			EnvironmentVariableTarget.Process
		};
		foreach (EnvironmentVariableTarget target in array)
		{
			string[] array2 = (Environment.GetEnvironmentVariable("PATH", target) ?? "").Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				string text = Environment.ExpandEnvironmentVariables(array2[j].Trim().Trim('"'));
				if (text.Length > 2 && Path.IsPathRooted(text))
				{
					yield return text;
				}
			}
		}
	}

	private string Tool(string file)
	{
		return (from d in ToolDirs().Distinct(StringComparer.OrdinalIgnoreCase)
			select Path.Combine(d, file)).FirstOrDefault(File.Exists);
	}

	private int Spawn(string exe, IEnumerable<string> args, Action<string, bool> read = null, int timeout = 0, CancellationToken cancel = default(CancellationToken))
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(exe, string.Join(" ", args.Select(DownloadRules.Arg)))
		{
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			StandardOutputEncoding = Encoding.UTF8,
			StandardErrorEncoding = Encoding.UTF8,
			WorkingDirectory = app
		};
		processStartInfo.EnvironmentVariables["PATH"] = string.Join(";", ToolDirs().Distinct(StringComparer.OrdinalIgnoreCase));
		Process p = new Process
		{
			StartInfo = processStartInfo
		};
		try
		{
			p.OutputDataReceived += delegate(object o, DataReceivedEventArgs e)
			{
				if (e.Data != null && read != null)
				{
					read(e.Data, arg2: false);
				}
			};
			p.ErrorDataReceived += delegate(object o, DataReceivedEventArgs e)
			{
				if (e.Data != null && read != null)
				{
					read(e.Data, arg2: true);
				}
			};
			cancel.ThrowIfCancellationRequested();
			p.Start();
			p.BeginOutputReadLine();
			p.BeginErrorReadLine();
			using (cancel.Register(delegate
			{
				Stop(p);
			}))
			{
				if (timeout > 0 && !p.WaitForExit(timeout))
				{
					Stop(p);
					return -1;
				}
				p.WaitForExit();
				cancel.ThrowIfCancellationRequested();
				return p.ExitCode;
			}
		}
		finally
		{
			if (p != null)
			{
				((IDisposable)p).Dispose();
			}
		}
	}

	private static void Stop(Process p)
	{
		try
		{
			if (!p.HasExited)
			{
				p.Kill();
			}
		}
		catch (InvalidOperationException)
		{
		}
		catch (Win32Exception)
		{
		}
	}

	private bool Installed(string exe)
	{
		try
		{
			string text = Tool(exe);
			return text != null && Spawn(text, new string[1] { (exe == "ffmpeg.exe") ? "-version" : "--version" }, null, 12000) == 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private async Task Install()
	{
		if (MessageBox.Show(this, "Instalar yt-dlp, FFmpeg e Deno pelo winget no seu perfil? É preciso estar conectado à internet.", "Dependências", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		CancelNaming();
        Busy(value: true);
        log.Clear();
		bool ready = false;
		try
		{
			await Task.Run(delegate
			{
				List<string> list = new List<string>();
				for (int i = 0; i < 3; i++)
				{
					string exe = components[i, 0];
					string text = components[i, 1];
					string label = components[i, 2];
					int done = i;
					Ui(delegate
					{
						SetProgress("Verificando " + label + " (" + (done + 1) + "/3)…");
					});
					if (Installed(exe))
					{
						Ui(delegate
						{
							Append(label + " já está instalado.");
						});
					}
					else
					{
						if (!File.Exists(Winget))
						{
							throw new InvalidOperationException("Winget não localizado. Instale o App Installer oficial e tente novamente.");
						}
						int num = Spawn(Winget, new string[12]
						{
							"install", "--id", text, "--exact", "--source", "winget", "--scope", "user", "--silent", "--accept-source-agreements",
							"--accept-package-agreements", "--disable-interactivity"
						}, delegate(string s, bool flag)
						{
							Ui(delegate
							{
								Append(s);
							});
						});
						if (!Installed(exe))
						{
							list.Add(label + " (winget: " + num + ")");
						}
						Ui(delegate
						{
							SetProgress("Dependências: " + (done + 1) + " de 3 verificadas", (done + 1) * 100 / 3);
						});
					}
				}
				if (list.Count > 0)
				{
					throw new InvalidOperationException("Não consegui confirmar: " + string.Join(", ", list) + ". Veja as mensagens do winget.");
				}
			});
			ready = true;
			SetProgress("Dependências prontas.", 100);
			Popup("Dependências prontas: yt-dlp, FFmpeg e Deno.", MessageBoxIcon.Asterisk);
		}
		catch (Exception e)
		{
			Error(e);
			Popup("A instalação não foi concluída. Veja os detalhes na janela principal.", MessageBoxIcon.Exclamation);
		}
		finally
		{
			Busy(value: false);
			if (ready && !string.IsNullOrWhiteSpace(links.Text))
			{
				NameLater(linksChanged: false);
			}
		}
	}

	private IEnumerable<string> Common()
	{
		List<string> list = new List<string> { "--ignore-config", "--encoding", "utf-8", "--socket-timeout", "20", "--retries", "3", "--no-colors", "--no-mark-watched", "--no-js-runtimes" };
		string text = Tool("deno.exe");
		string text2 = Tool("ffmpeg.exe");
		if (text != null)
		{
			list.AddRange(new string[2]
			{
				"--js-runtimes",
				"deno:" + text
			});
		}
		if (text2 != null)
		{
			list.AddRange(new string[2] { "--ffmpeg-location", text2 });
		}
		return list;
	}

	private string RequireTool(bool all)
	{
		string result = Tool("yt-dlp.exe") ?? throw new InvalidOperationException("yt-dlp não localizado. Clique em Instalar dependências.");
		if (all && (Tool("ffmpeg.exe") == null || Tool("deno.exe") == null))
		{
			throw new InvalidOperationException("FFmpeg ou Deno não localizado. Clique em Instalar dependências.");
		}
		return result;
	}

	private void PrepareRows(List<string> jobs)
	{
		if (shownJobs.SequenceEqual(jobs))
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		titles.EndEdit();
		foreach (DataGridViewRow item in (IEnumerable)titles.Rows)
		{
			dictionary[(string)item.Cells[0].Value] = Convert.ToString(item.Cells[1].Value);
		}
		titles.Rows.Clear();
		foreach (string job in jobs)
		{
			dictionary.TryGetValue(job, out var value);
			titles.Rows.Add(job, value ?? "");
		}
		shownJobs = jobs;
	}

	private void ApplyTitle(int m, int i, string proposed)
	{
		if (string.IsNullOrEmpty(proposed))
		{
			return;
		}
		if (m != 2)
		{
			if (!editingName)
			{
				SetName(proposed);
			}
			return;
		}
		DataGridViewCell dataGridViewCell = titles.Rows[i].Cells[1];
		if ((!titles.IsCurrentCellInEditMode || titles.CurrentCell != dataGridViewCell) && string.IsNullOrWhiteSpace(Convert.ToString(dataGridViewCell.Value)))
		{
			dataGridViewCell.Value = proposed;
		}
	}

	private async Task NameLinks()
	{
		if (busy)
		{
			return;
		}
		namingNeeded = false;
		int rawMode = mode.SelectedIndex;
        int m = DownloadRules.Kind(rawMode);
		List<string> jobs;
		try
		{
			jobs = DownloadRules.Links(links.Text, rawMode);
		}
		catch (ArgumentException ex)
		{
			SetProgress(ex.Message, 0);
			return;
		}
		if (m == 2)
        {
            PrepareRows(jobs);
        }
        if (DownloadRules.Other(rawMode))
        {
            for (int i=0; i < jobs.Count; i++) ApplyTitle(m, i, DownloadRules.DirectTitle(jobs[i]));
            SetProgress("Confira os nomes e os links diretos antes de baixar.", 0);
            return;
        }
		int[] pending = (from i in Enumerable.Range(0, jobs.Count)
			where m != 2 || string.IsNullOrWhiteSpace(Convert.ToString(titles.Rows[i].Cells[1].Value))
			select i).ToArray();
		if (pending.Length == 0 || (m != 2 && editingName))
		{
			SetProgress("Confira os nomes antes de baixar.", 0);
			return;
		}
		SetProgress("Nomeando arquivo automaticamente…");
		CancellationTokenSource c = new CancellationTokenSource();
		naming = c;
		CancellationToken cancel = c.Token;
		try
		{
			string yt = RequireTool(all: false);
			string[] args = Common().ToArray();
			string[] proposedNames = new string[jobs.Count];
			int found = 0;
			int finished = 0;
			await Task.Run(() => Parallel.ForEach(pending, new ParallelOptions
			{
				MaxDegreeOfParallelism = 2,
				CancellationToken = cancel
			}, delegate(int i)
			{
				string raw = null;
				int num3 = Spawn(yt, args.Concat(DownloadRules.Probe(m, jobs[i])), delegate(string line, bool err)
				{
					if (!err && raw == null && !string.IsNullOrWhiteSpace(line))
					{
						raw = line;
					}
				}, 30000, cancel);
				string proposed = ((num3 == 0) ? DownloadRules.FolderName(raw) : "");
				proposedNames[i] = proposed;
				int count = Interlocked.Increment(ref finished);
				if (proposed.Length > 0)
				{
					Interlocked.Increment(ref found);
				}
				Ui(delegate
				{
					if (naming == c && !busy)
					{
						ApplyTitle(m, i, proposed);
						if (m == 2 && count < pending.Length)
						{
							SetProgress("Nomeando arquivo automaticamente… " + count + "/" + pending.Length);
						}
					}
				});
			}));
			if (naming == c)
			{
				int[] array = pending;
				foreach (int num2 in array)
				{
					ApplyTitle(m, num2, proposedNames[num2]);
				}
				SetProgress((found == pending.Length) ? "Confira o nome antes de baixar." : "Não consegui buscar todos os nomes. Você pode preencher manualmente.", 0);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex3)
		{
			if (naming == c)
			{
				SetProgress("Não consegui buscar o nome automaticamente.", 0);
				Append(ex3.Message);
			}
		}
		finally
		{
			if (naming == c)
			{
				naming = null;
			}
			c.Dispose();
		}
	}

	private async Task Download()
	{
		if (busy)
		{
			return;
		}
		int rawMode = mode.SelectedIndex;
        int m = DownloadRules.Kind(rawMode);
		string baseDir = dest.Text.Trim();
		string text = name.Text.Trim();
		List<string> jobs;
		string folder;
		string[] fileNames;
		try
		{
			jobs = DownloadRules.Links(links.Text, rawMode);
			if ((m == 2 || text.Length == 0) && (naming != null || namingNeeded))
			{
				SetProgress("Nomeando arquivo automaticamente…");
				return;
			}
			if ((m != 1 || text.Length > 0) && !DownloadRules.SafeName(text))
			{
				throw new ArgumentException((m == 1) ? "Digite um nome de arquivo válido, sem barras." : "Digite um nome de pasta válido, sem barras.");
			}
			if (!Directory.Exists(baseDir))
			{
				throw new ArgumentException("Escolha um local existente para os arquivos.");
			}
			baseDir = Path.GetFullPath(baseDir);
			folder = ((m == 1) ? baseDir : Path.Combine(baseDir, text));
			if (folder.Length > 210)
			{
				throw new ArgumentException("O caminho está muito longo. Use um nome menor ou uma pasta mais próxima da raiz.");
			}
			if (m == 2)
			{
				PrepareRows(jobs);
				titles.EndEdit();
			}
			fileNames = DownloadRules.FileNames(jobs, rawMode, text, (m == 2) ? (from DataGridViewRow row in titles.Rows
				select Convert.ToString(row.Cells[1].Value)).ToArray() : null);
		}
		catch (Exception e)
		{
			Error(e);
			return;
		}
		if (MessageBox.Show(this, DownloadRules.AuthorizationNotice(rawMode),
            "Confirme a autorização de download", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK) return;
        CancelNaming();
        Busy(value: true);
        log.Clear();
		SetProgress("Verificando dependências…");
		try
		{
			string yt = await Task.Run(() => RequireTool(all: true));
			Directory.CreateDirectory(folder);
			if (m != 1 && (File.GetAttributes(folder) & FileAttributes.ReparsePoint) != 0)
			{
				throw new IOException("A subpasta é um atalho ou junção. Escolha outra pasta.");
			}
			finalDir = folder;
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(Settings));
				File.WriteAllText(Settings, baseDir, Encoding.UTF8);
			}
			catch (IOException)
			{
			}
			List<string> list = await Task.Run(delegate
			{
				List<string> list2 = new List<string>();
				int num = 0;
				string token = "DL_" + Guid.NewGuid().ToString("N") + "_";
				string[] first = Common().ToArray();
				foreach (string u in jobs)
				{
					int num2 = ++num;
					string head = ((m == 0) ? "Playlist" : $"Link {num2}/{jobs.Count}");
					Ui(delegate
					{
						SetProgress(head + " | preparando…");
						Append(head + "  " + u);
					});
					bool outputSeen = false;
                    string directOutput = null;
					int exit = Spawn(yt, first.Concat(DownloadRules.Options(rawMode, folder, token, u, fileNames[num2 - 1])), delegate(string line, bool err)
					{
						if (!line.StartsWith(token, StringComparison.Ordinal))
						{
							if (!string.IsNullOrWhiteSpace(line))
							{
								Ui(delegate
								{
									Append(line);
								});
							}
						}
						else
						{
							string text2 = line.Substring(token.Length);
							if (!err && text2.StartsWith("OK|", StringComparison.Ordinal))
							{
								outputSeen = true;
                                directOutput = text2.Substring(3);
							}
							else if (text2 == "POST")
							{
								Ui(delegate
								{
									SetProgress(head + " | juntando áudio e vídeo…");
								});
							}
							else
							{
								string[] array = text2.Split('|');
								int pct;
								bool hasPct = DownloadRules.Percent(text2, out pct);
								string text3 = head;
								if (m == 0 && array.Length == 3 && int.TryParse(array[1], out var result) && int.TryParse(array[2], out var result2) && result > 0 && result2 >= result)
								{
									text3 = "Playlist | vídeo " + result + "/" + result2;
								}
								string caption = text3 + " | " + (hasPct ? (pct + "% do arquivo") : "baixando…");
								Ui(delegate
								{
									SetProgress(caption, hasPct ? pct : (-1));
								});
							}
						}
					});
                    if (exit == 0 && outputSeen && DownloadRules.Other(rawMode))
                    {
                        outputSeen = VerifyDirectVideo(folder, directOutput);
                        if (!outputSeen) Ui(delegate { Append(head + " | Arquivo existente ou baixado não pôde ser validado. Nenhum arquivo foi apagado."); });
                    }
                    if (exit != 0 || !outputSeen)
                    {
						list2.Add(u);
					}
				}
				return list2;
			});
			if (list.Count > 0)
			{
				SetProgress("Concluído com pendências: " + list.Count + " link(s).", 0);
				Append("Links a repetir:");
				foreach (string item in list)
				{
					Append(item);
				}
				Popup("Finalizado com pendências em " + list.Count + " link(s). Confira o registro.", MessageBoxIcon.Exclamation);
			}
			else
			{
				SetProgress("Downloads concluídos.", 100);
				Append("Local do arquivo: " + folder);
				Popup("Downloads concluídos.\n\nLocal do arquivo:\n" + folder, MessageBoxIcon.Asterisk);
			}
		}
		catch (Exception e2)
		{
			Error(e2);
			Popup("O download não foi concluído. Veja os detalhes na janela principal.", MessageBoxIcon.Exclamation);
		}
		finally
		{
			Busy(value: false);
		}
	}

    // A preexisting file is not necessarily a usable video. Check the first
    // video frame without altering it or overwriting the user's files.
    private bool VerifyDirectVideo(string folder, string path)
    {
        try {
            if (string.IsNullOrWhiteSpace(path)) return false;
            var full = Path.GetFullPath(path);
            var root = Path.GetFullPath(folder).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            if (!full.StartsWith(root, StringComparison.OrdinalIgnoreCase) || !File.Exists(full) ||
                (File.GetAttributes(full) & FileAttributes.ReparsePoint) != 0) return false;
            var ff = Tool("ffmpeg.exe");
            return ff != null && Spawn(ff, DownloadRules.VerifyVideoArgs(full), null, 30000) == 0;
        } catch (IOException) {return false;} catch (UnauthorizedAccessException) {return false;}
          catch (ArgumentException) {return false;} catch (Win32Exception) {return false;}
    }

	[STAThread]
	private static void Main()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.Run(new MainForm());
	}
}
