using UnityEngine;
using System.Linq;
using Frontier;
using static Frontier.Expedition;

public sealed partial class FrontierGame
{
    string Recipe(int g)=>Goods[A[g]]+(g==9?" + coal or charcoal":B[g]<0?"":" + "+Goods[B[g]]);
    void Industry()
    {
        Box(16,131,730,554,Panel);
        Text(38,147,690,town.Name+"   /   Workshops",23,Gold);
        Text(38,187,300,"PRODUCT",14,Muted);
        Text(270,187,286,"INPUTS PER LOT",14,Muted);
        Text(564,187,172,"MADE   /   BUILT",14,Muted);
        for(int g=5;g<Count;g++)
        {
            int y=224+(g-5)*43;
            if(Btn(38,y,200,Goods[g],true,g==product)) product=g;
            Text(269,y+3,294,Recipe(g));
            Text(567,y+3,155,town.Idle[g]?"Paused":$"{town.Made[g]}    /    {town.Shops[g]}",16,Mint);
        }
        Box(759,131,504,554,Panel);
        int a=A[product],b=game.Second(town,product),cost=game.ShopCost(0,product);
        Text(785,152,456,Goods[product]+"   /   "+cost+" coins",23,Gold);
        Text(785,198,455,Recipe(product)+"   >   1 "+Goods[product]);
        Text(785,233,455,$"Stored: {town.Stock[a]} {Goods[a]}"+(b>=0?$"    {town.Stock[b]} {Goods[b]}":""));
        int margin=game.Price[product]-game.Price[a]-(b<0?0:game.Price[b])-town.Wage;
        Text(785,281,452,"Island margin after wages: "+Sign(margin),18,margin>0?Mint:Red);
        Text(785,314,452,margin>0?$"Payback at full use: {(cost+margin-1)/margin} months before rent":"Local use may still save import costs.",15,Muted);
        Text(785,367,452,$"Jobs {game.Staffed(town)}     Workers {town.People}     Wage {town.Wage}");
        string why=town.Idle[product]?"Workshop paused":town.Stock[product]>=Storage?"Warehouse full":
            town.Stock[a]<(a==b?2:1)?"Needs "+Goods[a]:b>=0 && town.Stock[b]<1?"Needs "+Goods[b]:
            game.Staffed(town)>town.People?"Short staffed. Fields take priority.":"Inputs available";
        Text(785,404,456,why,16,Gold);
        if(Btn(785,455,446,"Build workshop    /    "+cost,Me.Cash>=cost,true)) game.Workshop(town,product);
        if(Btn(785,501,446,town.Idle[product]?"Resume production":"Pause this product",town.Shops[product]>0)) town.Idle[product]=!town.Idle[product];
        if(Btn(785,547,446,"Inspect "+Goods[a]+" market")) { good=a; tab=2; }
        Text(785,611,455,"Each batch uses one worker. Two shops add 1 rent.",15,Muted);
        Text(785,638,455,"Tools and machinery boost harvests when available.",15,Muted);
    }
    void Market()
    {
        Box(16,131,742,555,Panel);
        string[] columns={"Store","Firm","Local","Island","Sea","Offer","Need"};
        for(int i=0;i<columns.Length;i++) Text(205+i*77,142,75,columns[i],15,Muted,true);
        Text(35,142,165,town.Name,16,Gold);
        foreach(int g in Range)
        {
            float y=177+g*33;
            if(g==good) Box(28,y,720,31,Raised);
            if(GUI.Button(new Rect(28,y,720,31),GUIContent.none,GUIStyle.none)) good=g;
            Text(37,y+1,158,Goods[g]+(town.Hold[g]?" *":town.Priority==g?"  >":""),16,g==good?Gold:White);
            int[] row={town.Stock[g],game.Stock(0,g),game.Local(town,g),game.Price[g],game.Sea[g],game.Supply[g],game.Demand[g]};
            for(int j=0;j<row.Length;j++) Text(205+j*77,y+1,75,row[j].ToString(),16,j==3?Mint:White,true);
        }
        Box(771,131,492,555,Panel);
        Text(793,147,450,Goods[good]+"   /   Island quote",22,Gold);
        int peak=Base[good]*2;
        for(int m=0;m<=game.Month;m++)
        {
            int v=game.History[m*Count+good];
            float h=75f*v/peak;
            Box(795+m*9,272-h,7,h,v>=Base[good]?Mint:Gold);
        }
        Text(793,279,448,"Opening to present     /     Base "+Base[good],14,Muted);
        Text(793,320,450,$"{town.Name}   /   Reserve {game.Keep(town,good)}     Incoming {game.Transit(town,good)}");
        if(Btn(793,360,218,town.Hold[good]?"Held   /   Release":"Auto sell   /   Hold",true,town.Hold[good]))
        {
            town.Hold[good]=!town.Hold[good];
            if(town.Priority==good) town.Priority=-1;
        }
        bool first=town.Priority==good;
        if(Btn(1019,360,221,(town==game.Hub(0)?"Ship":"Wagon")+" priority"+(first?"  /  On":""),!town.Hold[good],first))
            town.Priority=first?-1:good;
        var p=game.Hub(0);
        Text(793,417,450,$"Port stock {p.Stock[good]}/{Storage}     Ship slots {Me.Ships}",18,Mint);
        if(Btn(793,458,218,"Import 1   /   "+game.Ask(good),Me.Ships>0 && Me.Cash>=game.Ask(good) && p.Stock[good]+game.Transit(p,good)<Storage)) game.Overseas(good,true);
        if(Btn(1019,458,221,"Export 1   /   "+game.Bid(good),Me.Ships>0 && p.Stock[good]>0)) game.Overseas(good,false);
        Text(793,517,448,"Manual shipments always use Meridian port.",15,Muted);
        Text(793,548,448,"Offer and Need show the last island settlement.",15,Muted);
        Text(793,579,448,"* Hold stops dispatch.  > Priority loads first.",15,Muted);
        Text(793,616,448,"Overseas boom: "+Goods[game.Boom]+"    Slump: "+Goods[game.Slump],16,Gold);
        Text(793,649,448,game.TradeLog,14,Mint);
    }
    void Accounts()
    {
        Box(16,131,595,555,Panel);
        Text(41,151,525,town.Name+"   /   Last close",22,Gold);
        string[] rows={"Receipts","Supplies & emergency imports","Wages","Rent & roads","Settlement net","Company operations"};
        int[] values={town.Sales,-town.Purchases,-town.Payroll,-town.Rent,town.Net,Me.Last};
        for(int i=0;i<rows.Length;i++)
        {
            Text(41,205+i*39,395,rows[i],17);
            Text(484,205+i*39,100,Sign(values[i]),18,values[i]<0?Red:Mint);
        }
        Text(41,455,520,"Operating history   /   monthly net",16,Gold);
        int peak=Mathf.Max(1,game.Profit.Max(n=>Mathf.Abs(n)));
        Box(40,556,540,1,Muted);
        for(int i=0;i<game.Month;i++)
        {
            float h=game.Profit[i]*60f/peak;
            if(h!=0) Box(41+i*11,556-Mathf.Max(0,h),8,Mathf.Abs(h),h>0?Mint:Red);
        }
        Text(41,635,523,"Excludes player trades, construction, loans and Crown orders.",15,Muted);
        Box(625,131,638,555,Panel);
        Text(648,151,582,"Island dispatches",22,Gold);
        for(int i=0;i<Mathf.Min(10,game.Journal.Count);i++)
            Text(648,203+i*39,601,game.Journal[i],15,i==0?Mint:White);
        Text(648,608,585,"Space   Pause / 2x      N   Settle month      Menu   Restart",16,Muted);
        Text(648,642,585,"Every fourth month brings new orders and a demand shift.",16,Muted);
    }
    void Charters()
    {
        Box(16,131,1247,555,Panel);
        Text(42,151,1160,"Charter council    /    48 months",23,Gold);
        string[] cols={"Company","Strategy","Value","Standing","Towns","Workers"};
        for(int j=0;j<cols.Length;j++) Text(42+j*153,195,150,cols[j],15,Muted);
        for(int i=0;i<4;i++)
        {
            var f=game.Firms[i];
            int y=236+47*i;
            Text(42,y,145,Names[i],18,flags[i]);
            if(f.Out) { Text(195,y,300,"Charter closed"); continue; }
            Text(195,y,150,i==0?Origins[f.Origin]:Roles[i]);
            Text(348,y,145,game.Value(i).ToString());
            Text(501,y,145,f.Standing.ToString());
            Text(654,y,145,game.Owned(i).Count().ToString());
            Text(807,y,145,game.Owned(i).Sum(t=>t.People).ToString());
            if(i>0 && Btn(958,y-3,275,"Buy charter   /   "+game.Buyout(i),game.Month<34 && Me.Cash>=game.Buyout(i))) game.Acquire(i);
        }
        Text(42,440,1180,"Win at expiry by leading valuation or leading standing with 12+. Buy all rivals before month 35 to win early.",17);
        var p=game.Hub(0);
        Text(42,498,1160,$"Independence after 24 months    /    Output {game.Share}% of 40%    /    Towns {game.Owned(0).Count()} of 3    /    No food emergencies",17,Gold);
        Text(42,535,1150,$"In port: provisions {p.Stock[10]}/3    Tools {p.Stock[11]}/2     Use Hold to reserve both.",16);
        if(Btn(42,592,311,"Declare independence",game.Independent,true)) game.Declare();
        if(Btn(380,592,352,Me.Loan==0?"Borrow 18   /   Repay 23 in 6 months":"23 due at close of month "+Me.Due,Me.Loan==0 && game.Month<=42)) game.Borrow();
        Text(759,595,456,"Below -12 coins at close ends your charter.",16,Red);
    }
}
