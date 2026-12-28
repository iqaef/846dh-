namespace Entermon {
 [System.Serializable]
 public sealed class EchoStory {
    public int chapter,choices,inspected,accepted,found,paid;
    public static readonly string[] Titles={"III · Чужой сигнал","IV · Имена под водой","V · Последняя смена"};
    public static readonly string[] Speakers={"Лоцман Ная","Архивист Лев","Смотрительница Вея"};
    public static readonly string[] Questions={
        "С тех пор как вы вернули оба осколка, маяк зовёт корабли на камни. В море моя сестра. Повернём луч к лодкам или спасём причал?",
        "В журнале есть имена тех, кто зажигает ложный свет. Вода уже у полок. Унесём список или чертёж линзы?",
        "Маяк повторяет последний приказ утонувшего капитана. Можно вернуть ему голос или навсегда погасить линзу. Что выберешь?"
    };
    public static readonly string[] Options={"Вывести лодки","Защитить причал","Спасти имена","Взять чертёж","Вернуть голос","Погасить линзу"};
    public static readonly string[] Goals={"Зажгите северный буй","Закройте южный шлюз","Снимите книгу с северной полки","Разверните южный свиток","Настройте северный рупор","Откройте южную заслонку"};
    public static readonly string[] Findings={
        "В ответ вспыхнули три огня. Лодки идут за вами. На востоке из воды поднялся страж.",
        "Ворота сомкнулись. За ними слышен удар о дерево. У восточного мола показался страж.",
        "Последняя подпись — Вея. Она несёт вахту вместо отца. У восточной двери зашуршали страницы.",
        "Линза хранит не свет, а голоса. Чертёж указывает на стража у восточной двери.",
        "Из медной трубы донеслось: «Вея, я дома». Между вами и линзой встал последний страж.",
        "Свет стал тонким, как нить. Чтобы её оборвать, нужно победить стража у восточной линзы."
    };
    public static readonly int[] Bosses={112,118,116,97,109,119};
    public static readonly string[] Patrons={"Рыбак Тиль","Переписчица Ася","Механик Рой"};
    public static readonly string[] Errands={"Два поплавка","Разорванное письмо","Запасные призмы"};
    public static readonly string[] Requests={
        "На поплавках вырезаны имена моих сыновей. Один у юго-западной отмели, другой на северо-востоке. Вернёшь оба?",
        "Письмо Веи разорвалось. Найди половины у юго-западного и северо-восточного стеллажей.",
        "Помоги запустить запасной фонарь. Призмы лежат на юго-западе и северо-востоке башни."
    };
    public static readonly string[] Thanks={"Оба имени целы! Забирай 6 капсул.","Она писала отцу каждый день. Держи 4 лекарства.","Фонарь снова горит! Вот 5 искр для мастерской."};
    public int Choice(int a)=>(choices>>(a*2))&3;
    public bool Open(int z,bool first,bool second)=>z<8||(first&&second&&z<=10&&chapter>=z-8);
    public bool Choose(int a,int option){
        if(a<0||a>=3||chapter!=a||Choice(a)!=0||option<1||option>2)return false;
        choices|=option<<(a*2);return true;
    }
    public bool Inspect(int a,int option)=>a==chapter&&option>0&&Choice(a)==option&&Trail.Take(ref inspected,a);
    public bool Ready(int a)=>a==chapter&&a<3&&Trail.Has(inspected,a);
    public bool Win(int a){if(!Ready(a))return false;chapter++;return true;}
    public bool Accept(int a)=>Trail.Take(ref accepted,a);
    public bool Find(int a,int n)=>Trail.Has(accepted,a)&&Trail.Take(ref found,a*2+n);
    public int Pieces(int a)=>(Trail.Has(found,a*2)?1:0)+(Trail.Has(found,a*2+1)?1:0);
    public bool Claim(int a)=>Pieces(a)==2&&Trail.Take(ref paid,a);
    public string Ending=>(Choice(0)==1?"Ная вернулась с сестрой.":"Причал стал убежищем для выживших.")+
        (Choice(1)==1?" На стене высекли имена команды.":" По чертежам построили новый фонарь.")+
        (Choice(2)==1?" Вея услышала прощание отца и передала вахту.":" Вея погасила старый луч. Корабли идут по звёздам.");
    public string Objective(int z){
        if(chapter>=3)return "Эпилог · "+Ending;
        string title=Titles[chapter]+"  /  ";
        if(z<8)return title+(z==2?"Войдите в портал на юго-востоке дома.":"В Долине истоков войдите в Дом исследователей.");
        if(z<8+chapter)return title+"Перейдите на юго-восток к порталу в "+World.Region(z+1,0)+".";
        if(Choice(chapter)==0)return title+"На северо-западе вас ждёт "+Speakers[chapter]+".";
        return title+(Ready(chapter)?"Победите стража на востоке.":Goals[chapter*2+Choice(chapter)-1]+".");
    }
 }
}
