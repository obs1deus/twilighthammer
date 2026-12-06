using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

internal sealed class MpqCatalogEntry {
    internal readonly string Id, Name, Description, Group, Slot, SourceUrl, AssetUrl, Sha256;
    internal readonly int Length;
    internal MpqCatalogLink[] DownloadLinks=new MpqCatalogLink[0];

    internal MpqCatalogEntry(string id,string name,string description,string group,char slot,string sourceUrl,
        string assetUrl=null,int length=0,string sha256=null) {
        Id=id;Name=name;Description=description;Group=group;Slot="patch-"+slot+".mpq";SourceUrl=sourceUrl;
        AssetUrl=assetUrl;Length=length;Sha256=sha256;
    }
}

internal sealed class MpqCatalogLink {
    public string Name {get;private set;}
    internal readonly string Url, Revision;
    internal readonly long Length;

    internal MpqCatalogLink(string name,string url,long length,string revision) {
        Name=name;Url=url;Length=length;Revision=revision;
    }
}

internal static class MpqDiscovery {
    private const string ReforgedSource="https://projectreforged.github.io/vanilla/downloads/";
    private const string ReforgedLegacySource="https://discord.gg/jnvkayMbqJ";
    private const string ReforgedAssets="https://pub-0f05631d243e4046993fc02ca7be9542.r2.dev/patches/";
    private const string VisualSource="https://github.com/RetroCro/TurtleWoW-Mods/blob/main/README.md";
    private const string RaidVisualsSource="https://octowow.st/git/Rook/RaidVisuals-OctoWoW";
    private const string DriveDownload="https://drive.usercontent.google.com/download?export=download&id=";
    private const string ReceiptFolder=".twilight-toolkit/mpq-catalog/";
    internal const string EnvironmentId="reforged-environment";
    private static readonly string[] EnvironmentMembers={"reforged-b","reforged-d","reforged-e"};
    private static readonly Dictionary<string,long[]> ReforgedLengths=new Dictionary<string,long[]> {
        {"reforged-a",new long[]{1748152913}}, {"reforged-b",new long[]{1608961816}}, {"reforged-c",new long[]{2083036611}},
        {"reforged-d",new long[]{1648472586}}, {"reforged-e",new long[]{719685533}}, {"reforged-g",new long[]{774538222}},
        {"reforged-i",new long[]{162091469}}, {"reforged-l",new long[]{37330631,53272447}}, {"reforged-m",new long[]{438564005}},
        {"reforged-n",new long[]{201362}}, {"reforged-p",new long[]{7272085}}, {"reforged-s",new long[]{262721653}},
        {"reforged-t",new long[]{499342621,541957195}}, {"reforged-u",new long[]{1662548731}}
    };
    private static readonly MpqCatalogEntry[] Entries={
        Reforged('A',"Player Characters & NPCs","Use the legacy Turtle WoW module from #legacy-patches. Custom OctoWoW models may be affected.","68893aa3d69605370ddf4a46f1836b96-167"),
        Reforged('B',"Buildings","Updates buildings and architecture. Use with Doodads and Environment.","3013d1841d82803878b28b2c30a5a0d3-154"),
        Reforged('C',"Creatures","Imports Patch C as Patch V to load after OctoWoW raid visuals. If you get Error #132, switch this pack off.","47a3a30ea2bea10b44a488b6746ad821-199"),
        Reforged('D',"Doodads","Updates world props and their textures. Use with Buildings and Environment.","d25873e32fafc8c4a8889f3c4f3dcc58-158"),
        Reforged('E',"Environment","Updates terrain and includes Fog Pushback. Use with Buildings and Doodads.","3321b2d8f1564772afc50366d1b63c1a-69"),
        Reforged('G',"Gear & Weapons","Updates equipment and weapon models.","8e9d67cd7e02d8e48166331b76d6d71e-74"),
        Reforged('I',"Interface","Legacy Turtle WoW interface, login artwork, and selection circles. Switch off to restore the OctoWoW login artwork.","d6c3e566db817f196f8a33e2436d81ae-16"),
        Reforged('L',"Character Models (Optional)","Optional female character models. Choose one Patch L variant and enable Player Characters & NPCs.",
            "0dddd92f7c9d1566d949ecca3650c451","aafd9c51f825978bb74c6712c11cf8ff"),
        Reforged('M',"Maps & Loading Screens","Use the legacy Turtle WoW module from #legacy-patches. OctoWoW-specific map changes may be affected.","e0bc997d3d8ba76816df7f9070898c35-42"),
        Reforged('N',"Darker Nights","Reduces nighttime lighting.","2351937a71949f4bc7636f4fa810ebeb"),
        Reforged('P',"Spell Particle Effects","Updates spell particles and effects.","4992cf0e8404333db2ebf41550d2e57c"),
        Reforged('S',"Sounds & Music","Updates sound effects and music.","d3ea48cc03ddec087e551b838766ffe3-26"),
        Reforged('T',"HD Character Textures","Choose standard or Ultra Base. Enable the Characters and Gear packs. Ultra HD needs Ultra Base.",
            "73d9540b2feb0b98b1b7458d53b3d5c8-48","5384ef04052958ef7da915be9c271043-52"),
        Reforged('U',"Ultra HD Textures","Requires the Characters and Gear packs and the Ultra Base variant of HD Character Textures.","dd4f011c8bd8b05130d4d83db1f26730-159"),
        new MpqCatalogEntry("pretty-night-sky","Pretty Night Sky","Adds a star-filled night sky.","visual",'Z',VisualSource,
            DriveDownload+"1qu99ZS-SQFfTtYodBmZWYiHmxL8QtUY4",1390151,"b72e5837139772dff5e436c6a6375910fcb5c34ae5742512968463425c4520dd"),
        new MpqCatalogEntry("epoch-water","Epoch Water","Updates water textures and reflections.","visual",'W',VisualSource,
            DriveDownload+"1xRx9OrznbgbE1uBae3H3OGke9UoXtzmU",20411526,"30a969c185cc082a0eb158a7901de889af815426c1e5baec373649688b3151aa"),
        new MpqCatalogEntry("fog-pushback","Fog Pushback","Pushes distant fog back. Reforged Environment already includes this effect.","visual",'Y',VisualSource,
            DriveDownload+"14aHvyfr_ACL-UURbNa_fXRPcfQZoIw8n",51281,"c59b87f7e9425ee890e2b869ea0d26cde84a68e3ee1004e18bb6a29b294c3e0d"),
        new MpqCatalogEntry("pink-herbs","Pink Herbs","Turns many herb models bright pink so they are easier to spot.","visual",'H',"https://github.com/seacrabsam/patch-herb",
            "https://raw.githubusercontent.com/seacrabsam/patch-herb/main/patch-H.mpq",575628,"45b6b6795465a93104de213e0a36e1290b005a852cd6d03a8d21103efaefa0a7")
    };

