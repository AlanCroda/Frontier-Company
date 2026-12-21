using System;
using System.Collections.Generic;
using System.Linq;

namespace Frontier
{
    public sealed class Site
    {
        public int X, Y, Good, Owner = -1, Level, Stock, Cargo, ETA, Delay;
        public bool Rich;
        public int Yield => Level * (Rich ? 3 : 2);
        public int Cost => Level == 0 ? (Rich ? 125 : 85) : 115;
        public int Value => Level == 0 ? 0 : (Rich ? 100 : 68) + (Level-1)*90;
    }

    public sealed class Firm
    {
        public int Cash = 360, Standing, Mills, Smiths, Output, Last, Credit;
        public int[] Stock = { 12, 4, 4, 0, 0 };
        public Site Port;
        public bool Bought;
    }

    public sealed class Expedition
    {
        public const int Limit = 72;
        public static readonly string[] Goods = { "Grain", "Timber", "Ore", "Iron", "Tools" };
        public static readonly string[] Names = { "Meridian", "Red Gull", "Blue Salt" };
        readonly int[] basis = {5,8,7,14,32};
        readonly Random rng;
        public readonly int Seed;
        public readonly List<Site> Map = new List<Site>();
        public Firm[] Firms = {new Firm(),new Firm(),new Firm()};
        public Firm Me => Firms[0];
        public int[] Sea = new int[5], Island = new int[5], Flow = new int[5];
        public bool[] Auto = {true,true,true,true,true};
        public int Shock = -1;
        public int Turn, Order, Boom, Needed, DebtDue;
        public string End, News = "Choose a hex to found your free port.", Report = "";
        public bool Started => Me.Port != null;

        public Expedition(int seed)
        {
            Seed = seed;
            rng = new Random(seed);
            for(int y=-3;y<=3;y++)
            for(int x=-4;x<=4;x++)
            {
                double d = Math.Pow((x + (y&1)*.5)/4.6,2)+y*y/12.0;
                if(d < .8+rng.NextDouble()*.4)
                    Map.Add(new Site {X=x,Y=y,Good=rng.Next(3),Rich=rng.Next(6)==0});
            }
            for(int i=1;i<=2;i++)
            {
                var s=Map.First(t=>t.X==(i==1?-3:3) && t.Y==0);
                s.Good=i;
                Found(i,s);
            }
            Map.First(t=>t.X==0 && t.Y==0).Good=0;
            Market();
        }

        public void Found(int i, Site s)
        {
            if(s.Owner>=0 || Firms[i].Port!=null) return;
            Firms[i].Port=s;
            s.Owner=i;
            s.Level=1;
            if(i==0) News="Port founded. Add a grain field and export your surplus.";
        }

