using System;
using UnityEngine;

namespace Entermon
{
    public enum Element { Nature, Flame, Tide, Stone, Spark, Frost, Shadow, Light }
    public sealed class Species
    {
        public readonly string Name, Move, Description;
        public readonly Element Type;
        public readonly int HP, Attack, Defense, Speed;
        public Species(string name, Element type, int hp, int attack, int defense, int speed, string move, string description)
        { Name=name; Type=type; HP=hp; Attack=attack; Defense=defense; Speed=speed; Move=move; Description=description; }
    }
    public static class Rules
    {
        public static readonly Species[] Dex = {
            new Species("Листохвост", Element.Nature, 28, 8, 5, 7, "Лезвие листьев", "Лесной зверёк с живой листвой."),
            new Species("Углёк", Element.Flame, 25, 10, 4, 8, "Огненная дуга", "Хранит жар в янтарном панцире."),
            new Species("Ручейник", Element.Tide, 31, 7, 7, 5, "Прилив", "Амфибия из чистых источников."),
            new Species("Кремник", Element.Stone, 34, 8, 9, 3, "Каменный таран", "Пробуждённая порода."),
            new Species("Искрокрыл", Element.Spark, 24, 9, 4, 10, "Разряд", "Ночная птица, питающаяся грозами."),
            new Species("Мохорун", Element.Nature, 29, 7, 6, 6, "Споровый вихрь", "Редкий обитатель старых рощ."),
            new Species("Терновир", Element.Nature, 43, 13, 9, 10, "Коронный шип", "Страж леса, чьи ветви расцветают после дождя."),
            new Species("Жарогрив", Element.Flame, 38, 16, 8, 12, "Солнечный раскол", "Огненный зверь с раскалённой гривой."),
            new Species("Озерон", Element.Tide, 48, 12, 12, 8, "Глубинный поток", "Древний хранитель родников."),
            new Species("Обсидиар", Element.Stone, 51, 14, 15, 5, "Разлом", "Кристаллический голем с тяжёлой бронёй."),
            new Species("Громопер", Element.Spark, 36, 15, 8, 16, "Грозовой вихрь", "Парит над облаками в поисках молний."),
            new Species("Грибовар", Element.Nature, 45, 12, 11, 9, "Мицелиальная буря", "Хранит память леса в своих спорах."),
            new Species("Пеплокрыс", Element.Flame, 26, 9, 5, 9, "Угольный след", "Живёт в тёплых развалинах."),
            new Species("Туманник", Element.Tide, 27, 8, 6, 9, "Туманная волна", "Скрывается в прибрежной дымке."),
            new Species("Шипорез", Element.Nature, 32, 9, 8, 5, "Колючий захват", "Охраняет лесные тропы."),
            new Species("Рудожук", Element.Stone, 35, 7, 10, 4, "Рудный удар", "Питается минеральными жилами."),
            new Species("Вольтлис", Element.Spark, 26, 10, 4, 12, "Искровой рывок", "Ловит заряд во время грозы."),
            new Species("Медузик", Element.Tide, 29, 8, 5, 8, "Светящийся прилив", "Плавает в подземных озёрах."),
            new Species("Кострожар", Element.Flame, 35, 11, 7, 6, "Пламенное кольцо", "Согревает ночные пещеры."),
            new Species("Кристопанцирь", Element.Stone, 38, 9, 11, 3, "Осколочный залп", "Носит кристаллы на спине."),
            new Species("Пыльцекрыл", Element.Nature, 25, 8, 4, 11, "Золотая пыльца", "Переносит семена древних деревьев."),
            new Species("Искролап", Element.Spark, 30, 10, 6, 9, "Импульс", "Слышит электричество в земле."),
            new Species("Рифохвост", Element.Tide, 33, 9, 7, 7, "Водяной хлыст", "Прячется среди камышей."),
            new Species("Гранитник", Element.Stone, 42, 12, 12, 4, "Трещина", "Страж обрушенных проходов."),
            new Species("Пеплоклык", Element.Flame, 40, 15, 9, 13, "Пепельная буря", "Ночная охота оставляет лишь тлеющие следы."),
            new Species("Миражор", Element.Tide, 43, 13, 9, 14, "Зеркальный поток", "Растворяется в холодном тумане."),
            new Species("Терношип", Element.Nature, 48, 15, 13, 8, "Колючий бастион", "Его броня напоминает живую изгородь."),
            new Species("Феррорун", Element.Stone, 54, 13, 16, 6, "Железный обвал", "Добывает руду ударом могучих лап."),
            new Species("Вольтарис", Element.Spark, 39, 16, 8, 18, "Грозовая стрела", "Стремительнее разряда."),
            new Species("Люмирана", Element.Tide, 46, 15, 9, 12, "Лунная волна", "Светится на дне безлунного озера."),
            new Species("Инеелап", Element.Frost, 28, 8, 5, 5, "Ледяная лапа", "Обитает на заснеженных тропах."),
            new Species("Снежница", Element.Frost, 30, 9, 6, 6, "Снежный вихрь", "Танцует среди снежинок."),
            new Species("Вьюжник", Element.Frost, 32, 10, 7, 7, "Ледяной порыв", "Прячется в метели."),
            new Species("Ночница", Element.Shadow, 34, 11, 8, 8, "Теневая игла", "Летает после заката."),
            new Species("Сумракот", Element.Shadow, 36, 8, 9, 9, "Полуночный коготь", "Следит за путниками из тени."),
            new Species("Мглозуб", Element.Shadow, 38, 9, 5, 10, "Мглистый укус", "Скрывается в ущельях."),
            new Species("Светляр", Element.Light, 28, 10, 6, 11, "Луч рассвета", "Освещает лесные тропы."),
            new Species("Люменик", Element.Light, 30, 11, 7, 5, "Световой импульс", "Хранит солнечный свет."),
            new Species("Златокрыл", Element.Light, 32, 8, 8, 6, "Сияющее перо", "Селится на вершинах."),
            new Species("Болотник", Element.Nature, 34, 9, 9, 7, "Ядовитая лоза", "Охраняет болотные цветы."),
            new Species("Лавозуб", Element.Flame, 36, 10, 5, 8, "Магмовый всплеск", "Живёт у горячих источников."),
            new Species("Грозожук", Element.Spark, 38, 11, 6, 9, "Грозовой щит", "Собирает статическое электричество."),
            new Species("Аквалис", Element.Tide, 28, 8, 7, 10, "Водная спираль", "Плавает против течения."),
            new Species("Сланцехвост", Element.Stone, 30, 9, 8, 11, "Каменная чешуя", "Обитает в скальных нишах."),
            new Species("Северокрыл", Element.Frost, 32, 10, 9, 5, "Холодное перо", "Путешествует над снегами."),
            new Species("Инеегрив", Element.Frost, 45, 13, 9, 8, "Ледяной каскад", "Защищает северные стаи."),
            new Species("Снежария", Element.Frost, 47, 14, 10, 9, "Белая буря", "Управляет снежным вихрем."),
            new Species("Буранор", Element.Frost, 49, 15, 11, 10, "Лавина", "Хозяин ледяных ущелий."),
            new Species("Ноктари", Element.Shadow, 51, 16, 12, 11, "Ночная завеса", "Исчезает в глубокой тени."),
            new Species("Сумраклык", Element.Shadow, 53, 13, 13, 12, "Поглощение света", "Бесшумный ночной охотник."),
            new Species("Мглодракон", Element.Shadow, 55, 14, 9, 13, "Разлом тени", "Хранитель мрачных ущелий."),
            new Species("Люцерис", Element.Light, 45, 15, 10, 14, "Солнечный венец", "Дарит свет заблудившимся."),
            new Species("Люменарх", Element.Light, 47, 16, 11, 8, "Призма", "Собирает лучи в кристаллах."),
            new Species("Аврорион", Element.Light, 49, 13, 12, 9, "Рассветное крыло", "Его крылья похожи на зарю."),
            new Species("Топевир", Element.Nature, 51, 14, 13, 10, "Токсичный цветок", "Древний болотный страж."),
            new Species("Магмокрон", Element.Flame, 53, 15, 9, 11, "Жар недр", "Панцирь покрыт лавовыми жилами."),
            new Species("Громопанцирь", Element.Spark, 55, 16, 10, 12, "Грозовая сеть", "Защищён электрическим полем."),
            new Species("Аквалорд", Element.Tide, 45, 13, 11, 13, "Водоворот", "Управляет глубокими течениями."),
            new Species("Сланцетитан", Element.Stone, 47, 14, 12, 14, "Горный разлом", "Сторожит каменные перевалы."),
            new Species("Полярис", Element.Frost, 49, 15, 13, 8, "Полярное сияние", "Летает над ледяными вершинами."),
            new Species("Клеверок", Element.Nature, 26, 7, 5, 5, "Роса", "Прячет семена в ушах."),
            new Species("Зарянка", Element.Light, 33, 10, 6, 10, "Блик крыла", "Поёт за миг до рассвета."),
            new Species("Брызгун", Element.Tide, 30, 8, 7, 8, "Всплеск", "Стучит хвостом по воде."),
            new Species("Углешип", Element.Flame, 27, 11, 8, 6, "Уголёк", "Носит тёплые угли на спине."),
            new Species("Шелкопряд", Element.Spark, 34, 9, 9, 11, "Ток нити", "Тянет нити между стеблями."),
            new Species("Глинорог", Element.Stone, 31, 7, 10, 9, "Толчок", "Спит в обломках колонн."),
            new Species("Свечник", Element.Light, 28, 10, 5, 7, "Огонёк", "Парит над древними знаками."),
            new Species("Скрипун", Element.Spark, 35, 8, 6, 5, "Щелчок", "Слышит гул подземных жил."),
            new Species("Пескохвост", Element.Stone, 32, 11, 7, 10, "Песчинки", "Зарывается в осколки плит."),
            new Species("Дымок", Element.Flame, 29, 9, 8, 8, "Дымный клык", "Засыпает у остывших печей."),
            new Species("Снегоскок", Element.Frost, 26, 7, 9, 6, "Снежок", "Оставляет парные следы."),
            new Species("Сумеречник", Element.Shadow, 33, 10, 10, 11, "Тихий взмах", "Охотится у тёмных окон."),
            new Species("Нерпик", Element.Tide, 30, 8, 5, 9, "Струя", "Ныряет под тонкий лёд."),
            new Species("Шишкин", Element.Nature, 27, 11, 6, 7, "Хвойный град", "Копит орешки под чешуёй."),
            new Species("Морозница", Element.Frost, 34, 9, 7, 5, "Холодная пыль", "Рисует узоры на стёклах."),
            new Species("Лучерог", Element.Light, 31, 7, 8, 10, "Луч рога", "Светится у входа в храм."),
            new Species("Звонок", Element.Frost, 28, 10, 9, 8, "Перезвон", "Отзывается на эхо шагов."),
            new Species("Тенелап", Element.Shadow, 35, 8, 10, 6, "Тёмный хват", "Прячется под ступенями."),
            new Species("Искрозмей", Element.Spark, 32, 11, 5, 11, "Искра дуги", "Скользит по медным рунам."),
            new Species("Звёздыш", Element.Light, 29, 9, 6, 9, "След звезды", "Следит за северным сиянием."),
            new Species("Папоротник", Element.Nature, 26, 7, 7, 7, "Листопад", "Замирает среди зарослей."),
            new Species("Капелька", Element.Tide, 33, 10, 8, 5, "Серп дождя", "Купается в брызгах водопада."),
            new Species("Омутник", Element.Tide, 30, 8, 9, 10, "Рябь", "Собирает ракушки на отмели."),
            new Species("Пенькоед", Element.Nature, 27, 11, 10, 8, "Жёлудь", "Питается трухой старых пней."),
            new Species("Ночецвет", Element.Shadow, 34, 9, 5, 6, "Сонная пыль", "Раскрывает крылья в сумерках."),
            new Species("Меднорог", Element.Flame, 31, 7, 6, 11, "Жар рога", "Греется возле рудных жил."),
            new Species("Эхолик", Element.Shadow, 28, 10, 7, 9, "Отголосок", "Повторяет последние слова эха."),
            new Species("Кремнекраб", Element.Stone, 35, 8, 8, 7, "Скол", "Щёлкает кремнем в темноте."),
            new Species("Рудозмей", Element.Stone, 32, 11, 9, 5, "Крошево", "Ищет тёплые трещины."),
            new Species("Фитилёк", Element.Flame, 29, 9, 10, 10, "Пых", "Светит хвостом в тоннелях."),
            new Species("Луговей", Element.Nature, 40, 11, 9, 8, "Венок шипов", "Засевает поля на бегу."),
            new Species("Златопёрая", Element.Light, 47, 14, 10, 13, "Ранний луч", "Оперением рассеивает туман."),
            new Species("Плотинник", Element.Tide, 44, 12, 11, 11, "Речной вал", "Отводит паводок от деревень."),
            new Species("Пеплоброн", Element.Flame, 41, 15, 12, 9, "Горн", "Плавит камни под панцирем."),
            new Species("Вольтокрыл", Element.Spark, 48, 13, 13, 14, "Сеть молний", "Ловит молнии взмахом крыльев."),
            new Species("Базальторог", Element.Stone, 45, 11, 14, 12, "Сдвиг плит", "Пробивает ходы в скалах."),
            new Species("Солнцелик", Element.Light, 42, 14, 9, 10, "Белая дуга", "Хранит свет ушедших эпох."),
            new Species("Грозоклешня", Element.Spark, 49, 12, 10, 8, "Двойной ток", "Питает разрядом механизмы руин."),
            new Species("Дюнозмей", Element.Stone, 46, 15, 11, 13, "Кварцевый вихрь", "Собирает бурю из кварца."),
            new Species("Пламеносец", Element.Flame, 43, 13, 12, 11, "Лавовый шквал", "Дышит жаром подземных рек."),
            new Species("Сугробень", Element.Frost, 40, 11, 13, 9, "Белый наст", "Одним прыжком пересекает овраг."),
            new Species("Полуночник", Element.Shadow, 47, 14, 14, 14, "Чёрный ветер", "Летает без звука даже в бурю."),
            new Species("Льдовлас", Element.Tide, 44, 12, 9, 12, "Морской гул", "Находит полыньи по звуку."),
            new Species("Кедробок", Element.Nature, 41, 15, 10, 10, "Корни гор", "На спине растут молодые кедры."),
            new Species("Северница", Element.Frost, 48, 13, 11, 8, "Крылья зимы", "Будит метели над перевалом."),
            new Species("Нимбозор", Element.Light, 45, 11, 12, 13, "Золотой круг", "Проводит путников сквозь пургу."),
            new Species("Ледозвон", Element.Frost, 42, 14, 13, 11, "Хрустальный хор", "Его песня сковывает воду."),
            new Species("Мракокраб", Element.Shadow, 49, 12, 14, 9, "Плен теней", "Смыкает клешни вокруг света."),
            new Species("Громовержец", Element.Spark, 46, 15, 9, 14, "Грозовое кольцо", "Свивает кольца из молний."),
            new Species("Кометар", Element.Light, 43, 13, 10, 12, "Падение кометы", "Уносит свет за горизонт."),
            new Species("Чащегрив", Element.Nature, 40, 11, 11, 10, "Дыхание чащи", "Ведёт стаю по запаху мха."),
            new Species("Ливнекрыл", Element.Tide, 47, 14, 12, 8, "Водяное перо", "Перелетает через ливни."),
            new Species("Речной страж", Element.Tide, 44, 12, 13, 13, "Каскад", "Сдерживает течение хвостом."),
            new Species("Дубощит", Element.Nature, 41, 15, 14, 11, "Гул дубрав", "Защищает гнёзда в дуплах."),
            new Species("Бархатница", Element.Shadow, 48, 13, 9, 9, "Лунная завеса", "Путает следы тёмной пыльцой."),
            new Species("Кузнец гор", Element.Flame, 45, 11, 10, 14, "Огненный таран", "Куёт доспехи ударами рогов."),
            new Species("Глубинник", Element.Shadow, 42, 14, 11, 12, "Зов глубин", "Запоминает голоса пещеры."),
            new Species("Геодон", Element.Stone, 49, 12, 12, 10, "Каменный зажим", "Выращивает жеоды на клешнях."),
            new Species("Обсидианец", Element.Stone, 46, 15, 13, 8, "Лезвия недр", "Сбрасывает стеклянную чешую."),
            new Species("Вулканар", Element.Flame, 43, 13, 14, 13, "Сердце вулкана", "Пробуждает спящие вулканы.")
        };
        public static string ElementName(Element e)
        {
            switch(e) { case Element.Nature:return "Природа"; case Element.Flame:return "Огонь"; case Element.Tide:return "Вода"; case Element.Stone:return "Камень"; case Element.Frost:return "Лёд"; case Element.Shadow:return "Тень"; case Element.Light:return "Свет"; default:return "Разряд"; }
        }
        public static float Multiplier(Element a, Element d)
        {
            if ((a==Element.Frost && (d==Element.Nature||d==Element.Tide))||(a==Element.Flame&&d==Element.Frost)||(a==Element.Light&&d==Element.Shadow)||(a==Element.Shadow&&d==Element.Light))return 1.5f;
            if ((a==Element.Frost&&d==Element.Flame)||(a==Element.Nature&&d==Element.Frost)||(a==Element.Shadow&&d==Element.Shadow)||(a==Element.Light&&d==Element.Light))return .65f;
            if ((a==Element.Flame && d==Element.Nature) || (a==Element.Nature && (d==Element.Tide || d==Element.Stone)) || (a==Element.Tide && (d==Element.Flame || d==Element.Stone)) || (a==Element.Stone && (d==Element.Flame || d==Element.Spark)) || (a==Element.Spark && d==Element.Tide)) return 1.5f;
            if ((a==Element.Nature && d==Element.Flame) || (a==Element.Flame && (d==Element.Tide || d==Element.Stone)) || (a==Element.Tide && d==Element.Nature) || (a==Element.Stone && d==Element.Nature) || (a==Element.Spark && d==Element.Stone)) return .65f;
            return 1f;
        }
        public static int Damage(Creature a, Creature d, bool skill, bool guard, int roll)
        {
            float baseD = 4 + a.Data.Attack + a.Level*2 - (d.Data.Defense + d.Level)*.55f;
            float m = skill ? 1.35f*Multiplier(a.Data.Type,d.Data.Type) : .8f;
            return Mathf.Max(1, Mathf.RoundToInt((baseD+Mathf.Clamp(roll,-2,2))*m*(guard ? .5f : 1f)));
        }
        public static bool IsEvolved(int id) => (id>=6&&id<12)||(id>=24&&id<30)||(id>=45&&id<60)||id>=90;
        public static int EvolutionLevel(int id){
            if(id>=60&&id<90)return newLevels[(id-60)/5]+(id%5);
            return id<6?8:id>=12&&id<18?10:id>=30&&id<45?14:0;
        }
        static readonly int[] newLevels={8,12,15,18,10,11};
        public static int Evolution(int id,int level) => id>=60&&id<90&&level>=EvolutionLevel(id)?id+30: id>=0 && id<6 && level>=8 ? id+6 : id>=12 && id<18 && level>=10 ? id+12 : id>=30&&id<45&&level>=14 ? id+15 : id;
        public static float CaptureChance(Creature c) => CaptureChance(c,c.HP);
        public static float CaptureChance(Creature c,int hp) => Mathf.Clamp(.17f + .72f*(1f-hp/(float)c.MaxHP) - c.Level*.012f, .08f, .88f);
    }
    [Serializable] public sealed class Creature
    {
        public bool Rare;
        public string DisplayName=>(Rare?"★ ":"")+Data.Name;
        public int lineage; public int SpeciesId, Level=1, XP, HP, Energy=10;
        public Species Data => Rules.Dex[SpeciesId];
        public int MaxHP => Data.HP + Level*4 + lineage;
        public int NextXP => 12+Level*8;
        public Creature(int id,int level) { SpeciesId=id; Level=level; Heal(); }
        public void Heal() { HP=MaxHP; Energy=10; }
        public bool TryEvolve() { int id=Rules.Evolution(SpeciesId,Level); if(id==SpeciesId)return false; int oldMax=MaxHP; SpeciesId=id; HP=Mathf.Min(MaxHP,HP+MaxHP-oldMax); return true; }
        public bool Gain(int xp)
        {
            XP+=xp; bool grew=false;
            while(XP>=NextXP && Level<50) { XP-=NextXP; Level++; HP=Mathf.Min(MaxHP,HP+4); grew=true; }
            return grew;
        }
    }
}
