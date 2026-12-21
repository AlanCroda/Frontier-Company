using Frontier;
using System;
using System.Linq;
using System.Collections.Generic;

class Campaigns
{
    static void Require(bool ok) { if(!ok) throw new Exception("Campaign invariant failed"); }
    static void Main()
    {
        var results = new Dictionary<string,int>();
        for(int seed=0;seed<100;seed++)
        for(int mode=0;mode<6;mode++)
        {
            var e=new Expedition(seed);
            e.Found(0,e.Map.First(s=>s.X==0 && s.Y==0));
            while(e.End==null)
            {
                if(mode!=0)
                {
                    if(mode==2 && e.Needed>0)
                    {
                        e.Trade(0,e.Order,Math.Max(0,e.Needed-e.Me.Stock[e.Order]));
                        e.Deliver();
                    }
                    if(mode==3 && e.Turn>10)
                        for(int i=1;i<=2;i++) e.Acquire(i);
                    if(mode==4 && e.Turn>=35 && e.Share>=50)
                    {
                        e.Trade(0,0,12);
                        e.Trade(0,4,6);
                        e.Declare();
                    }
                    if(mode==5 && e.Sites(0)>=8)
                    {
                        if(e.Me.Mills<2) e.Factory(0,false);
                        else if(e.Me.Smiths<4) e.Factory(0,true);
                    }
                    if(e.Sites(0)<(mode==3?7:mode==5?10:16))
                    {
                        var best=e.Map.Where(s=>s.Owner==-1).OrderByDescending(s=>
                          (mode==5 && s.Good==1?2:0)+(s.Rich?5:0)+e.Bid(s.Good)-e.Distance(0,s)).First();
                        e.Build(0,best);
                    }
                }
                e.Tick();
                Require(e.Turn<=72 && e.Me.Stock.All(n=>n>=0));
                for(int g=0;g<5;g++) Require(e.Ask(g)>e.Bid(g));
            }
            string key=mode+" "+e.End;
            if(!results.ContainsKey(key)) results[key]=0;
            results[key]++;
        }
        foreach(var result in results) Console.WriteLine(result);
    }
}
