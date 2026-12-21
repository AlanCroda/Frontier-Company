using System;
using System.Collections.Generic;
using System.Linq;

namespace Frontier
{
    [Serializable]
    public class Site
    {
        public int X, Y, Good, Town=-1, Level=1;
        public bool Rich, Idle, Worked;
        public int Yield => (Rich?3:2)+Level-1;
        public int Cost => Rich?14:10;
        public int Distance(Site b)
        {
            int dy=Math.Abs(Y-b.Y);
            return Math.Max(dy,(Math.Abs(2*(X-b.X)+(Y&1)-(b.Y&1))+dy)/2);
        }
    }

    [Serializable]
    public class Town
    {
        public int Priority=-1;
        public int Id, Home, Owner, People=6, Wage=1, Road, Staff, Rent, Sales, Purchases, Payroll, Hunger, Move;
        public int[] Stock=new int[15], Shops=new int[15], Made=new int[15], Need=new int[15];
        public bool[] Hold=new bool[15], Idle=new bool[15];
        public string Name;
        public int Food => (People+3)/4;
        public int Capacity => Road==0?3:7;
        public int Net => Sales-Purchases-Payroll-Rent;
    }

    [Serializable]
    public class Wagon
    {
        public int From, To, Good, Count, Left, Duration;
    }

    [Serializable]
    public class Firm
    {
        public int Cash=68, Port=-1, Standing, Ships, Output, Last, Loan, Due, Origin;
        public bool Out;
    }

    [Serializable]
    public partial class Expedition
    {
        public const int Limit=48, Beats=25, Count=15;
        public static readonly string[] Names={"Meridian","Red Gull","Iron Bell","Blue Salt"};
        public static readonly string[] Roles={"Your company","Expansionist","Industrialist","Merchant"};
        public static readonly string[] Origins={"Merchants","Prospectors","Artisans","Settlers"};
        public static readonly string[] Benefits={"Two extra ship slots each month","Save 3 coins per extraction site","Save 5 coins per workshop","Each town starts with two extra workers"};
        public static readonly string[] Goods={"Grain","Timber","Ore","Coal","Flax","Flour","Planks","Charcoal","Linen","Iron","Provisions","Tools","Furniture","Clothing","Machinery"};
        public static readonly int[] Base={2,2,3,2,2,4,4,4,4,7,6,12,8,7,18};
        public static readonly int[] A={-1,-1,-1,-1,-1,0,1,1,4,2,5,9,6,8,11};
        public static readonly int[] B={-1,-1,-1,-1,-1,-1,-1,-1,-1,7,-1,6,6,-1,9};
        public int Seed, Month, Beat, Boom, Slump, Order, Quantity, Version=2;
        public string End="", News="", TradeLog="No trades yet";
        public List<Site> Map=new List<Site>();
        public List<Town> Towns=new List<Town>();
        public List<Wagon> Routes=new List<Wagon>();
        public List<string> Journal=new List<string>();
        public Firm[] Firms={new Firm(),new Firm(),new Firm(),new Firm()};
        public Firm Me=>Firms[0];
        public bool Started=>Me.Port>=0;
        public bool Finished=>!string.IsNullOrEmpty(End);
        public IEnumerable<Town> Live=>Towns.Where(t=>t.Owner>=0);
        public IEnumerable<Town> Owned(int i)=>Towns.Where(t=>t.Owner==i);
        public IEnumerable<Site> Land(Town t)=>Map.Where(s=>s.Town==t.Id);
        public Site Center(Town t)=>Map[t.Home];
        public Town Hub(int i)=>Towns[Firms[i].Port];
        public int Staffed(Town t)=>Land(t).Count(s=>!s.Idle)+Range.Where(g=>!t.Idle[g]).Sum(g=>t.Shops[g]);
        public static IEnumerable<int> Range=>Enumerable.Range(0,Count);
        public int Freight(int i)=>(Firms[i].Origin==0?7:5)+2*Math.Max(0,Owned(i).Count()-1);
        public int BuildCost(int i,Site s)=>s.Cost-(Firms[i].Origin==1?3:0);
        public int ShopCost(int i,int g)=>10+Base[g]-(Firms[i].Origin==2?5:0);
        public int Share=>100*Me.Output/Math.Max(1,Firms.Sum(f=>f.Output));
        public int Value(int i)=>Firms[i].Cash-Firms[i].Loan+Owned(i).Sum(t=>
            12+Land(t).Sum(s=>s.Level*6)+t.Road*8+t.Shops.Sum()*8+
            Range.Sum(g=>Base[g]*t.Stock[g])/3);
        public int Buyout(int i)=>Math.Max(24,Value(i)/3+Month/2);
        public bool Independent=>Started && Month>=24 && Share>=40 && Owned(0).Count()>=3 &&
            Owned(0).All(t=>t.Hunger==0) && Hub(0).Stock[10]>=3 && Hub(0).Stock[11]>=2;