    private static MpqCatalogEntry Reforged(char slot,string name,string description,string mainRevision,string alternateRevision=null) {
        string source="AIM".IndexOf(slot)>=0?ReforgedLegacySource:ReforgedSource;
        string archive="patch-"+slot+".mpq";
        string normal=ReforgedAssets+archive,alternate=ReforgedAssets+"extras/"+archive;
        var entry=new MpqCatalogEntry("reforged-"+Char.ToLowerInvariant(slot),name,description,"reforged",slot=='C'?'V':slot,source);
        var lengths=ReforgedLengths[entry.Id];
        switch(slot) {
            case 'L': entry.DownloadLinks=new[]{new MpqCatalogLink("regular",normal,lengths[0],mainRevision),
                new MpqCatalogLink("lessThicc",alternate,lengths[1],alternateRevision)};break;
            case 'T': entry.DownloadLinks=new[]{new MpqCatalogLink("standard",alternate,lengths[1],alternateRevision),
                new MpqCatalogLink("ultraBase",normal,lengths[0],mainRevision)};break;
            default: entry.DownloadLinks=new[]{new MpqCatalogLink("download",normal,lengths[0],mainRevision)};break;
        }
        return entry;
    }

    internal static MpqCatalogEntry Find(string id) {
        var entry=Entries.FirstOrDefault(item=>item.Id==id);
        if(entry==null)throw new IOException("This mod is no longer listed in Discover.");
        return entry;
    }

    internal static bool IsSourceLink(string url) {
        return url==RaidVisualsSource||Entries.Any(entry=>entry.SourceUrl==url);
    }

    internal static MpqDownloadAsset ResolveDownload(string id,string variant) {
        var asset=FindDownload(Find(id),String.IsNullOrEmpty(variant)?"download":variant);
        if(asset==null)throw new IOException("Choose one of the listed downloads for this mod.");
        return asset;
    }

