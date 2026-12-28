using UnityEngine;
namespace Entermon {
 [System.Serializable]
 public sealed class Workshop {
    public int herbs,ore,dust,owned,equipped,day;
    public long harvested;
    public static readonly string[] Names={"Лекарство","Три капсулы","Зуб рыси","Кора стража","Лунная нить"};
    public static readonly string[] Descriptions={
        "Вернёт до 25 HP в бою.","Для поимки диких существ.",
        "Критический удар на 8 п. п. чаще.","Входящий урон снижен на 15%.",
        "Шанс поимки выше на 10 п. п. (до 98%)."
    };
    public static readonly string[] Materials={"Трава","Руда","Искра"};
    static readonly int[,] Prices={{3,0,0},{1,2,0},{2,5,2},{5,3,2},{3,2,4}};
    public static int Cost(int recipe,int material)=>Prices[recipe,material];
    public int Stock(int m)=>m==0?herbs:m==1?ore:dust;
    public bool Owned(int recipe)=>recipe>=2&&recipe<5&&(owned&(1<<recipe))!=0;
    public bool Active(int recipe)=>Owned(recipe)&&equipped==recipe;
    public bool CanMake(int recipe){
        if(recipe<0||recipe>=5||Owned(recipe))return false;
        for(int m=0;m<3;m++)if(Stock(m)<Cost(recipe,m))return false;
        return true;
    }
    public bool Make(int recipe,ref int meds,ref int balls){
        if(!CanMake(recipe))return false;
        herbs-=Cost(recipe,0);ore-=Cost(recipe,1);dust-=Cost(recipe,2);
        if(recipe==0)meds++;
        else if(recipe==1)balls+=3;
        else {owned|=1<<recipe;equipped=recipe;}
        return true;
    }
    public float Catch(float chance)=>Active(4)?Mathf.Min(.98f,chance+.1f):chance;
    public int Protect(int hit)=>Active(3)?Mathf.Max(1,Mathf.RoundToInt(hit*.85f)):hit;
    public float Crit(float chance)=>chance+(Active(2)?.08f:0);
    // Each zone has one site of each kind. Day zero begins at 06:00.
    static readonly int[,] Sites={
        {6,8,41,6,24,27},{6,8,26,6,14,19},{7,9,18,6,12,11},{6,8,42,6,24,27},
        {6,8,26,5,16,21},{6,8,25,5,15,21},{6,7,26,5,16,18},{6,8,26,6,16,19},
        {9,7,21,14,17,20},{9,7,21,14,17,20},{9,7,21,14,17,20}
    };
    public static Vector2Int Site(int z,int m)=>new Vector2Int(Sites[z,m*2],Sites[z,m*2+1]);
    public bool Available(int z,int m,int steps)=>day!=steps/240||(harvested&(1L<<(3*z+m)))==0;
    public bool Pick(int z,int m,int steps){
        if(!Available(z,m,steps))return false;
        if(day!=steps/240){day=steps/240;harvested=0;}
        harvested|=1L<<(3*z+m);
        if(m==0)herbs+=3;else if(m==1)ore+=2;else dust++;
        return true;
    }
 }
 public sealed partial class Game {
    Workshop Pack=>data.pack??(data.pack=new Workshop());
    int recipeIndex;
    string workshopNote="";
    static readonly string[] mineralColors={"92db85","8dceff","ffc862"};
    void Harvest(){
        for(int m=0;m<3;m++){
            var p=Workshop.Site(data.zone,m);
            if(p.x!=data.x||p.y!=data.y||!Pack.Pick(data.zone,m,data.worldSteps))continue;
            message=Workshop.Materials[m]+" +"+(3-m)+"  •  Отряд → Рюкзак";
            audioSystem.Play(3);Persist();return;
        }
    }
    void DrawSupplies(float ox,float oy){
        for(int m=0;m<3;m++){
            if(!Pack.Available(data.zone,m,data.worldSteps))continue;
            var p=Workshop.Site(data.zone,m);
            float x=(p.x-ox)*38+19,y=(p.y-oy)*38+18;
            if(x< -22||y< -22||x>744||y>478)continue;
            Color color=Art.C(mineralColors[m]);
            GUI.DrawTexture(new Rect(x-15,y+9,30,10),shortShadow);
            y+=2*Mathf.Sin(Time.unscaledTime*3+m);
            DrawGlow(new Rect(x-27,y-27,54,54),color);
            for(int i=-2;i<=2;i++){
                float half=(3-Mathf.Abs(i))*3;
                Fill(new Rect(x-half-1,y+i*4-1,2*half+2,6),Art.C("253844"));
            }
            for(int i=-2;i<=2;i++){
                float half=(3-Mathf.Abs(i))*3;
                Fill(new Rect(x-half,y+i*4,2*half,4),color);
                Fill(new Rect(x,y+i*4,half,4),new Color(.05f,.1f,.2f,.32f));
            }
            Fill(new Rect(x-4,y-4,4,4),Color.white);
        }
    }
    void WorkshopPage(){
        Panel(new Rect(18,55,924,467));
        Text(40,67,875,32,"РЮКЗАК    /    "+data.coins+" монет     •     Капсулы "+data.capsules+"     •     Лекарства "+data.tonics);
        for(int i=0;i<5;i++){
            int y=113+i*59;
            if(Btn(40,y,310,52,Workshop.Names[i]+(Pack.Active(i)?"  •  надет":Pack.Owned(i)?"  •  есть":""))){
                recipeIndex=i;workshopNote="";
            }
            if(i==recipeIndex)Fill(new Rect(40,y+6,5,40),Art.C("ffd477"));
        }
        int id=recipeIndex;
        GUI.Label(new Rect(361,103,549,43),Workshop.Names[id],title);
        Text(381,147,518,44,Workshop.Descriptions[id]);
        for(int m=0;m<3;m++){
            int y=196+m*37,need=Workshop.Cost(id,m);
            Fill(new Rect(385,y+6,15,15),Art.C(mineralColors[m]));
            Text(414,y,235,32,Workshop.Materials[m]+"   × "+Pack.Stock(m));
            Text(640,y,260,32,Pack.Owned(id)?"":need==0?"—":Pack.Stock(m)<need?"Не хватает "+(need-Pack.Stock(m)):"Нужно "+need);
        }
        bool owned=Pack.Owned(id);
        GUI.enabled=owned||Pack.CanMake(id);
        if(Btn(379,319,523,53,owned?(Pack.Active(id)?"Снять оберег":"Надеть на отряд"):id<2?"Создать":"Создать и надеть")){
            if(owned){Pack.equipped=Pack.Active(id)?0:id;workshopNote=Pack.Active(id)?"Оберег действует на весь отряд.":"Оберег снят.";}
            else if(Pack.Make(id,ref data.tonics,ref data.capsules))workshopNote=id<2?"Готово! Предметы в рюкзаке.":"Оберег создан и надет на отряд.";
            Persist();audioSystem.Play(3);
        }
        GUI.enabled=true;
        Text(380,378,525,39,workshopNote==""?"Одновременно действует один оберег.":workshopNote);
        if(Btn(40,438,310,57,"К отряду")){mode=Mode.Dex;workshopNote="";}
        Text(378,424,533,83,"Наступайте на цветные кристаллы на карте. Они появляются снова в 06:00. За победы дают траву или руду, ночью ещё и искру.");
    }
 }
}