        public Expedition(int seed)
        {
            Seed=seed;
            var rng=new Random(seed);
            for(int y=-5;y<=5;y++)
            for(int x=-7;x<=7;x++)
            {
                double d=Math.Pow((x+(y&1)*.5)/7.6,2)+y*y/29.0;
                if(d<.82+rng.NextDouble()*.36)
                    Map.Add(new Site { X=x,Y=y,Good=rng.Next(5),Rich=rng.Next(6)==0 });
            }
            int[] xs={0,-5,5,0},ys={0,0,0,-4};
            for(int i=0;i<4;i++)
            {
                var s=Map.First(h=>h.X==xs[i] && h.Y==ys[i]);
                s.Good=i==3?4:i;
                int g=0;
                foreach(var n in Map.Where(h=>h.Distance(s)==1)) n.Good=g++%5;
                if(i==0) continue;
                Firms[i].Origin=i%3==0?0:i;
                Found(i,s);
            }
            Forecast();
            News="Choose a background and click a free hex to settle.";
        }

        public void Log(string text)
        {
            News=text;
            Journal.Insert(0,$"M{Month+1}   {text}");
            if(Journal.Count>20) Journal.RemoveAt(20);
        }
        public bool CanFound(int i,Site s)=>s.Town<0 && Live.All(t=>s.Distance(Center(t))>=3)
            && (Firms[i].Port<0 || (Firms[i].Cash>=24 && Owned(i).Count()<5));
        public Town Nearby(int i, Site s)=>Owned(i).Where(t=>s.Distance(Center(t))<=2)
            .OrderBy(t=>s.Distance(Center(t))).FirstOrDefault();

        public void Found(int i,Site s)
        {
            if(!CanFound(i,s)) return;
            var f=Firms[i];
            bool first=f.Port<0;
            var t=new Town { Id=Towns.Count,Owner=i,Home=Map.IndexOf(s),People=(first?6:4)+(f.Origin==3?2:0) };
            t.Name=(first?Names[i]:new[]{"Hearth","Pine","Stone","Ash","Vale"}[s.Good]+"wick "+(t.Id+1));
            if(first)
            {
                f.Port=t.Id;
                f.Ships=Freight(i);
                t.Stock[1]=2;
                t.Stock[2]=1;
            }
            else f.Cash-=24;
            t.Stock[0]=first?6:3;
            s.Town=t.Id;
            Towns.Add(t);
            if(i==0) Log(t.Name+" founded. Claim nearby fields to feed the workforce.");
        }

        public void Claim(int i,Site s)
        {
            var t=Nearby(i,s);
            if(t==null || s.Town>=0 || Firms[i].Cash<BuildCost(i,s)) return;
            Firms[i].Cash-=BuildCost(i,s);
            s.Town=t.Id;
        }
        public void Workshop(Town t,int g)
        {
            var f=Firms[t.Owner];
            if(g<5 || f.Cash<ShopCost(t.Owner,g)) return;
            f.Cash-=ShopCost(t.Owner,g);
            t.Shops[g]++;
        }
        public void Acquire(int i)
        {
            if(i==0 || !Started || Month>=34 || Firms[i].Out || Me.Cash<Buyout(i)) return;
            Me.Cash-=Buyout(i);
            Firms[i].Out=true;
            foreach(var t in Owned(i).ToArray()) t.Owner=0;
            Log(Names[i]+" has joined Meridian.");
            if(Firms.Skip(1).All(f=>f.Out)) End="Victory / All charters acquired";
        }
        public void Declare()
        {
            if(Independent) End="Victory / Independent island";
        }
        public void Deliver(Town t)
        {
            if(Quantity==0 || t.Owner!=0 || t.Stock[Order]<Quantity) return;
            t.Stock[Order]-=Quantity;
            Me.Cash+=Reward;
            Quantity=0;
            Me.Standing+=2;
            Log("Crown order delivered. Standing +2.");
        }
        public int Reward=>Quantity*Base[Order]/2;
        public void Borrow()
        {
            if(Me.Loan!=0 || Month>42) return;
            Me.Cash+=18; Me.Loan=23; Me.Due=Month+6;
        }
        public void Advance()
        {
            if(!Started || Finished) return;
            Beat++;
            foreach(var w in Routes.ToArray())
                if(--w.Left==0)
                {
                    Towns[w.To].Stock[w.Good]+=w.Count;
                    Routes.Remove(w);
                }
            if(Beat==1) for(int i=1;i<4;i++) if(!Firms[i].Out) Rival(i);
            if(Beat==5) foreach(var t in Live) Harvest(t);
            if(Beat==12) foreach(var t in Live) Process(t);
            if(Beat==16) Dispatch();
            if(Beat<Beats) return;
            Beat=0;
            Settle();
            Month++;
            if(Me.Loan>0 && Month>=Me.Due) { Me.Cash-=Me.Loan; Me.Loan=0; }
            if(Me.Cash < -12) End="Defeat / Insolvent";
            else if(Month==Limit)
            {
                var rivals=Enumerable.Range(1,3).Where(i=>!Firms[i].Out).ToArray();
                if(Me.Standing>=12 && rivals.All(i=>Me.Standing>Firms[i].Standing)) End="Victory / Governing charter";
                else if(rivals.All(i=>Value(0)>Value(i))) End="Victory / Highest valuation";
                else End="Defeat / Charter expired";
            }
            else if(Month%4==0) Forecast();
        }
        public void Tick()
        {
            int m=Month;
            if(Started) while(!Finished && Month==m) Advance();
        }
    }
}
