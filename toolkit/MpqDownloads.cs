using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

internal sealed class MpqDownloadAsset {
    internal MpqCatalogEntry Entry {get;private set;}
    internal string Variant {get;private set;}
    internal string Url {get;private set;}
    internal long Length {get;private set;}
    internal string Revision {get;private set;}
    internal string Sha256 {get;private set;}

    internal MpqDownloadAsset(MpqCatalogEntry entry,string variant,string url,long length,string revision,string sha256=null) {
        Entry=entry;
        Variant=variant;
        Url=url;
        Length=length;
        Revision=revision.Trim('"');
        Sha256=sha256;
    }
}

internal static class MpqDownloads {
    private const string ReforgedHost="pub-0f05631d243e4046993fc02ca7be9542.r2.dev";

    internal static string Download(MpqDownloadAsset asset,string destination,Action<long,long> progress) {
        if(asset.Length<=0)throw new IOException("The catalog archive has an invalid size.");
        string digest=asset.Sha256==null?DownloadReforged(asset,destination,progress):DownloadPinned(asset,destination,progress);
        if(!MpqPatches.HasHeader(destination))throw new IOException("The downloaded file is not an MPQ archive.");
        return digest;
    }

    private static string DownloadPinned(MpqDownloadAsset asset,string destination,Action<long,long> progress) {
        byte[] bytes=ToolkitPackages.Download(asset.Url,checked((int)asset.Length),repositoryServer:new Uri(asset.Url),
            progress:(done,total)=>{if(progress!=null)progress(done,asset.Length);});
        string digest=ToolkitPackages.Hash(bytes);
        if(bytes.LongLength!=asset.Length||!String.Equals(digest,asset.Sha256,StringComparison.OrdinalIgnoreCase))
            throw new IOException("The downloaded archive does not match the published checksum. No patch was installed.");
        using(var output=new FileStream(destination,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            output.Write(bytes,0,bytes.Length);
        return digest;
    }

    private static string DownloadReforged(MpqDownloadAsset asset,string destination,Action<long,long> progress) {
        Uri uri;
        if(asset.Entry.Group!="reforged"||!Uri.TryCreate(asset.Url,UriKind.Absolute,out uri)||
            uri.Scheme!="https"||uri.Host!=ReforgedHost||!uri.IsDefaultPort||uri.UserInfo.Length!=0||
            uri.Query.Length!=0||uri.Fragment.Length!=0||
            !Regex.IsMatch(uri.AbsolutePath,@"\A/patches/(?:extras/)?patch-[A-Z]\.mpq\z")||
            !asset.Entry.DownloadLinks.Any(link=>link.Name==asset.Variant&&link.Url==asset.Url)||
            !Regex.IsMatch(asset.Revision,@"\A[0-9a-f]{32}(?:-[1-9][0-9]*)?\z"))
            throw new IOException("The Project Reforged download does not match the catalog.");
        string etag="\""+asset.Revision+"\"";
        var request=(HttpWebRequest)WebRequest.Create(uri);
        request.UserAgent="Twilight-Hammer-Launcher/"+ToolkitPackages.Version;
        request.AllowAutoRedirect=false;
        request.Timeout=20000;
        request.ReadWriteTimeout=20000;
        request.Headers[HttpRequestHeader.IfMatch]=etag;
        using(var response=(HttpWebResponse)request.GetResponse()) {
            if(response.StatusCode!=HttpStatusCode.OK||response.Headers[HttpResponseHeader.ETag]!=etag)
                throw new IOException("The hosted Project Reforged archive has changed. No patch was installed.");
            if(response.ContentLength>=0&&response.ContentLength!=asset.Length)
                throw new IOException("The hosted Project Reforged archive has an unexpected size. No patch was installed.");
            using(var input=response.GetResponseStream())
            using(var output=new FileStream(destination,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            using(var sha=SHA256.Create()) {
                byte[] buffer=new byte[1024*1024];
                long done=0;
                int count;
                while((count=input.Read(buffer,0,buffer.Length))>0) {
                    if(count>asset.Length-done)throw new IOException("The download exceeds the catalog archive size.");
                    output.Write(buffer,0,count);
                    sha.TransformBlock(buffer,0,count,buffer,0);
                    done+=count;
                    if(progress!=null)progress(done,asset.Length);
                }
                if(done!=asset.Length)throw new IOException("The Project Reforged download is incomplete.");
                sha.TransformFinalBlock(buffer,0,0);
                return BitConverter.ToString(sha.Hash).Replace("-","").ToLowerInvariant();
            }
        }
    }
}