        public int Distance(int i,Site s)
        {
            var p=Firms[i].Port;
            int y=Math.Abs(p.Y-s.Y);
            return Math.Max(y,(Math.Abs(2*(p.X-s.X)+(p.Y&1)-(s.Y&1))+y)/2);
        }
        public int Delay(int i,Site s) => 1+Distance(i,s)/3;
        public int Sites(int i) => Map.Count(s=>s.Owner==i);
        public int Reserve(int i,int g)
        {
            var f=Firms[i];
            return g==0 ? 2*(1+Sites(i)/3) : g==1 ? f.Mills+f.Smiths :
                g==2 ? f.Mills : g==3 ? f.Smiths : 0;
        }
        public int Stock(int i,int g) => Firms[i].Stock[g]+Map.Where(s=>s.Owner==i && s.Good==g).Sum(s=>s.Stock+s.Cargo);
        public int Value(int i)
        {
            var f=Firms[i];
            return f.Cash-f.Credit+Map.Where(s=>s.Owner==i).Sum(s=>s.Value)+
                f.Mills*100+f.Smiths*120+Enumerable.Range(0,5).Sum(g=>Stock(i,g)*basis[g]*3/4);
        }
        public int Fee(int count) => Math.Max(0,count-8)*Math.Max(0,count-8);
        public int Overhead(int i) => Fee(Sites(i));
        public void Close(Site s)
        {
            if(s.Owner!=0 || s==Me.Port) return;
            Me.Cash+=s.Value/2;
            s.Owner=-1;
            s.Level=s.Stock=s.Cargo=s.ETA=0;
        }
        public int Buyout(int i) => Math.Max(200,Value(i)*2/3);
        public int Share => 100*Me.Output/Math.Max(1,Firms.Sum(f=>f.Output));
        public bool Independent => Turn>=36 && Share>=50 && Me.Stock[0]>=12 && Me.Stock[4]>=6;
        public void Declare()
        {
            if(Independent && End==null) End="Victory  /  Independent island";
        }
        public void Acquire(int i)
        {
            var f=Firms[i];
            if(i==0 || Turn>=48 || f.Bought || Me.Cash<Buyout(i) || End!=null) return;
            Me.Cash-=Buyout(i);
            f.Bought=true;
            foreach(var s in Map.Where(t=>t.Owner==i)) s.Owner=0;
            for(int g=0;g<5;g++) { Me.Stock[g]+=f.Stock[g]; f.Stock[g]=0; }
            Me.Mills+=f.Mills;
            Me.Smiths+=f.Smiths;
            if(Firms.Skip(1).All(t=>t.Bought)) End="Victory  /  All charters acquired";
        }
        public void Build(int i,Site s)
        {
            var f=Firms[i];
            if(f.Port==null || s.Level>=2 || (s.Owner!=-1 && s.Owner!=i) || f.Cash<s.Cost) return;
            f.Cash-=s.Cost;
            s.Level++;
            s.Owner=i;
        }
        public void Factory(int i,bool forge)
        {
            var f=Firms[i];
            int cost=forge?150:125;
            if(f.Cash<cost) return;
            f.Cash-=cost;
            if(forge) f.Smiths++; else f.Mills++;
        }
        public int Bid(int g) => Math.Max(Sea[g]-2, Island[g]-1);
        public int Ask(int g) => Math.Max(Bid(g)+2,Math.Min(Sea[g]+2, Island[g]+1));
        public void Trade(int i,int g,int n)
        {
            var f=Firms[i];
            if(n>0) n=Math.Min(n,Math.Max(0,f.Cash/Ask(g)));
            else n=Math.Max(n,-f.Stock[g]);
            f.Cash-=n*(n>0?Ask(g):Bid(g));
            f.Stock[g]+=n;
            Flow[g]+=n;
        }
        public int Reward => Needed*basis[Order]/2;
        public void Deliver()
        {
            if(Me.Stock[Order]<Needed || Needed==0) return;
            Me.Stock[Order]-=Needed;
            Me.Cash+=Reward;
            Me.Standing+=10;
            Needed=0;
        }
        public void Borrow()
        {
            if(Me.Credit!=0 || Turn>Limit-8) return;
            Me.Cash+=120;
            Me.Credit=155;
            DebtDue=Turn+8;
        }
        void Market()
        {
            Boom=rng.Next(5);
            Shock=Turn==0 ? -1 : (Boom+rng.Next(1,5))%5;
            Order=rng.Next(5);
            Needed=Order==4?5:Order==3?9:16;
            for(int g=0;g<5;g++)
                Sea[g]=basis[g]*(rng.Next(90,116)+(Boom==g?50:Shock==g?-35:0))/100;
            Quote();
        }
        void Quote()
        {
            for(int g=0;g<5;g++)
            {
                int pressure=Math.Max(-50,Math.Min(45,Flow[g]*2));
                Island[g]=Math.Max(2,basis[g]*(110+pressure+(Shock==g?-28:0))/100);
                Flow[g]=Flow[g]/2;
            }
        }
        void Rival(int i)
        {
            var f=Firms[i];
            if(Turn%4!=1 || f.Cash<150 || Sites(i)>=11) return;
            var target=Map.Where(t=>t.Owner<0).OrderByDescending(t=>
                (t.Rich?4:0)+Bid(t.Good)-Distance(i,t)+(t.Good==0 && Stock(i,0)<5?10:0)+rng.Next(4)).FirstOrDefault();
            if(target!=null) Build(i,target);
        }
        void Ship(Site s)
        {
            var f=Firms[s.Owner];
            int g=s.Good;
            f.Output+=s.Yield;
            if(f.Port==s) { f.Stock[g]+=s.Yield; return; }
            s.Stock+=s.Yield;
            if(s.ETA>0 && --s.ETA==0)
            {
                f.Stock[g]+=s.Cargo;
                s.Cargo=0;
            }
            if(s.ETA==0)
            {
                s.Cargo=s.Stock;
                s.Stock=0;
                s.Delay=s.ETA=Delay(s.Owner,s);
                f.Cash-=s.Delay;
            }
        }
        void Operate(int i)
        {
            var f=Firms[i];
            int[] a=f.Stock;
            int food=1+Sites(i)/3;
            f.Cash-=Sites(i)*4+Overhead(i)+2*(f.Mills+f.Smiths);
            int shortage=Math.Max(0,food-a[0]);
            f.Cash-=shortage*(Ask(0)+3);
            Flow[0]+=shortage;
            a[0]=Math.Max(0,a[0]-food);
            int bars=Math.Min(f.Mills,Math.Min(a[1],a[2]));
            a[1]-=bars; a[2]-=bars; a[3]+=2*bars;
            int tools=Math.Min(f.Smiths,Math.Min(a[1],a[3]));
            a[1]-=tools; a[3]-=tools; a[4]+=tools;
            f.Output+=bars+tools*2;
            if(i==0)
                Report=$"Grain used {food}   /   Emergency imports {shortage}   /   Iron +{2*bars}   /   Tools +{tools}";
            else if(Turn%6==0 && shortage==0) f.Standing+=rng.Next(3,8);
            for(int g=0;g<5;g++)
                if(i!=0 || Auto[g]) Trade(i,g,-Math.Max(0,a[g]-Reserve(i,g)));
        }
        public void Tick()
        {
            if(End!=null || !Started) return;
            Turn++;
            int before=Me.Cash;
            for(int i=1;i<=2;i++) if(!Firms[i].Bought) Rival(i);
            foreach(var s in Map) if(s.Owner>=0) Ship(s);
            for(int i=0;i<3;i++) if(!Firms[i].Bought) Operate(i);
            if(Me.Credit>0 && Turn>=DebtDue) { Me.Cash-=Me.Credit; Me.Credit=0; }
            Me.Last=Me.Cash-before;
            News="Dispatches complete. Review stores before the next sailing.";
            if(Turn%6==0)
            {
                Market();
                var vein=Map.Where(s=>!s.Rich && s.Owner<0).OrderBy(s=>rng.Next()).FirstOrDefault();
                News="New Crown order. Overseas demand surges for "+Goods[Boom]+".";
                if(vein!=null) { vein.Rich=true; News+=" Rich "+Goods[vein.Good]+" discovered."; }
            }
            else Quote();
            if(Me.Cash < -100) End="Defeat  /  Insolvent";
            else if(Turn==Limit)
            {
                var rivals=Enumerable.Range(1,2).Where(i=>!Firms[i].Bought).ToArray();
                if(Me.Standing>=80 && rivals.All(i=>Me.Standing>Firms[i].Standing))
                    End="Victory  /  Governing charter";
                else if(rivals.All(i=>Value(0)>Value(i))) End="Victory  /  Highest valuation";
                else End="Defeat  /  Charter expired";
            }
        }
    }
}
