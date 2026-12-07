using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using VampireHunter.Crypt;
public static class CryptAudioPass
{
    public const string Evidence="Evidence/audio-pass-20261207",BankPath="Assets/Crypt/Resources/CryptAudioBank.asset";
    [Serializable] sealed class Selection{public Item[] items;}
    [Serializable] sealed class Item{public string id,raw,sourceArchive,sourceFile,sha256;public bool loop;public float maxSeconds;}
    static AudioImporter Configure(string path,bool mono)
    {
        var importer=(AudioImporter)AssetImporter.GetAtPath(path);importer.forceToMono=mono;importer.loadInBackground=false;
        var settings=importer.defaultSampleSettings;settings.preloadAudioData=true;settings.loadType=AudioClipLoadType.DecompressOnLoad;settings.compressionFormat=AudioCompressionFormat.Vorbis;settings.quality=.7f;settings.sampleRateSetting=AudioSampleRateSetting.OverrideSampleRate;settings.sampleRateOverride=44100;
        importer.defaultSampleSettings=settings;importer.SaveAndReimport();return importer;
    }
    static void Wav(string path,float[] data,int channels,int frequency)
    {
        using(var w=new BinaryWriter(File.Create(path)))
        {
            int bytes=data.Length*2;w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));w.Write(36+bytes);w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)channels);w.Write(frequency);w.Write(frequency*channels*2);w.Write((short)(channels*2));w.Write((short)16);w.Write(System.Text.Encoding.ASCII.GetBytes("data"));w.Write(bytes);
            foreach(float value in data)w.Write((short)Mathf.RoundToInt(Mathf.Clamp(value,-1,1)*32767));
        }
    }
    public static void PrepareBatch()
    {
        try
        {
            Directory.CreateDirectory(Evidence);Directory.CreateDirectory("Assets/Crypt/Audio/Clips");Directory.CreateDirectory("Assets/Crypt/Resources");AssetDatabase.Refresh();
            var selected=JsonUtility.FromJson<Selection>(File.ReadAllText("../Sources/Audio_20261207/selection.json"));var imported=new Dictionary<string,AudioClip>();var metrics=new List<string>();
            foreach(var item in selected.items)
            {
                Configure(item.raw,item.id!="DungeonAmbience");var raw=AssetDatabase.LoadAssetAtPath<AudioClip>(item.raw);raw.LoadAudioData();
                var all=new float[raw.samples*raw.channels];if(!raw.GetData(all,0))throw new Exception("Cannot decode "+item.raw);
                float peak=all.Max(x=>Mathf.Abs(x));if(peak<.001f)throw new Exception("Silent source "+item.id);
                int from=0,to=Mathf.Min(raw.samples,Mathf.RoundToInt(item.maxSeconds*raw.frequency));
                if(!item.loop)
                {
                    while(from<to-1 && Enumerable.Range(0,raw.channels).All(ch=>Mathf.Abs(all[from*raw.channels+ch])<peak*.012f))from++;
                    from=Mathf.Max(0,from-(int)(raw.frequency*.005f));
                    while(to>from+1 && Enumerable.Range(0,raw.channels).All(ch=>Mathf.Abs(all[(to-1)*raw.channels+ch])<peak*.005f))to--;
                    to=Mathf.Min(raw.samples,to+(int)(raw.frequency*.035f));
                }
                var data=new float[(to-from)*raw.channels];Array.Copy(all,from*raw.channels,data,0,data.Length);
                int fade=Mathf.Min((int)(raw.frequency*(item.loop?.25f:.006f)),(to-from)/4);
                if(item.loop)
                {
                    int frames=data.Length/raw.channels;var loop=new float[(frames-fade)*raw.channels];Array.Copy(data,loop,loop.Length);
                    for(int i=0;i<fade;i++)for(int ch=0;ch<raw.channels;ch++){float t=i/(float)(fade-1);loop[i*raw.channels+ch]=data[i*raw.channels+ch]*Mathf.Sin(t*Mathf.PI*.5f)+data[(frames-fade+i)*raw.channels+ch]*Mathf.Cos(t*Mathf.PI*.5f);}
                    data=loop;
                }
                else for(int i=0;i<fade;i++)for(int ch=0;ch<raw.channels;ch++){data[i*raw.channels+ch]*=i/(float)fade;data[data.Length-(i+1)*raw.channels+ch]*=i/(float)fade;}
                float gain=(item.loop?.6f:.75f)/data.Max(x=>Mathf.Abs(x));for(int i=0;i<data.Length;i++)data[i]*=gain;
                string path="Assets/Crypt/Audio/Clips/"+item.id+".wav";Wav(path,data,raw.channels,raw.frequency);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);Configure(path,item.id!="DungeonAmbience");
                imported[item.id]=AssetDatabase.LoadAssetAtPath<AudioClip>(path);metrics.Add(item.id+" | seconds="+imported[item.id].length.ToString("F3")+" | channels="+raw.channels+" | source="+item.sourceArchive+"/"+item.sourceFile);
            }
            var bank=AssetDatabase.LoadAssetAtPath<CryptAudioBank>(BankPath);if(!bank){bank=ScriptableObject.CreateInstance<CryptAudioBank>();AssetDatabase.CreateAsset(bank,BankPath);}
            const string existing="Assets/Viking Village/Standard Assets/Characters/FirstPersonCharacter/Audio/";
            bank.repositorySteps=Enumerable.Range(1,4).Select(i=>AssetDatabase.LoadAssetAtPath<AudioClip>(existing+"Footstep0"+i+".wav")).ToArray();bank.repositoryLanding=AssetDatabase.LoadAssetAtPath<AudioClip>(existing+"Land.wav");bank.ambience=imported["DungeonAmbience"];bank.fire=imported["FireLoop"];
            var cues=new List<CryptAudioBank.Entry>();Action<string,float,string[]> cue=(id,gain,names)=>cues.Add(new CryptAudioBank.Entry{id=id,gain=gain,clips=names.Select(x=>imported[x]).ToArray()});
            cue("swing",.8f,new[]{"Swish1","Swish3","Swish10"});cue("roll",.35f,new[]{"Swish3"});cue("equip",.35f,new[]{"MetalOpen","MetalClose"});
            cue("guard",.9f,new[]{"Clash1","Clash3"});cue("shieldHit",.7f,new[]{"Clash3","Clash5"});cue("impact",.75f,new[]{"BodyHit","BloodWet1"});cue("hurt",.8f,new[]{"BodyHit"});
            cue("heavyWindup",.45f,new[]{"GuardianBreath","GuardianGrunt"});cue("heavySwing",1,new[]{"Swish10"});cue("guardianHurt",.55f,new[]{"GuardianHurt","GuardianGrunt"});cue("guardianDeath",.65f,new[]{"GuardianDeath"});
            cue("burst",1.3f,new[]{"BloodWet1","BloodSplash"});cue("crack",1,new[]{"Crack"});cue("gate",.8f,new[]{"MetalOpen"});cue("memory",.5f,new[]{"ChainKeys"});
            cue("backflow",.7f,new[]{"BloodWet2"});cue("attune",.55f,new[]{"MetalSheet"});cue("heal",.7f,new[]{"PotionBubble"});cue("regeneration",.6f,new[]{"BloodWet2"});cue("absorb",.65f,new[]{"BloodWet2"});
            bank.cues=cues.ToArray();EditorUtility.SetDirty(bank);AssetDatabase.SaveAssets();
            File.WriteAllText(Evidence+"/imported-clips.txt","Repository originals referenced directly: Footstep01-04.wav, Land.wav. Jump.wav unused (no jump action).\nCC0 selected clips="+imported.Count+"\n"+string.Join("\n",metrics));EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
    public static void BuildPlayerBatch()
    {
        try
        {
            string output=Path.GetFullPath("Builds/CryptAudio_20261207/VampireHunter_Crypt.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));CryptBuildProfile.Validate();
            if(!AssetDatabase.LoadAssetAtPath<CryptAudioBank>(BankPath))throw new Exception("Missing audio bank");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{CryptBuilder.ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
            File.WriteAllText(Evidence+"/build-player.txt",report.summary.result+"\nErrors="+report.summary.totalErrors+"\nWarnings="+report.summary.totalWarnings+"\nOutput="+output);EditorApplication.Exit(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded?0:1);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
