using System;
using UnityEngine;
namespace Entermon {
 [Serializable] public sealed class Journey {
    public System.Collections.Generic.List<Study> album=new System.Collections.Generic.List<Study>();
    public int Armor(int hit)=>System.Math.Max(1,hit-System.Math.Min(5,System.Math.Max(0,mail)));
    public bool ClaimHunt(int day,int wins){
        if(huntDay==day||huntGoal<=0||wins<huntGoal)return false;
        huntDay=day;huntGoal=0;return true;
    }
    public int nestDay,berries,offerDay,mail,huntGoal,huntDay,cropDue;
    public int trackDay,tracks;
    public long studied,studiedHigh;
    public string name="";
    public int hair,coat,furniture,egg,due,genes,fish,castAfter,caches,caves,chapter,side,bond,ending,partner,raidDay,duos;
    public bool ride,rareEgg;
    public static bool Storm(int step)=>step%240>=172&&step%240<208;
    public static bool Pair(Element a,Element b)=>a!=b;
    public static int Next(Creature[] fighters,int current){
        for(int i=1;i<=4;i++)if(fighters[(current+i)%4].HP>0)return (current+i)%4;
        return -1;
    }
    public static int Ending(int side,int bond,bool share)=>share&&bond>=2?3:side;
    public static int Inherit(Creature a,Creature b)=>Math.Min(12,1+(a.Level+b.Level)/10+(a.lineage+b.lineage)/4);
    public static bool Shore(int[,] m,int x,int y){
        return x>0&&y>0&&x+1<m.GetLength(0)&&y+1<m.GetLength(1)&&(m[x-1,y]==3||m[x+1,y]==3||m[x,y-1]==3||m[x,y+1]==3);
    }
    public static Vector2Int Cache(int[,] m,int zone){
        for(int y=1;y<m.GetLength(1)-1;y++)for(int x=1;x<m.GetLength(0)-1;x++)
            if(World.Walkable(m[x,y])&&(x*17+y*23+zone*7)%41==0)return new Vector2Int(x,y);
        return new Vector2Int(5,5);
    }
 }
 public sealed partial class Game {
    Journey J=>data.journey??(data.journey=new Journey());
    bool Mounted=>J.ride&&World.Outside(data.zone)&&(Rules.IsEvolved(Ally.SpeciesId)||Ally.Level>=8);
    bool Storm=>World.Outside(data.zone)&&Journey.Storm(data.worldSteps);
    Texture2D hearth;
    int tab,parentB,cavePos;
    string notice="";
    float cast=-1;
    static readonly string[] pages={"Тропы","Дом","Герой","Питомник","Парный бой","Два берега"};
    void SaveNote(string s){notice=s;Persist();}
    void Note(string s){ScriptLine(new Rect(53,122,852,49),s,19,"ffe2a6",true,true);}
    void OpenJourney(int section){
        tab=section;mode=Mode.Adventure;dx=dy=0;cast=-1;notice="";cavePos=0;
        if(!hearth)hearth=Resources.Load<Texture2D>("Expedition/Hearth");
    }
    void JourneyPage(){
        for(int i=0;i<6;i++)if(Btn(39+i*148,65,144,50,(tab==i?"• ":"")+pages[i])){OpenJourney(i);return;}
        switch(tab){
            case 0:WildPage();break;case 1:Room();break;case 2:Tailor();break;
            case 3:Nursery();break;case 4:DuoPage();break;case 5:Banks();break;
        }
        ScriptLine(new Rect(48,443,638,64),notice,17,"c2edda",false,true);
        if(Btn(707,448,205,54,"На карту")){mode=Mode.Explore;cast=-1;Persist();}
    }
    static readonly string[] furnitureNames={"Кровать","Стол","Книги","Камин","Ковёр","Инкубатор","Папоротник","Сундук"};
    static readonly int[] price={15,12,25,40,9,20,8,18};
    static readonly int[] roomX={75,211,362,481,246,460,68,353};
    static readonly int[] roomY={195,189,175,180,302,312,318,324};
    void Decor(Rect r,int cell){
        if(hearth)GUI.DrawTextureWithTexCoords(r,hearth,new Rect(cell%4*.25f+.001f,cell<4?.505f:.006f,.248f,.49f));
    }
    bool Furnished(int i)=>(J.furniture&(1<<i))!=0;
    void Room(){
        Note("Дом над рекой   •   "+(J.name??"")+"   •   "+data.coins+" монет");
        if(floors)GUI.DrawTextureWithTexCoords(new Rect(55,174,548,258),floors,new Rect(.005f,.505f,.49f,.49f));
        for(int i=0;i<8;i++){
            if(Furnished(i))Decor(new Rect(roomX[i],roomY[i],i==4?148:106,106),i);
            if(Btn(619+i%2*149,174+i/2*51,146,48,furnitureNames[i]+(Furnished(i)?" ✓":" "+price[i]))){
                if(!Furnished(i)){
                    if(data.coins<price[i])notice="Недостаточно монет.";
                    else{data.coins-=price[i];J.furniture|=1<<i;SaveNote("В доме появился предмет «"+furnitureNames[i]+"».");}
                }else notice="Этот предмет уже стоит в комнате.";
            }
        }
        GUI.DrawTexture(new Rect(157,305,96,96),HeroPose(0,0));
        if(Btn(620,381,294,49,"Отдохнуть до утра")){
            if(!Furnished(0)){notice="Сначала купите кровать.";return;}
            int skip=240-data.worldSteps%240;
            if(J.egg>0)J.due+=skip;
            if(J.castAfter>data.worldSteps)J.castAfter+=skip;
            data.worldSteps+=skip;UpdateWeather();HealTeam();SaveNote("Настало утро. Отряд восстановлен.");
        }
    }
    static readonly string[] outfits={"Лазурь","Рябина","Малахит","Сирень"};
    static readonly string[] cuts={"Каштан","Серебро","Медный хвост","Синяя чёлка"};
    void Tailor(){
        ScriptLine(new Rect(104,126,185,44),"Имя героя",19,"ffdfa0",true);
        J.name=GUI.TextField(new Rect(405,126,462,44),J.name??"",18);
        DrawGlow(new Rect(86,163,280,270),new Color(.5f,.9f,.8f,.42f));
        GUI.DrawTexture(new Rect(113,180,224,224),HeroPose((int)(Time.unscaledTime*.65f)%4,0));
        if(Btn(405,184,462,64,"Причёска   •   "+cuts[J.hair])){J.hair=(J.hair+1)%4;Redress();}
        if(Btn(405,258,462,64,"Куртка   •   "+outfits[J.coat])){J.coat=(J.coat+1)%4;Redress();}
        if(Btn(405,332,462,64,J.ride?"Путешествовать пешком":"Ехать на активном спутнике")){
            J.ride=!J.ride;SaveNote(J.ride?"Верхом быстрее. Нужен спутник 8-го уровня или эволюция. Только на улице.":"Пеший режим.");
        }
    }
    void Redress(){
        if(traveller!=null)foreach(var t in traveller)if(t)Destroy(t);
        traveller=null;SaveNote("Образ сохранён.");
    }
    void Dress(){
        traveller=Expedition.Sheet("Hero",6,4,96);
        if(J.hair==0&&J.coat==0)return;
        Color cloth=Art.C(new[]{"2783cf","dc4937","28ae7d","b584ed"}[J.coat]);
        Color locks=Art.C(new[]{"733f21","dfdae5","ed762a","4881cc"}[J.hair]);
        for(int i=0;i<traveller.Length;i++){
            var t=traveller[i];if(!t)continue;
            var px=t.GetPixels32();var src=(Color32[])px.Clone();
            for(int j=0;j<px.Length;j++){
                Color c=src[j];if(c.a<.25f)continue;
                int y=j/96,x=j%96;
                if(J.coat>0&&c.b>c.r*1.35f&&c.b>c.g*.98f&&y<65){
                    Color v=cloth*(c.b*1.23f);v.a=c.a;px[j]=v;
                }else if(J.hair>0&&y>=66&&x>23&&x<72&&c.r>c.g&&c.g<.44f){
                    Color v=locks*(.25f+c.r);v.a=c.a;px[j]=v;
                    if(J.hair==2&&y>71&&x>35&&x<53){
                        int d=j+(i/6==2?17:-17)-96*8;
                        if(src[d].a<40)px[d]=v;
                    }
                    if(J.hair==3&&x>41&&x<53&&y>69)px[j-288]=v;
                }
            }
            t.SetPixels32(px);t.Apply(false,true);
        }
    }
    void Nursery(){
        Note("Питомник   •   потомок получает вид первого родителя и запас здоровья от обоих");
        if(J.egg>0){
            Decor(new Rect(145,188,216,216),5);
            if(data.worldSteps<J.due){Text(402,238,440,92,"До вылупления осталось шагов: "+(J.due-data.worldSteps));return;}
            if(Btn(416,245,395,76,"Помочь вылупиться")){
                if(data.team.Count>=6&&data.reserve.Count>=120){notice="Освободите место в хранилище.";return;}
                var child=new Creature(J.egg-1,1){Rare=J.rareEgg,lineage=J.genes};child.Heal();
                (data.team.Count<6?data.team:data.reserve).Add(child);Record(child,true);J.egg=0;
                SaveNote(child.DisplayName+" вылупился! Здоровье +"+child.lineage);
            }
            return;
        }
        if(data.team.Count<2){Text(130,236,720,86,"Для разведения нужны два спутника в отряде.");return;}
        parentB%=data.team.Count;if(parentB==active)parentB=(active+1)%data.team.Count;
        var b=data.team[parentB];
        Portrait(Ally,new Rect(175,193,111,111));Portrait(b,new Rect(618,193,111,111));
        if(Btn(488,322,377,51,"Сменить: "+b.DisplayName)){parentB=(parentB+1)%data.team.Count;if(parentB==active)parentB=(parentB+1)%data.team.Count;}
        if(Btn(87,322,378,51,"Получить яйцо · 10 монет")){
            if(!Furnished(5)){notice="Купите инкубатор в разделе «Дом».";return;}
            if(data.coins<10){notice="Нужно 10 монет.";return;}
            data.coins-=10;J.egg=Ally.SpeciesId+1;J.due=data.worldSteps+60;J.genes=Journey.Inherit(Ally,b);
            J.rareEgg=UnityEngine.Random.value<(Ally.Rare||b.Rare?.2f:.01f);SaveNote("Пройдите 60 шагов и вернитесь к инкубатору.");
        }
        Text(120,387,740,42,"Первый родитель — активный спутник. Наследуемое здоровье +"+Journey.Inherit(Ally,b));
    }
 }
}
