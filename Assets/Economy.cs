using System;
using System.Linq;

namespace Frontier
{
    public partial class Expedition
    {
        public int[] Sea=new int[Count], Price=(int[])Base.Clone(), Supply=new int[Count], Demand=new int[Count];
        public int[] History=new int[Count*(Limit+1)], Exported=new int[Count];
        public const int Storage=12;
        // A chart has a persistent export specialty and a well-supplied foreign industry.
        public int Specialty=>Seed%3;
        public string SpecialtyName=>new[]{"Food & textiles","Timber & furniture","Metals & tools"}[Specialty];
        int Sector(int g)
        {
            if(g==1 || g==6 || g==7 || g==12) return 1;
            return g==2 || g==3 || g==9 || g==11 || g==14?2:0;
        }
        public int[] Profit=new int[Limit];

        void Forecast()
        {
            var rng=new Random(Seed+Month*739);
            Boom=rng.Next(Count);
            Slump=(Boom+1+rng.Next(Count-1))%Count;
            Order=rng.Next(5,14);
            Quantity=Base[Order]>=7?2:4;
            foreach(int g in Range)
            {
                Sea[g]=Math.Max(1,Base[g]+(Specialty==Sector(g)?1:-1)+rng.Next(-1,2)+(g==Boom?Base[g]:g==Slump?-Base[g]/2:0));
                if(Month==0) History[g]=Price[g];
            }
            var vein=Map.Where(s=>s.Town<0 && !s.Rich).OrderBy(s=>rng.Next()).FirstOrDefault();
            if(vein!=null) vein.Rich=true;
            Log($"Ships seek {Goods[Boom]}. {Goods[Slump]} slumps. New rich deposit: {(vein==null?"none":Goods[vein.Good])}.");
        }
        public int Fuel(Town t)=>t.Stock[7]>0?7:3;
        public int Second(Town t,int g)=>g==9?Fuel(t):B[g];
        public int Keep(Town t,int g)
        {
            int reserve=g==0?t.Food:g==10 && !t.Hold[10] && t.Stock[0]<t.Food?1:0;
            if(g==(Month%2==0?12:13) && t.People>=5 && !t.Hold[g]) reserve=1;
            for(int j=5;j<Count;j++)
            {
                if(t.Idle[j]) continue;
                if(A[j]==g) reserve+=t.Shops[j];
                if(Second(t,j)==g) reserve+=t.Shops[j];
            }
            return reserve;
        }
        public int Local(Town t,int g)=>Math.Max(1,Price[g]+Math.Sign(Keep(t,g)-t.Stock[g]));
        public int Stock(int i,int g)=>Owned(i).Sum(t=>t.Stock[g])+Routes.Where(w=>w.Good==g && Towns[w.From].Owner==i).Sum(w=>w.Count);
        public int Bid(int g)=>Math.Max(1,Sea[g]-1-Exported[g]/3);
        public int Ask(int g)=>Sea[g]+2;
        public void Overseas(int g,bool buy)
        {
            if(!Started || Me.Ships==0) return;
            var t=Hub(0);
            if(buy)
            {
                if(Me.Cash<Ask(g) || t.Stock[g]+Transit(t,g)>=Storage) return;
                Me.Cash-=Ask(g); t.Stock[g]++;
            }
            else
            {
                if(t.Stock[g]<1) return;
                Me.Cash+=Bid(g); t.Stock[g]--; Exported[g]++;
            }
            Me.Ships--;
        }
        void Harvest(Town t)
        {
            t.Staff=0;
            Array.Clear(t.Made,0,Count);
            foreach(var s in Land(t))
            {
                s.Worked=!s.Idle && t.Staff<t.People && t.Stock[s.Good]+Transit(t,s.Good)+s.Yield<=Storage;
                if(!s.Worked) continue;
                t.Staff++;
                int n=s.Yield;
                if(!t.Hold[14] && t.Stock[s.Good]+Transit(t,s.Good)+n+2<=Storage && t.Stock[14]>0 && Month%3==0) { n+=2; t.Stock[14]--; }
                else if(!t.Hold[11] && t.Stock[s.Good]+Transit(t,s.Good)+n<Storage && t.Stock[11]>0 && Month%2==0) { n++; t.Stock[11]--; }
                t.Stock[s.Good]+=n;
                t.Made[s.Good]+=n;
                Firms[t.Owner].Output+=n;
            }
        }
        void Process(Town t)
        {
            for(int g=5;g<Count;g++)
            {
                if(t.Idle[g]) continue;
                for(int n=0;n<t.Shops[g] && t.Staff<t.People;n++)
                {
                    if(t.Stock[g]+Transit(t,g)>=Storage) break;
                    int a=A[g],b=Second(t,g);
                    if(t.Stock[a]<(a==b?2:1) || (b>=0 && t.Stock[b]==0)) break;
                    t.Stock[a]--;
                    if(b>=0) t.Stock[b]--;
                    t.Stock[g]++;
                    t.Made[g]++;
                    Firms[t.Owner].Output+=2;
                    t.Staff++;
                }
            }
        }
        public int Transit(Town t,int g)=>Routes.Where(w=>w.To==t.Id && w.Good==g).Sum(w=>w.Count);
        public int Travel(Town t)=>Math.Max(3,4+Center(t).Distance(Center(Hub(t.Owner)))*2-t.Road*8);
        void Dispatch()
        {
            foreach(var t in Live)
            {
                var port=Hub(t.Owner);
                if(port==t) continue;
                int left=t.Capacity;
                // Food and workshop inputs take precedence over exports.
                for(int pass=0;pass<3;pass++)
                foreach(int g in Range.OrderByDescending(g=>g==t.Priority))
                {
                    var src=pass==0?port:t;
                    var dst=pass==0?t:port;
                    if(left==0 || src.Hold[g]) continue;
                    int available=src.Stock[g]-Keep(src,g);
                    int want=pass==2?left:Keep(dst,g)-dst.Stock[g]-Transit(dst,g);
                    int amount=Math.Min(Storage-dst.Stock[g]-Transit(dst,g),Math.Min(left,Math.Min(available,want)));
                    if(amount<=0) continue;
                    left-=amount;
                    src.Stock[g]-=amount;
                    Routes.Add(new Wagon {From=src.Id,To=dst.Id,Good=g,Count=amount,Left=Travel(t),Duration=Travel(t)});
                }
            }
        }

