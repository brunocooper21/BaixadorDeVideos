using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public static class DownloadRules
{
	private static readonly Regex Reserved = new Regex("\\A(CON|PRN|AUX|NUL|COM[1-9¹²³]|LPT[1-9¹²³]|CONIN\\$|CONOUT\\$)\\s*([.]|\\z)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

	private static readonly Regex Bad = new Regex("[\\\\/:*?\"<>|\\x00-\\x1f]");

	public static string Arg(string s)
	{
		StringBuilder stringBuilder = new StringBuilder("\"");
		int num = 0;
		foreach (char c in s)
		{
			switch (c)
			{
			case '\\':
				num++;
				continue;
			case '"':
				stringBuilder.Append('\\', num * 2 + 1);
				break;
			default:
				stringBuilder.Append('\\', num);
				break;
			}
			stringBuilder.Append(c);
			num = 0;
		}
		stringBuilder.Append('\\', num * 2);
		return stringBuilder.Append('"').ToString();
	}

	private static string Param(Uri u, string key)
	{
		string[] array = u.Query.TrimStart('?').Split('&');
		foreach (string text in array)
		{
			int num = text.IndexOf('=');
			if (num > 0 && text.Substring(0, num) == key)
			{
				return Uri.UnescapeDataString(text.Substring(num + 1));
			}
		}
		return "";
	}

	public static string AuthorizationNotice(int mode)
    {
        const string common = "Baixe somente conteúdo próprio ou cuja licença ou autorização permita o download, respeitando os termos da plataforma. Acesso público não é autorização de download. Não use conteúdo privado, pago ou protegido, nem contorne mecanismos de acesso.";
        return (Other(mode) ? common : common + "\n\nNo YouTube, o download precisa ser permitido pelo serviço ou autorizado por escrito pela plataforma e, quando aplicável, pelos titulares, salvo permissões legais aplicáveis.") + "\n\nAo clicar em OK, você confirma que tem autorização para todos os vídeos selecionados.";
    }
    public static int Kind(int mode) { return mode == 3 ? 1 : mode == 4 ? 2 : mode; }
    public static bool Other(int mode) { return mode == 3 || mode == 4; }
    public static string Canonical(string input, int mode)
	{
		if (input.Length > 4096 || !Uri.TryCreate(input, UriKind.Absolute, out var result) || (result.Scheme != "https" && result.Scheme != "http") || result.UserInfo.Length != 0)
		{
			return null;
		}
		if (Other(mode))
        {
            // This mode accepts direct, publicly offered files, not arbitrary
            // streaming pages, private tokens, embedded passwords or manifests.
            if (result.Query.Length != 0 || result.Fragment.Length != 0)
                return null;
            string ext = System.IO.Path.GetExtension(result.AbsolutePath).ToLowerInvariant();
            if (!new[] { ".mp4", ".webm", ".m4v", ".mov", ".mkv", ".avi" }.Contains(ext))
                return null;
            return result.AbsoluteUri;
        }
        if (!result.IsDefaultPort) return null;
        string text = result.IdnHost.ToLowerInvariant();
		bool flag = text == "youtu.be" || text == "www.youtu.be";
		if (!flag && text != "youtube.com" && text != "www.youtube.com" && text != "m.youtube.com" && text != "music.youtube.com" && text != "youtube-nocookie.com" && text != "www.youtube-nocookie.com")
		{
			return null;
		}
		if (mode == 0)
		{
			string text2 = Param(result, "list");
			if (!Regex.IsMatch(text2, "\\A[A-Za-z0-9_-]{2,120}\\z"))
			{
				return null;
			}
			return "https://www.youtube.com/playlist?list=" + text2;
		}
		string[] array = result.AbsolutePath.Trim('/').Split('/');
		string text3 = ((flag && array.Length == 1) ? array[0] : ((result.AbsolutePath == "/watch") ? Param(result, "v") : ((array.Length == 2 && new string[4] { "shorts", "live", "embed", "v" }.Contains(array[0])) ? array[1] : "")));
		if (!Regex.IsMatch(text3, "\\A[A-Za-z0-9_-]{11}\\z"))
		{
			return null;
		}
		return "https://www.youtube.com/watch?v=" + text3;
	}

	public static List<string> Links(string input, int mode)
	{
		string[] array = (from x in Regex.Split(input.Trim(), "\\s+")
			where x.Length > 0
			select x).ToArray();
		if (array.Length == 0)
		{
			throw new ArgumentException("Cole pelo menos um link.");
		}
		if (Kind(mode) != 2 && array.Length != 1)
		{
			throw new ArgumentException("Esta opção aceita apenas um link.");
		}
		if (array.Length > 500)
		{
			throw new ArgumentException("Use até 500 links por lote.");
		}
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		for (int num = 0; num < array.Length; num++)
		{
			string text = Canonical(array[num], mode);
			if (text == null)
			{
				throw new ArgumentException("Link " + (num + 1) + (Other(mode) ? " inválido: use o endereço público direto do arquivo de vídeo, sem tokens." : " inválido para o modo selecionado."));
			}
			if (hashSet.Add(text))
			{
				list.Add(text);
			}
		}
		return list;
	}

	public static bool SafeName(string s)
	{
		if (s.Length > 0 && s.Length <= 100 && s != "." && s != ".." && !s.EndsWith(".") && !s.EndsWith(" ") && !Reserved.IsMatch(s))
		{
			return !Bad.IsMatch(s);
		}
		return false;
	}

	public static string FolderName(string title)
	{
		if (string.IsNullOrWhiteSpace(title) || title == "NA")
		{
			return "";
		}
		string text = Bad.Replace(title, "-").Trim().TrimEnd('.', ' ');
		if (text.Length > 100)
		{
			int length = (char.IsHighSurrogate(text[99]) ? 99 : 100);
			text = text.Substring(0, length).TrimEnd('.', ' ');
		}
		if (Reserved.IsMatch(text))
		{
			text = "_" + text;
		}
		if (text.Length > 100)
		{
			text = text.Substring(0, 100).TrimEnd('.', ' ');
		}
		if (!SafeName(text))
		{
			return "";
		}
		return text;
	}

	public static string[] Probe(int mode, string url)
	{
		List<string> list = new List<string> { "--simulate", "--no-progress", "--no-warnings" };
		if (mode == 0)
		{
			list.AddRange(new string[6] { "--yes-playlist", "--flat-playlist", "--playlist-items", "1", "--print", "playlist:%(title)s" });
		}
		else
		{
			list.AddRange(new string[4] { "--no-playlist", "--ignore-no-formats-error", "--print", "%(title)s" });
		}
		list.Add("--");
		list.Add(url);
		return list.ToArray();
	}

	public static string[] FileNames(List<string> jobs, int mode, string title, string[] names)
	{
		switch (Kind(mode))
		{
		case 1:
			return new string[1] { title };
		case 0:
			return new string[jobs.Count];
		default:
		{
			string[] array = new string[jobs.Count];
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			for (int i = 0; i < array.Length; i++)
			{
				string text = (names[i] ?? "").Trim();
				if (text.Length == 0 && Other(mode)) text = DirectTitle(jobs[i]);
                if (text.Length == 0 && Other(mode)) text = "Video " + (i + 1);
                if (text.Length == 0)
				{
					continue;
				}
				if (!SafeName(text))
				{
					throw new ArgumentException("Nome inválido no vídeo " + (i + 1) + ".");
				}
				if (!hashSet.Add(text))
				{
					string text2 = Other(mode) ? " [" + (i + 1) + "]" : " [" + jobs[i].Substring(jobs[i].Length - 11) + "]";
					string text3 = text.Substring(0, Math.Min(100 - text2.Length, text.Length));
					if (char.IsHighSurrogate(text3[text3.Length - 1]))
					{
						text3 = text3.Substring(0, text3.Length - 1);
					}
					text = text3.TrimEnd() + text2;
					if (!hashSet.Add(text))
					{
						throw new ArgumentException("Escolha nomes diferentes para os vídeos do lote.");
					}
				}
				array[i] = text;
			}
			return array;
		}
		}
	}

	public static string[] Options(int mode, string folder, string token, string url, string title = null)
    {
        if (Other(mode))
        {
            if (Canonical(url, mode) == null) throw new ArgumentException("Link direto inválido.");
            string basename = string.IsNullOrWhiteSpace(title) ? DirectTitle(url) : title;
            if (!SafeName(basename)) basename = "Video";
            return new[] { "--use-extractors", "generic", "--no-playlist", "--newline", "--progress", "--progress-delta", "0.35",
                "--progress-template", "download:" + token + "%(progress._percent_str)s|%(info.playlist_index)s|%(info.n_entries)s",
                "--print", "after_move:" + token + "OK|%(filepath)s", "--no-quiet", "--no-simulate",
                "-P", folder, "-f", "best", "--continue", "--no-overwrites", "--windows-filenames",
                "--trim-filenames", "130", "-o", basename.Replace("%","%%") + ".%(ext)s", "--", url };
        }
		string[] obj = new string[30]
		{
			"--newline",
			"--progress",
			"--progress-delta",
			"0.35",
			"--progress-template",
			"download:" + token + "%(progress._percent_str)s|%(info.playlist_index)s|%(info.n_entries)s",
			"--progress-template",
			"postprocess:" + token + "POST",
			"--print",
			"after_move:" + token + "OK|%(filepath)s",
			"--no-quiet",
			"--no-simulate",
			"-P",
			folder,
			"-f",
			"bv*[height<=1080]+ba/b[height<=1080]",
			"--merge-output-format",
			"mp4",
			"--remux-video",
			"mp4",
			"--continue",
			"--no-overwrites",
			"--windows-filenames",
			"--trim-filenames",
			"130",
			(mode == 0) ? "--yes-playlist" : "--no-playlist",
			"-o",
			null,
			null,
			null
		};
		object obj2;
		if (mode != 0)
		{
			if (!string.IsNullOrEmpty(title))
			{
				if (!SafeName(title))
				{
					throw new ArgumentException("Nome de arquivo inválido.");
				}
				obj2 = title.Replace("%", "%%") + ".%(ext)s";
			}
			else
			{
				obj2 = "%(title)s [%(id)s].%(ext)s";
			}
		}
		else
		{
			obj2 = "%(playlist_index)03d - %(title)s.%(ext)s";
		}
		obj[27] = (string)obj2;
		obj[28] = "--";
		obj[29] = url;
		return obj;
	}

	public static string DirectTitle(string url)
    {
        var uri = new Uri(url);
        return FolderName(System.IO.Path.GetFileNameWithoutExtension(Uri.UnescapeDataString(uri.AbsolutePath)));
    }
    public static string[] VerifyVideoArgs(string path)
    {
        return new[] {"-nostdin","-v","error","-xerror","-protocol_whitelist","file,pipe",
            "-i",path,"-map","0:v:0","-frames:v","1","-abort_on","empty_output","-f","null","-"};
    }
    public static bool Percent(string line, out int value)
	{
		value = 0;
		if (!double.TryParse(line.Split('|')[0].Trim().TrimEnd('%').Trim(), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var result) || result < 0.0 || result > 100.0)
		{
			return false;
		}
		value = (int)result;
		return true;
	}
}