    private static MpqDownloadAsset FindDownload(MpqCatalogEntry entry,string variant) {
        var link=entry.DownloadLinks.FirstOrDefault(item=>item.Name==variant);
        if(link!=null)return new MpqDownloadAsset(entry,variant,link.Url,link.Length,link.Revision);
        if(variant=="download"&&entry.AssetUrl!=null)
            return new MpqDownloadAsset(entry,variant,entry.AssetUrl,entry.Length,entry.Sha256,entry.Sha256);
        return null;
    }

    private sealed class InstalledReceipt {
        internal string Variant, Revision, Sha256;
    }

    private static bool HasUpdate(InstalledReceipt receipt,MpqDownloadAsset available) {
        return receipt!=null&&receipt.Revision!=null&&available!=null&&available.Variant==receipt.Variant&&available.Revision!=receipt.Revision;
    }

    private static string ShortRevision(string revision) {
        return revision==null?null:revision.Substring(0,Math.Min(8,revision.Length));
    }

    internal static object[] List(string game,MpqPatchState[] files) {
        var entries=Entries.Select(entry=>{
            bool existing;
            InstalledReceipt receipt;
            var file=InstalledArchive(game,entry,files,out existing,out receipt);
            var occupied=file==null?OccupiedArchive(entry,files):null;
            var available=receipt==null?null:FindDownload(entry,receipt.Variant);
            bool update=HasUpdate(receipt,available);
            return (object)new{entry.Id,entry.Name,entry.Description,entry.Group,entry.SourceUrl,entry.DownloadLinks,
                Slot=file==null?entry.Slot:file.Name,Installed=file!=null,Enabled=file!=null&&file.Enabled,Existing=existing,
                Blocked=occupied!=null,OccupiedSlot=occupied==null?null:occupied.Name,OccupiedEnabled=occupied!=null&&occupied.Enabled,
                Downloadable=entry.AssetUrl!=null,Version=ShortRevision(receipt==null?null:receipt.Revision),
                InstalledVariant=receipt==null?null:receipt.Variant,UpdateAvailable=update,
                AvailableVersion=update?ShortRevision(available.Revision):null};
        });
        var raid=files.FirstOrDefault(file=>file.Name.Equals(MpqPatches.RaidVisualsName,StringComparison.OrdinalIgnoreCase));
        if(raid==null)return entries.ToArray();
        return entries.Concat(new object[]{new{
            Id="rook-raidvisuals",Name="Rook's RaidVisuals",Description="Changes spell effects and sounds to make raid mechanics easier to see.",
            Group="visual",Slot=raid.Name,SourceUrl=RaidVisualsSource,DownloadLinks=new MpqCatalogLink[0],
            Installed=true,Enabled=raid.Enabled,Existing=false,Blocked=false,OccupiedSlot=(string)null,OccupiedEnabled=false,Downloadable=false,
            Version=(string)null,InstalledVariant=(string)null,UpdateAvailable=false,AvailableVersion=(string)null
        }}).ToArray();
    }

    private static MpqPatchState OccupiedArchive(MpqCatalogEntry entry,MpqPatchState[] files) {
        return files.FirstOrDefault(file=>file.Name.Equals(entry.Slot,StringComparison.OrdinalIgnoreCase))??
            (entry.Id=="reforged-c"?files.FirstOrDefault(file=>file.Name.Equals("patch-C.mpq",StringComparison.OrdinalIgnoreCase)):null);
    }

    private static MpqPatchState InstalledArchive(string game,MpqCatalogEntry entry,MpqPatchState[] files,out bool existing,out InstalledReceipt receipt) {
        var primary=files.FirstOrDefault(file=>file.Name.Equals(entry.Slot,StringComparison.OrdinalIgnoreCase));
        existing=false;
        receipt=primary==null?null:ReadReceipt(game,entry,primary);
        if(receipt!=null)return primary;
        string legacy=entry.Id=="reforged-c"?"patch-C.mpq":entry.Id=="pink-herbs"?"patch-V.mpq":null;
        var candidates=files.Where(file=>file==primary||file.Name.Equals(legacy,StringComparison.OrdinalIgnoreCase));
        var found=candidates.FirstOrDefault(file=>MatchesPublishedArchive(game,entry,file));
        existing=found!=null;
        return found;
    }

