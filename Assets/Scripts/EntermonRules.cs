using System;
using UnityEngine;

namespace Entermon
{
    public enum Element { Nature, Flame, Tide, Stone, Spark }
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
            new Species("Люмирана", Element.Tide, 46, 15, 9, 12, "Лунная волна", "Светится на дне безлунного озера.")
        };
        public static string ElementName(Element e)
        {
            switch(e) { case Element.Nature:return "Природа"; case Element.Flame:return "Огонь"; case Element.Tide:return "Вода"; case Element.Stone:return "Камень"; default:return "Разряд"; }
        }
        public static float Multiplier(Element a, Element d)
        {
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
        public static bool IsEvolved(int id) => (id>=6&&id<12)||id>=24;
        public static int Evolution(int id,int level) => id>=0 && id<6 && level>=8 ? id+6 : id>=12 && id<18 && level>=10 ? id+12 : id;
        public static float CaptureChance(Creature c) => Mathf.Clamp(.17f + .72f*(1f-c.HP/(float)c.MaxHP) - c.Level*.012f, .08f, .88f);
    }
    [Serializable] public sealed class Creature
    {
        public int SpeciesId, Level=1, XP, HP, Energy=10;
        public Species Data => Rules.Dex[SpeciesId];
        public int MaxHP => Data.HP + Level*4;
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
