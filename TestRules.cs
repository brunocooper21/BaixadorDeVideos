using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
public static class TestRules
{
    static void Check(bool x) { if(!x) throw new Exception("Falha de validação"); }
    public static void Main(string[] args)
    {
        if(args.Length == 0) {
            Check(DownloadRules.Canonical("https://youtu.be/abcdefghijk",1)=="https://www.youtube.com/watch?v=abcdefghijk");
            Check(DownloadRules.Canonical("https://www.youtube.com/watch?v=abcdefghijk&list=PLtest",0)=="https://www.youtube.com/playlist?list=PLtest");
            Check(DownloadRules.Canonical("https://example.org/watch",3)==null);
            Check(DownloadRules.Canonical("https://example.org/movie.mp4?token=abc",3)==null);
            Check(DownloadRules.Canonical("https://user:password@example.org/movie.mp4",3)==null);
            Check(DownloadRules.Canonical("file:///C:/movie.mp4",3)==null);
            Check(DownloadRules.Canonical("https://example.org/movie.m3u8",3)==null);
            Check(DownloadRules.Links("https://example.org/a.mp4 https://example.org/b.webm https://example.org/a.mp4",4).Count==2);
            Check(DownloadRules.DirectTitle("https://example.org/Ol%C3%A1.mp4")=="Olá");
            var jobs=DownloadRules.Links("https://example.org/a.mp4 https://example.org/b.mp4",4);
            var names=DownloadRules.FileNames(jobs,4,"album",new[]{"igual","igual"});
            Check(names[0]=="igual" && names[1]=="igual [2]");
            Check(DownloadRules.Options(1,"out","T","https://www.youtube.com/watch?v=abcdefghijk","a").Contains("--remux-video"));
            for(int checkMode=0;checkMode<=4;checkMode++){
                var notice=DownloadRules.AuthorizationNotice(checkMode);
                Check(notice.Contains("Acesso público não é autorização") && notice.Contains("todos os vídeos selecionados"));
                Check(notice.Contains("YouTube") == !DownloadRules.Other(checkMode));
            }
            Console.WriteLine("Regras de validação e avisos dos cinco modos aprovados.");return;
        }
        if(args[0]=="verify") {Console.WriteLine(JsonSerializer.Serialize(DownloadRules.VerifyVideoArgs(args[1])));return;}
        int mode=int.Parse(args[0]);
        string dest=args[1];
        var urls=DownloadRules.Links(string.Join("\n",args.Skip(2)),mode);
        var names2=DownloadRules.FileNames(urls,mode,"",urls.Select(DownloadRules.DirectTitle).ToArray());
        var opts=urls.Select((u,i)=>DownloadRules.Options(mode,dest,"TEST_",u,names2[i])).ToArray();
        Console.WriteLine(JsonSerializer.Serialize(opts));
    }
}