    private static bool MatchesPublishedArchive(string game,MpqCatalogEntry entry,MpqPatchState state) {
        string path=ArchivePath(game,state);
        try {
            ToolkitInstall.CheckForLinks(game,path);
            long length=new FileInfo(path).Length;
            long[] lengths;
            bool known=ReforgedLengths.TryGetValue(entry.Id,out lengths)?lengths.Contains(length):length==entry.Length;
            return known&&MpqPatches.HasHeader(path);
        } catch(IOException) {return false;}
        catch(UnauthorizedAccessException) {return false;}
    }

    internal static void CheckDownload(string game,MpqDownloadAsset asset) {
        MpqPatchState state;
        CheckDownloadTarget(game,asset,out state);
    }

    internal static long DownloadBackupBytes(string game,MpqDownloadAsset asset) {
        MpqPatchState state;
        CheckDownloadTarget(game,asset,out state);
        return state==null?0:new FileInfo(ArchivePath(game,state)).Length;
    }

    private static InstalledReceipt CheckDownloadTarget(string game,MpqDownloadAsset asset,out MpqPatchState state) {
        var entry=asset.Entry;
        var files=MpqPatches.List(game);
        state=files.FirstOrDefault(file=>file.Name.Equals(entry.Slot,StringComparison.OrdinalIgnoreCase));
        if(state==null) {
            // Legacy archive locations can occupy a logical slot without using the current filename.
            if(OccupiedArchive(entry,files)!=null)throw new IOException("This mod already has an archive in Data.");
            MpqPatches.CheckCatalogSlot(game,entry);
            return null;
        }
        var receipt=ReadReceipt(game,entry,state);
        if(receipt==null||receipt.Variant!=asset.Variant)
            throw new IOException(entry.Slot+" is already in use. Manage the existing file in Mods before downloading this version.");
        if(!HasUpdate(receipt,asset))throw new IOException("The catalog revision is already installed.");
        MpqPatches.CheckCatalogSlot(game,entry,state.Enabled);
        return receipt;
    }

    internal static MpqImport PlanDownload(string game,MpqDownloadAsset asset,string file,string sha256) {
        MpqPatchState state;
        var previous=CheckDownloadTarget(game,asset,out state);
        string source=MpqPatches.CatalogSource(asset.Entry,file);
        if(!ValidSha256(sha256)||new FileInfo(source).Length!=asset.Length||asset.Sha256!=null&&asset.Sha256!=sha256)
            throw new IOException("The staged download does not match the catalog asset.");
        return new MpqImport{Source=source,Name=asset.Entry.Slot,CatalogId=asset.Entry.Id,Download=asset,
            DownloadSha256=sha256,PreviousSha256=previous==null?null:previous.Sha256,Enabled=state==null||state.Enabled};
    }

    internal static void VerifyPreviousDownload(string game,MpqImport import,string target) {
        var file=new MpqPatchState{Name=import.Name,Enabled=import.Enabled};
        var receipt=ReadReceipt(game,import.Download.Entry,file);
        if(!HasUpdate(receipt,import.Download)||receipt.Sha256!=import.PreviousSha256||ToolkitPackages.HashFile(target)!=receipt.Sha256)
            throw new IOException(import.Name+" changed since installation. The existing archive was kept.");
    }

    internal static MpqDownloadAsset[] EnvironmentDownloads(string game) {
        var files=MpqPatches.List(game);
        var downloads=new List<MpqDownloadAsset>();
        foreach(string id in EnvironmentMembers) {
            var asset=ResolveDownload(id,"download");
            bool existing;
            InstalledReceipt receipt;
            if(InstalledArchive(game,asset.Entry,files,out existing,out receipt)!=null&&!HasUpdate(receipt,asset))continue;
            CheckDownload(game,asset);
            downloads.Add(asset);
        }
        return downloads.ToArray();
    }

