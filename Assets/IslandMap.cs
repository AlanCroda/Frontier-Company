using UnityEngine;
using System.Linq;
using Frontier;
using static Frontier.Expedition;

public sealed partial class FrontierGame
{
    Vector2 Pos(Site s)=>new Vector2(400,248)+pan+new Vector2(49*(s.X+.5f*(s.Y&1)),42.4f*s.Y)*zoom;
    void Track(Vector2 a,Vector2 b,string tone)
    {
        var old=GUI.matrix;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg,a);
        Box(a.x,a.y-1,(b-a).magnitude,3,tone);
        GUI.matrix=old;
    }
    void Atlas()
    {
        string[] overlays={"Territory","Resources","Routes"};
        for(int i=0;i<3;i++)
            if(Btn(18+i*115,130,110,overlays[i],true,overlay==i)) overlay=i;
        Text(375,133,354,"Scroll to zoom   /   Right-drag to pan",15,Muted);
        if(Btn(723,130,90,"Fit")) { pan=Vector2.zero; zoom=1; }
        GUI.BeginGroup(new Rect(16,174,800,494));
        var e=Event.current;
        Vector2 cursor=e.mousePosition;
        bool inside=new Rect(0,0,800,494).Contains(cursor);
        if(inside && e.type==EventType.ScrollWheel)
        {
            float next=Mathf.Clamp(zoom-e.delta.y*.08f,1,2.7f);
            pan+=(cursor-new Vector2(400,248)-pan)*(1-next/zoom);
            zoom=next;
            e.Use();
        }
        if(inside && e.type==EventType.MouseDrag && e.button==1) { pan+=e.delta; e.Use(); }
        pan.x=Mathf.Clamp(pan.x,-400*(zoom-1),400*(zoom-1));
        pan.y=Mathf.Clamp(pan.y,-247*(zoom-1),247*(zoom-1));
        for(int i=0;i<115;i++)
        {
            int x=(137*i)%777,y=(97*i)%485;
            Box(x,y,10+i%11,2,"20444B");
            Box(x+8,y+5,7,1,"275159");
        }
        Site hover=null;
        foreach(var s in game.Map)
        {
            var p=Pos(s);
            float dx=Mathf.Abs(cursor.x-p.x)/zoom,dy=Mathf.Abs(cursor.y-p.y)/zoom;
            if(inside && dx<24.5f && dy+dx*.577f<28.3f)
            {
                hover=s;
                if(e.type==EventType.MouseDown && e.button==0) { Select(s); e.Use(); }
            }
            float w=47*zoom;
            Box(p.x-w/2,p.y-w*.58f,w,w*1.16f,overlay==2?"798A8B":s==selected||s==hover?"FFFFFF":"D6E4DF",tiles[s.Good]);
        }
        if(overlay!=1)
        foreach(var t in game.Live)
        {
            var port=game.Hub(t.Owner);
            if(port==t) continue;
            Track(Pos(game.Center(t)),Pos(game.Center(port)),t.Road==1?Gold:"AB8960");
        }
        foreach(var s in game.Map)
        {
            var p=Pos(s);
            float x=p.x,y=p.y;
            if(s.Rich) Text(x-13,y-14*zoom-14,26,"+",18,"FFF6CA",true);
            if(s.Town>=0 && overlay!=1)
            {
                var t=game.Towns[s.Town];
                bool center=s==game.Center(t);
                if(center)
                {
                    Box(x-10,y-4,20,16,Ink);
                    Box(x-7,y-7,14,16,flags[t.Owner]);
                    Box(x-3,y+1,6,9,Ink);
                    Box(x-10,y-9,20,4,flags[t.Owner]);
                }
                Box(x-14,y+10,28,5,s.Idle?Red:flags[t.Owner]);
            }
            if(s==selected || s==hover)
            {
                Box(x-22*zoom,y-12*zoom,3,24*zoom,s==selected?White:Gold);
                Box(x+22*zoom-3,y-12*zoom,3,24*zoom,s==selected?White:Gold);
            }
        }
        if(overlay==2 || zoom>1.55f)
        foreach(var t in game.Live)
        {
            var p=Pos(game.Center(t));
            Box(p.x-49,p.y+13,98,21,Ink);
            Text(p.x-49,p.y+9,98,t.Name,13,flags[t.Owner],true);
        }
        foreach(var w in game.Routes)
        {
            var a=game.Towns[w.From];
            var b=game.Towns[w.To];
            var p=Vector2.Lerp(Pos(game.Center(a)),Pos(game.Center(b)),1-(w.Left-elapsed/2)/w.Duration);
            Box(p.x-7,p.y-5,14,10,Ink); Box(p.x-5,p.y-4,10,6,flags[a.Owner]);
        }
        GUI.EndGroup();
        if(hover!=null)
        {
            string owner=hover.Town<0?"Available":game.Towns[hover.Town].Name;
            Text(20,666,790,$"{owner}   /   {Goods[hover.Good]}   /   {hover.Yield} per month   /   Island quote {game.Price[hover.Good]}",16,Mint);
        }
        else Text(20,666,790,"+ Rich     /     Gold: Meridian     /     Red: Gull     /     Blue: Bell     /     Violet: Salt",15,Muted);
    }

    void Estate()
    {
        var s=selected;
        Town host=s.Town>=0?game.Towns[s.Town]:null;
        Box(831,130,432,558,Panel);
        Text(851,150,392,(s.Rich?"Rich ":"")+Goods[s.Good]+"   /   "+(host==null?"Free land":host.Name),22,Gold);
        Text(851,187,392,$"{s.Yield} lots per harvest     /     1 job     /     Island price {game.Price[s.Good]}",16);
        if(!game.Started)
        {
            Text(851,241,389,"CHOOSE YOUR COMPANY",16,Mint);
            for(int i=0;i<4;i++)
                if(Btn(851+i%2*199,282+i/2*42,190,Origins[i],true,Me.Origin==i)) Me.Origin=i;
            Text(851,374,396,Benefits[Me.Origin],15,Gold);
            Text(851,431,390,"Export specialty: "+game.SpecialtyName,16,Mint);
            Text(851,466,390,"Choose grain nearby. Sites reach 2 hexes.",16);
            Text(851,501,390,"Stay three hexes from other towns.",16);
            bool ok=game.CanFound(0,s);
            if(Btn(851,560,389,ok?"Found free port here":"Too close to a town",ok,true))
            {
                game.Found(0,s); town=game.Hub(0);
            }
            if(Btn(851,606,389,"Scout another island")) Open(new Expedition(game.Seed+1));
            return;
        }
        if(host==null)
        {
            var near=game.Nearby(0,s);
            int cost=game.BuildCost(0,s);
            if(Btn(851,232,389,near==null?"Outside working radius":$"Claim for {near.Name}    /    {cost} coins",near!=null && Me.Cash>=cost,true))
                game.Claim(0,s);
            if(Btn(851,274,389,"Found settlement    /    24 coins",game.CanFound(0,s)))
            {
                game.Found(0,s); Select(s);
            }
            Text(851,317,394,near==null?"Towns need 3 hexes of space. Max 5.":$"Gross at island price: {s.Yield*game.Price[s.Good]}    /    Wage: {near.Wage}",15,Muted);
        }
        else if(host.Owner==0)
        {
            if(Btn(851,232,187,s.Idle?"Resume site":"Pause site")) s.Idle=!s.Idle;
            if(Btn(1045,232,195,s.Level==1?"+1 yield   /   12":"Upgraded",s.Level==1 && Me.Cash>=12))
            { Me.Cash-=12; s.Level++; }
            Text(851,278,390,$"Store {host.Stock[s.Good]}/{Storage}     Local price {game.Local(host,s.Good)}     Wage {host.Wage}",16);
            string state=s.Idle?"Paused":s.Worked?"Last harvest complete":
                host.Stock[s.Good]+game.Transit(host,s.Good)+s.Yield>Storage?"Store full. Export or process stock.":
                game.Staffed(host)>host.People?"Short staffed. Pause another site.":"Awaiting harvest";
            Text(851,316,390,state,15,Mint);
        }
        else
        {
            Text(851,237,390,Names[host.Owner]+"   /   "+Roles[host.Owner],19,flags[host.Owner]);
            Text(851,278,390,$"Workers {host.People}   /   Local price {game.Local(host,s.Good)}",16);
        }
        Box(850,363,393,2,Raised);
        Text(851,382,390,town.Name+"   /   "+(town==game.Hub(0)?"Port":"Settlement"),20,Mint);
        Text(851,425,390,$"{town.People} workers     {game.Staffed(town)} jobs     Migration {Sign(town.Move)}");
        Text(851,459,390,$"Grain {town.Stock[0]}    Monthly need {town.Food}    Imports {town.Hunger}",16,town.Hunger>0?Red:White);
        if(Btn(851,503,389,town.Wage==1?"Wage 1   /   Raise to 2 for migration":"Wage 2   /   Return to 1")) town.Wage=3-town.Wage;
        if(town!=game.Hub(0))
        {
            if(Btn(851,545,389,town.Road==1?"Paved road   /   7 lots":"Pave road   /   3 to 7 lots   /   14 coins",town.Road==0 && Me.Cash>=14))
            { Me.Cash-=14; town.Road=1; }
            Text(851,590,390,$"{game.Travel(town)} steps to port   /   {game.Routes.Where(w=>w.From==town.Id||w.To==town.Id).Sum(w=>w.Count)} lots moving",15,Muted);
        }
        else Text(851,553,390,$"Overseas slots remaining: {Me.Ships}   /   {game.Freight(0)}");
        if(Btn(851,632,389,"Inspect stores and market")) tab=2;
    }
}
