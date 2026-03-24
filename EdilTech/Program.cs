using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdilTech
{
    abstract class VanoImmobiliare
    {
        public string NomeVano { get; set; }
        public int CostoMq { get; set; }
        public int CostoBm { get; set; }

        public VanoImmobiliare(string nome, int costoMq, int costoBattiscopa)
        {
            NomeVano = nome;
            CostoMq = costoMq;
            CostoBm = costoBattiscopa;
        }

        public abstract double CalcolaArea();
        public abstract double CalcolaPerimetro();

        public int CalcolaCostoTotale()
        {
            return (int)CalcolaArea() * CostoMq +
                   (int)CalcolaPerimetro() * CostoBm;
        }

        public virtual void StampaPreventivo()
        {
            Console.WriteLine($"--- {NomeVano} ---");
            Console.WriteLine($"Area: {CalcolaArea()} mq");
            Console.WriteLine($"Perimetro: {CalcolaPerimetro()} m");
            Console.WriteLine($"Costo Totale: {CalcolaCostoTotale()}");
            Console.WriteLine();
        }
    }
    class StanzaRettangolare : VanoImmobiliare
    {
        public double Base { get; set; }
        public double Altezza { get; set; }

        public StanzaRettangolare(string nome, int costoMq, int costoBattiscopa, double b, double h) : base(nome, costoMq, costoBattiscopa)
        {
            Base = b;
            Altezza = h;
        }

        public override double CalcolaArea()
        {
            return Base * Altezza;
        }

        public override double CalcolaPerimetro()
        {
            return 2 * (Base + Altezza);
        }
    }
    class StanzaTriangolare : VanoImmobiliare
    {
        public double Base { get; set; }
        public double Altezza { get; set; }

        public StanzaTriangolare(string nome, int costoMq, int costoBattiscopa, double b, double h) : base(nome, costoMq, costoBattiscopa)
        {
            Base = b;
            Altezza = h;
        }

        public override double CalcolaArea()
        {
            return (Base * Altezza) / 2;
        }

        public override double CalcolaPerimetro()
        {
            double ipotenusa = Math.Sqrt(Base * Base + Altezza * Altezza);
            return Base + Altezza + ipotenusa;
        }
    }
    class StanzaCircolare : VanoImmobiliare
    {
        public double Raggio { get; set; }

        public StanzaCircolare(string nome, int costoMq, int costoBattiscopa, double r) : base(nome, costoMq, costoBattiscopa)
        {
            Raggio = r;
        }

        public override double CalcolaArea()
        {
            return Math.Floor(Math.PI * Raggio * Raggio);
        }

        public override double CalcolaPerimetro()
        {
            return Math.Floor(2 * Math.PI * Raggio);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<VanoImmobiliare> appartamento = new List<VanoImmobiliare>();
            int costoMq = 30;
            int costoBattiscopa = 5;

            appartamento.Add(new StanzaRettangolare("Salone", costoMq, costoBattiscopa, 6, 8));
            appartamento.Add(new StanzaTriangolare("Sottoscala", costoMq, costoBattiscopa, 3, 4));
            appartamento.Add(new StanzaCircolare("Ingresso", costoMq, costoBattiscopa, 2.5));

            int totale = 0;

            foreach (var vano in appartamento)
            {
                vano.StampaPreventivo();
                totale += vano.CalcolaCostoTotale();
            }

            Console.WriteLine("=================================");
            Console.WriteLine($"Totale Complessivo: {totale}");
        }
    }
}