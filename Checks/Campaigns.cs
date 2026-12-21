using Frontier;
using System;
using System.Linq;
using System.Collections.Generic;

class Campaigns
{
    static void Check(bool ok){ if(!ok) throw new Exception("Campaign invariant failed"); }
    static Expedition Fresh()
    {
        var e=new Expedition(12);
        e.Found(0,e.Map.First(s=>s.X==0 && s.Y==0));
        return e;
    }
    static void CheckTrade()
    {
        var e=Fresh();
        var buyer=e.Hub(0);
        var seller=e.Hub(1);
        // Isolate a single buyer and seller just before the closing auction.
        e.Beat=24;
        foreach(var t in e.Live)
        {
            Array.Clear(t.Stock,0,t.Stock.Length);
            t.Stock[0]=t.Food;
        }
        seller.Stock[1]=1;
        buyer.Shops[6]=1;
        e.Advance();
        Check(e.Demand[10]==0 && e.Demand[1]==1 && e.Supply[1]==1);
        Check(buyer.Stock[1]==1 && seller.Stock[1]==0);
        Check(buyer.Purchases==seller.Sales && seller.Sales==e.Price[1]);
    }
    static void CheckFreight()
    {
        var e=Fresh();
        e.Found(0,e.Map.First(s=>s.Good==1 && e.CanFound(0,s)));
        var t=e.Towns.Last();
        t.Stock[1]=9;
        t.Priority=1; // Timber should fill the wagon even with grain available.
        e.Beat=15;
        e.Advance();
        Check(t.Stock[1]==6 && e.Transit(e.Hub(0),1)==3 && e.Stock(0,1)==11);
        e.Hub(0).Hold[1]=true;
        int delay=e.Travel(t);
        for(int n=0;n<delay;n++) e.Advance();
        Check(e.Hub(0).Stock[1]==5);
    }
    static void Main()
    {
        CheckTrade();
        CheckFreight();
        var endings=new HashSet<string>();
        for(int mode=0;mode<7;mode++)
        {
            var results=new Dictionary<string,int>();
            int[] cash=new int[4];
            for(int seed=0;seed<60;seed++)
            {
                var e=new Expedition(seed);
                e.Me.Origin=seed%4;
                e.Found(0,e.Map.First(s=>s.X==0 && s.Y==0));
                var p=e.Hub(0);
                if(mode>0)
                {
                    foreach(int g in new[]{1,2,3})
                        e.Claim(0,e.Map.Where(s=>s.Good==g && s.Town<0 && e.Nearby(0,s)!=null)
                            .OrderByDescending(s=>s.Rich).First());
                    if(mode>=2) e.Workshop(p,9);
                    if(mode==5) e.Workshop(p,6);
                }
                while(!e.Finished)
                {
                    if(mode==3 && e.Quantity>0)
                    {
                        for(int n=p.Stock[e.Order];n<e.Quantity;n++) e.Overseas(e.Order,true);
                        e.Deliver(p);
                    }
                    if(mode==6)
                    {
                        if(e.Me.Cash>=40 && e.Owned(0).Count()<4)
                        {
                            var s=e.Map.Where(h=>e.CanFound(0,h) && h.Good==0).OrderByDescending(h=>h.Rich).FirstOrDefault();
                            if(s!=null) e.Found(0,s);
                        }
                        foreach(var t in e.Owned(0).Skip(1))
                        {
                            var s=e.Map.Where(h=>h.Town<0 && e.Nearby(0,h)==t).OrderByDescending(h=>h.Rich).FirstOrDefault();
                            if(s!=null && e.Land(t).Count()<4 && e.Me.Cash>=25) e.Claim(0,s);
                        }
                        if(e.Month>=24 && e.Share>=40 && e.Me.Cash>50)
                        {
                            p.Hold[10]=p.Hold[11]=true;
                            for(int n=p.Stock[10];n<3;n++) e.Overseas(10,true);
                            for(int n=p.Stock[11];n<2;n++) e.Overseas(11,true);
                            e.Declare();
                        }
                    }
                    if(mode==4)
                        for(int i=1;i<4;i++) e.Acquire(i);
                    e.Tick();
                    Check(e.Live.All(t=>Expedition.Range.All(g=>t.Stock[g]+e.Transit(t,g)<=Expedition.Storage)));
                    Check(e.Month<=48 && e.Towns.All(t=>t.Stock.All(n=>n>=0) && t.People>=2));
                }
                for(int i=0;i<4;i++) cash[i]+=e.Firms[i].Cash;
                endings.Add(e.End);
                if(!results.ContainsKey(e.End)) results[e.End]=0;
                results[e.End]++;
            }
            Console.WriteLine(mode+" "+string.Join(" ",results)+" cash "+string.Join(",",cash.Select(x=>x/60)));
        }
        Check(endings.Count(v=>v.StartsWith("Victory"))==4);
        Console.WriteLine("Trade, freight, stock limits and four victory routes passed.");
    }
}
