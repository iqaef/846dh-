using System;
using System.Collections.Generic;
using UnityEngine;
namespace Entermon {
 public sealed partial class Game {
    const string Primary="entermon.save.1", Backup="entermon.save.backup.1";
    string lastGood;
    static bool ValidCreature(Creature c)=>c!=null&&c.SpeciesId>=0&&c.SpeciesId<Rules.Dex.Length;
    static Save DecodeSave(string text){
        if(string.IsNullOrEmpty(text))return null;
        Save s;
        try{s=JsonUtility.FromJson<Save>(text);}catch(ArgumentException){return null;}
        if(s==null||s.team==null||s.team.Count==0||!s.team.TrueForAll(ValidCreature))return null;
        if(s.reserve==null)s.reserve=new List<Creature>();
        s.reserve.RemoveAll(c=>!ValidCreature(c));
        if(s.crossing==null||s.crossing.stage<0||s.crossing.stage>4)s.crossing=new Crossing();
        if(!s.crossing.Known(s.crossing.charm))s.crossing.charm=0;
        if(s.journey==null)s.journey=new Journey();
        if(s.pack==null)s.pack=new Workshop();
        if(s.echo==null)s.echo=new EchoStory();
        if(s.league==null)s.league=new League();
        var j=s.journey;
        if(j.album==null)j.album=new List<Study>();
        j.album.RemoveAll(a=>a==null||!a.Valid());
        foreach(var a in j.album)Discovery.Add(ref j.studied,ref j.studiedHigh,a.id);
        j.coat=Mathf.Clamp(j.coat,0,3);j.hair=Mathf.Clamp(j.hair,0,3);
        if(j.egg<0||j.egg>Rules.Dex.Length)j.egg=0;
        j.genes=Mathf.Clamp(j.genes,0,12);
        foreach(var group in new[]{s.team,s.reserve})foreach(var c in group){
            c.lineage=Mathf.Clamp(c.lineage,0,12);
            c.Level=Mathf.Clamp(c.Level,1,50);c.HP=Mathf.Clamp(c.HP,0,c.MaxHP);c.Energy=Mathf.Clamp(c.Energy,0,10);
        }
        s.zone=Mathf.Clamp(s.zone,0,10);s.activeIndex=Mathf.Clamp(s.activeIndex,0,s.team.Count-1);
        return s;
    }
    void LoadJourney(){
        string text=PlayerPrefs.GetString(Primary,"");
        var save=DecodeSave(text);bool restored=save==null;
        if(restored){text=PlayerPrefs.GetString(Backup,"");save=DecodeSave(text);}
        if(save==null)return;
        data=save;lastGood=text;
        map=World.Create(data.zone);Trail.Restore(map,ref data.x,ref data.y);
        region=World.Region(data.zone,data.x);
        foreach(var c in data.reserve)Record(c,true);
        foreach(var c in data.team)Record(c,true);
        active=data.activeIndex;
        if(Ally.HP<=0){
            active=data.team.FindIndex(a=>a.HP>0);
            if(active<0){foreach(var c in data.team)c.Heal();active=0;}
        }
        mode=Pass.open?Mode.Crossing:Mode.Explore;
        message=(restored?"Загружена резервная копия. ":"С возвращением! ")+region;
    }
    void Persist(){
        if(data.team.Count==0)return;
        data.activeIndex=active;
        string text=JsonUtility.ToJson(data);
        if(lastGood!=text)PlayerPrefs.SetString(Backup,lastGood??text);
        PlayerPrefs.SetString(Primary,text);PlayerPrefs.Save();lastGood=text;
    }
#if UNITY_EDITOR
    public static bool CheckJourneySave(){
        var s=new Save();s.team.Add(new Creature(1,8){lineage=4});s.crossing.Start(8);s.crossing.Advance(true);s.journey.hair=3;s.journey.egg=5;s.journey.album.Add(new Study{id=111,frame=7,rare=true});
        s.journey.huntGoal=3;s.journey.ClaimHunt(2,3);s.journey.cropDue=321;s.journey.berries=4;
        var copy=DecodeSave(JsonUtility.ToJson(s));
        var legacy=DecodeSave("{\"team\":[{\"SpeciesId\":0,\"Level\":3,\"HP\":9}]}");
        return copy!=null&&copy.journey.huntDay==2&&copy.journey.huntGoal==0&&copy.journey.cropDue==321&&copy.journey.berries==4&&copy.crossing.open&&copy.crossing.stage==1&&copy.team[0].lineage==4&&copy.journey.hair==3&&copy.journey.egg==5&&copy.journey.album.Count==1&&copy.journey.album[0].rare&&
            legacy!=null&&legacy.journey!=null&&legacy.team[0].HP==9&&DecodeSave("{}")==null&&DecodeSave("{")==null;
    }
#endif
 }
}