        // Snapshot all requests before clearing. A shortage bids the next quote up.
        void Settle()
        {
            TradeLog="No intercompany trades";
            foreach(var t in Live) t.Sales=t.Purchases=0;
            foreach(int g in Range)
            {
                // Earlier grain purchases can satisfy a town before it bids for meals.
                foreach(var t in Live)
                {
                    int wanted=Keep(t,g);
                    t.Need[g]=Math.Max(0,Math.Min(Storage,wanted)-t.Stock[g]-Transit(t,g));
                }
                var sellers=Live.Where(t=>!t.Hold[g] && t.Stock[g]>Keep(t,g)).OrderByDescending(t=>t.Stock[g]-Keep(t,g)).ToArray();
                Supply[g]=sellers.Sum(t=>t.Stock[g]-Keep(t,g));
                Demand[g]=Live.Sum(t=>t.Need[g]);
                int target=Math.Max(1,Base[g]+Math.Max(-Base[g]/2,Math.Min(Base[g],Demand[g]-Supply[g])));
                Price[g]+=Math.Sign(target-Price[g]);
                History[(Month+1)*Count+g]=Price[g];
                foreach(var buyer in Live.OrderBy(t=>(t.Id+Month)%Towns.Count))
                {
                    int need=buyer.Need[g];
                    if(need==0) continue;
                    foreach(var seller in sellers)
                    {
                        if(seller.Owner==buyer.Owner) continue;
                        int budget=Math.Max(0,Firms[buyer.Owner].Cash-Owned(buyer.Owner).Sum(t=>t.Purchases));
                        int amount=Math.Min(budget/Price[g],Math.Min(need,seller.Stock[g]-Keep(seller,g)));
                        if(amount<=0) continue;
                        seller.Stock[g]-=amount; buyer.Stock[g]+=amount;
                        int bill=amount*Price[g];
                        seller.Sales+=bill; buyer.Purchases+=bill;
                        need-=amount;
                        if(seller.Owner==0 || buyer.Owner==0)
                            TradeLog=$"{seller.Name} sold {amount} {Goods[g]} to {buyer.Name} for {bill}.";
                    }
                }
            }
            foreach(var t in Live) Residents(t);
            if(TradeLog!="No intercompany trades")
                Log(TradeLog);
            // Rotate overseas priority. Ship the most valuable surplus first.
            for(int k=0;k<4;k++)
            {
                int i=(Month+k)%4;
                var f=Firms[i];
                if(f.Out) continue;
                var p=Hub(i);
                foreach(int g in Range.OrderByDescending(g=>g==p.Priority).ThenByDescending(g=>Bid(g)))
                {
                    if(p.Hold[g]) continue;
                    while(f.Ships>0 && p.Stock[g]>Keep(p,g))
                    {
                        p.Stock[g]--; f.Ships--;
                        p.Sales+=Bid(g); Exported[g]++;
                    }
                }
                f.Last=Owned(i).Sum(t=>t.Net);
                f.Cash+=f.Last;
                f.Ships=Freight(i);
                if(i!=0 && f.Cash < -12)
                {
                    Log(Names[i]+" went bankrupt. Its sites are open.");
                    f.Out=true;
                    Routes.RemoveAll(w=>Towns[w.From].Owner==i);
                    foreach(var town in Owned(i).ToArray())
                    {
                        foreach(var s in Land(town)) { s.Town=-1; s.Level=1; s.Idle=false; }
                        town.Owner=-1;
                    }
                }
                if(i!=0 && Month%4==3 && Owned(i).All(t=>t.Hunger==0) && f.Last>=0) f.Standing++;
            }
            Profit[Month]=Me.Last;
            Array.Clear(Exported,0,Count);
        }
        void Residents(Town t)
        {
            int need=t.Food;
            bool meal=t.Stock[10]>0 && !t.Hold[10];
            if(meal) { t.Stock[10]--; need=Math.Max(0,need-3); }
            int grain=Math.Min(need,t.Stock[0]);
            t.Stock[0]-=grain;
            t.Hunger=need-grain;
            t.Purchases+=t.Hunger*Ask(0);
            int luxury=Month%2==0?12:13;
            bool happy=t.Stock[luxury]>0 && !t.Hold[luxury];
            if(happy) { t.Stock[luxury]--; t.Sales+=Base[luxury]; }
            t.Payroll=t.Staff*t.Wage;
            t.Rent=(t==Hub(t.Owner)?2:1)+t.Road+t.Shops.Sum()/2;
            t.Move=0;
            if(t.Hunger>0 && t.People>2) t.Move=-1;
            else if(t.Hunger==0 && (happy || meal || t.Wage>1) && t.People<10) t.Move=1;
            t.People+=t.Move;
            if(t.Owner==0 && t.Hunger>0) Log($"{t.Name} imported {t.Hunger} emergency grain. Secure a field.");
        }
        void Rival(int i)
        {
            var f=Firms[i];
            var p=Hub(i);
            if(f.Cash<10) return;
            if(i==1 && f.Cash>=50 && Owned(i).Count()<3 && Month%10==6)
            {
                var next=Map.Where(s=>CanFound(i,s)).OrderByDescending(s=>(s.Rich?5:0)-s.Distance(Center(p))).FirstOrDefault();
                if(next!=null) { Found(i,next); Log(Names[i]+" founded "+Towns.Last().Name+"."); return; }
            }
            if(Month%2!=0) return;
            var t=Owned(i).OrderBy(h=>Staffed(h)).First();
            if(Staffed(t)>=t.People) return;
            if(i!=1 && Land(t).Count()>=3 && t.Shops.Sum()<3)
            {
                int product=Range.Where(g=>g>=5 && t.Shops[g]==0)
                    .OrderByDescending(g=>(Land(t).Any(s=>s.Good==A[g])?6:0)+(i==2 && g==9?10:0)
                        +Sea[g]-Base[g]+Math.Min(5,Demand[g])).First();
                if(f.Cash>=ShopCost(i,product)+6) { Workshop(t,product); return; }
            }
            var best=Map.Where(s=>s.Town<0 && Nearby(i,s)==t).OrderByDescending(s=>
                (s.Good==0 && !Land(t).Any(h=>h.Good==0)?30:0)+s.Yield*(i==3?Sea[s.Good]:Price[s.Good])+
                (i==2 && s.Good==3?6:0)).FirstOrDefault();
            if(best!=null) Claim(i,best);
        }
    }
}