    internal static MpqImport[] PlanEnvironment(string game,string[] paths) {
        var entries=EnvironmentMembers.Select(Find).ToArray();
        var supplied=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        foreach(string path in paths) {
            string name=Path.GetFileName(path);
            if(!entries.Any(entry=>entry.Slot.Equals(name,StringComparison.OrdinalIgnoreCase))||supplied.ContainsKey(name))
                throw new IOException("Select the Reforged Buildings (B), Doodads (D), and Environment (E) archives for this set.");
            supplied.Add(name,path);
        }
        var files=MpqPatches.List(game);
        var imports=new List<MpqImport>();
        foreach(var entry in entries) {
            bool existing;
            InstalledReceipt receipt;
            if(InstalledArchive(game,entry,files,out existing,out receipt)!=null)continue;
            string path;
            if(!supplied.TryGetValue(entry.Slot,out path))throw new IOException("Select every missing environment archive together, including "+entry.Slot+".");
            imports.Add(MpqPatches.PlanCatalog(game,entry,path));
        }
        return imports.ToArray();
    }

    internal static void SetEnvironmentEnabled(string game,bool enabled,Action verifyGameClosed=null) {
        using(OctoPatch.OpenPatchLock(game)) {
            (verifyGameClosed??ToolkitInstall.EnsureClosed)();
            var files=MpqPatches.List(game);
            var members=EnvironmentMembers.Select(id=>{
                bool existing;
                InstalledReceipt receipt;
                return InstalledArchive(game,Find(id),files,out existing,out receipt);
            }).ToArray();
            if(enabled&&members.Any(file=>file==null))throw new IOException("Import all three Reforged environment archives before enabling the set.");
            MpqPatches.SwitchPatches(game,members.Where(file=>file!=null).Select(file=>file.Name),enabled);
        }
    }

    private static string Receipt(MpqCatalogEntry entry,FileInfo file) {
        return entry.Id+"\n"+file.Length.ToString(CultureInfo.InvariantCulture)+"\n"+file.LastWriteTimeUtc.Ticks.ToString(CultureInfo.InvariantCulture);
    }

    private static string ArchivePath(string game,MpqPatchState state) {
        return ToolkitPackages.SafePath(game,"Data/"+state.Name+(state.Enabled?"":MpqPatches.DisabledSuffix));
    }

    private static bool ValidSha256(string value) {
        return value!=null&&Regex.IsMatch(value,@"\A[0-9a-f]{64}\z",RegexOptions.CultureInvariant);
    }

    private static InstalledReceipt ReadReceipt(string game,MpqCatalogEntry entry,MpqPatchState state) {
        string receipt=ToolkitPackages.SafePath(game,ReceiptFolder+entry.Id+".txt");
        string target=ArchivePath(game,state);
        try {
            ToolkitInstall.CheckForLinks(game,receipt);
            ToolkitInstall.CheckForLinks(game,target);
            var info=new FileInfo(receipt);
            if(!info.Exists||info.Length>=256)return null;
            string text=File.ReadAllText(receipt),identity=Receipt(entry,new FileInfo(target));
            if(text==identity)return new InstalledReceipt();
            if(!text.StartsWith(identity+"\n",StringComparison.Ordinal))return null;
            string[] version=text.Substring(identity.Length+1).Split('\n');
            if(version.Length!=3||!Regex.IsMatch(version[0],@"\A[A-Za-z]+\z")||
                !Regex.IsMatch(version[1],@"\A[0-9a-f]{32,64}(-[0-9]+)?\z")||!ValidSha256(version[2]))return null;
            return new InstalledReceipt{Variant=version[0],Revision=version[1],Sha256=version[2]};
        } catch(IOException) {return null;}
        catch(UnauthorizedAccessException) {return null;}
    }

    internal static bool IsReceipt(string path) {
        return Entries.Any(entry=>String.Equals(path,ReceiptFolder+entry.Id+".txt",StringComparison.OrdinalIgnoreCase));
    }

    internal static void Record(string game,string stage,MpqImport item,string target,List<KeyValuePair<string,string>> changes) {
        var entry=Find(item.CatalogId);
        string name=entry.Id+".txt";
        string receipt=ToolkitPackages.SafePath(game,ReceiptFolder+name);
        string backup=ToolkitPackages.SafePath(game,".twilight-toolkit/backups/"+Path.GetFileName(stage)+"/"+name);
        ToolkitInstall.CheckForLinks(game,receipt);
        ToolkitInstall.CheckForLinks(game,backup);
        string staged=Path.Combine(stage,name);
        string contents=Receipt(entry,new FileInfo(target));
        if(item.Download!=null)contents+="\n"+item.Download.Variant+"\n"+item.Download.Revision+"\n"+item.DownloadSha256;
        File.WriteAllText(staged,contents);
        ToolkitInstall.Replace(staged,receipt,backup,changes,consumeSource:true);
    }

}
