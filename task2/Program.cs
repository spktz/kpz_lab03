using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace task2
{
    public abstract class Hero
    {
        public abstract string GetDescription();
        public abstract int GetPower();
    }

    public class Warrior : Hero
    {
        public override string GetDescription() => "Воїн";
        public override int GetPower() => 10;
    }

    public class Mage : Hero
    {
        public override string GetDescription() => "Маг";
        public override int GetPower() => 8;
    }

    public class Palladin : Hero
    {
        public override string GetDescription() => "Паладiн";
        public override int GetPower() => 12;
    }

    public abstract class InventoryDecorator : Hero
    {
        protected Hero _hero;
        public InventoryDecorator(Hero hero) => _hero = hero;
    }

    public class Sword : InventoryDecorator
    {
        public Sword(Hero hero) : base(hero) { }
        public override string GetDescription() => _hero.GetDescription() + "\n  - Меч";
        public override int GetPower() => _hero.GetPower() + 5;
    }

    public class Armor : InventoryDecorator
    {
        public Armor(Hero hero) : base(hero) { }

        public override string GetDescription() => _hero.GetDescription() + "\n  - Важкі обладунки";
        public override int GetPower() => _hero.GetPower() + 10;
    }

    public class Ring : InventoryDecorator
    {
        public Ring(Hero hero) : base(hero) { }

        public override string GetDescription() => _hero.GetDescription() + "\n  - Кільце Сили";
        public override int GetPower() => _hero.GetPower() + 15;
    }

    class Program
    {
        static void Info(Hero hero)
        {
            Console.WriteLine("Персонаж:");
            string description = hero.GetDescription();

            var parts = description.Split('\n');

            Console.WriteLine($"Герой: {parts[0].Trim()}");

            if (parts.Length > 1)
            {
                Console.WriteLine("Інвентар:");
                for (int i = 1; i < parts.Length; i++)
                {
                    Console.WriteLine(parts[i].Trim());
                }
            }
            Console.WriteLine($"Очки сили: {hero.GetPower()}");
            Console.WriteLine("--------------");
        }

        static void Main(string[] args)
        {
            Hero wHero = new Warrior();
            wHero = new Sword(wHero);
            wHero = new Armor(wHero);
            Info(wHero);

            Hero mHero = new Mage();
            mHero = new Armor(mHero);
            mHero = new Ring(mHero);
            Info(mHero);

            Hero pHero = new Palladin();
            pHero = new Armor(pHero);
            pHero = new Sword(pHero);
            pHero = new Ring(pHero);
            Info(pHero);
        }
    }
}
