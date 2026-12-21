using UnityEngine;
using System.Linq;
using static Frontier.Expedition;
using Frontier;

public sealed class FrontierGame : MonoBehaviour
{
    Expedition game;
    public Expedition Campaign => game;
    Site selected;
    Texture2D[] tiles;
    GUIStyle label;
    int tab, speed;
    float elapsed;
    bool confirm;
    int lot=1;
    readonly string[] pages={"Estate","Trade","Charters"};
    readonly string[] hues={"E8BA61","64C6AF","ACB9D2"};
    readonly string[] flags={"FFE298","F68065","87BBFF"};
    const string White="F4ECD9", Gold="EABC66", Ink="102328", Mint="71D6B2", Muted="9DB9B7";
    const string Panel="173137", Raised="22444A";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="SampleScene")
            new GameObject("Frontier Company").AddComponent<FrontierGame>();
    }

    void Awake()
    {
        tiles=Enumerable.Range(0,3).Select(Paint).ToArray();
        ResetRun(System.Environment.TickCount & 65535);
    }
    void OnDestroy() { foreach(var t in tiles) Destroy(t); }
    void ResetRun(int seed)
    {
        game=new Expedition(seed);
        selected=game.Map.First(s=>s.X==0 && s.Y==0);
        confirm=false; lot=1; speed=tab=0; elapsed=0;
    }
    void Step()
    {
        elapsed=0;
        game.Tick();
        if(game.Turn%6==0 || game.End!=null || game.Me.Cash<0) speed=0;
    }
    void Update()
    {
        if(confirm || game.End!=null || !game.Started) return;
        if(Input.GetKeyDown(KeyCode.Space)) speed=speed==0?5:0;
        if(Input.GetKeyDown(KeyCode.N)) { speed=0; Step(); return; }
        elapsed+=Time.deltaTime*speed;
        if(elapsed>=50) Step();
    }
    static Color C(string code)
    {
        ColorUtility.TryParseHtmlString("#"+code,out var col);
        return col;
    }
    // Pixel-art terrain stamps. Texture origin is the bottom left.
    Texture2D Paint(int g)
    {
        var t=new Texture2D(72,84,TextureFormat.RGBA32,false);
        t.filterMode=FilterMode.Point;
        t.wrapMode=TextureWrapMode.Clamp;
        var rng=new System.Random(41+g);
        Color ground=C(new[]{"B9934A","377963","677B85"}[g]);
        for(int y=0;y<84;y++)
        for(int x=0;x<72;x++)
        {
            float edge=Mathf.Max(Mathf.Abs(x-35.5f)/36,(Mathf.Abs(y-41.5f)+Mathf.Abs(x-35.5f)*.58f)/42);
            Color p=ground*(.94f+(float)rng.NextDouble()*.09f);
            if(edge>.92f) p=ground*(y>42?1.26f:.66f);
            p.a=edge>1?0:1;
            t.SetPixel(x,y,p);
        }
        void Line(int x,int y,int length,string color)
        {
            var c=C(color);
            for(int j=0;j<length;j++) t.SetPixel(x+j,y,c);
        }
        for(int i=0;i<3;i++)
        {
            int x=20+15*i,y=i==1?39:31;
            if(g==0)
            {
                for(int j=0;j<18;j++) Line(x,y+j,2,"664728");
                for(int j=0;j<4;j++) for(int k=0;k<4;k++)
                {
                    Line(x-2-k,y+7+4*j+k,3,"FFE096");
                    Line(x+1+k,y+7+4*j+k,3,"F7C35D");
                }
            }
            else
            {
                Line(x-2,y-3,5,"463A2A");
                for(int j=0;j<25;j++)
                {
                    int w=g==1?(26-j)/3+(24-j)%8/3:(25-j)/2;
                    Line(x-w,y+j,w+1,g==1?"97CF80":j>17?"FFFFFF":"CBD7DB");
                    Line(x+1,y+j,w,g==1?"174E42":j>17?"AAC2CB":"374E60");
                }
            }
        }
        t.Apply();
        return t;
    }
    void Box(float x,float y,float w,float h,string color,Texture tex=null)
    {
        GUI.color=C(color);
        GUI.DrawTexture(new Rect(x,y,w,h),tex?tex:Texture2D.whiteTexture);
        GUI.color=Color.white;
    }
    void Text(float x,float y,float w,string text,int size=16,string color=White,bool center=false)
    {
        label.fontSize=size;
        label.fontStyle=size>=19?FontStyle.Bold:FontStyle.Normal;
        label.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        label.hover.textColor=label.normal.textColor=C(color);
        GUI.Label(new Rect(x,y,w,28),text,label);
    }
    bool Btn(float x,float y,float w,string text,bool active=true,bool accent=false)
    {
        Rect r=new Rect(x,y,w,34);
        bool over=r.Contains(Event.current.mousePosition);
        Box(x,y,w,34,!active?Ink:over?Mint:accent?Gold:Raised);
        Text(x,y+3,w,text,15,!active?Muted:over||accent?Ink:White,true);
        return active && GUI.Button(r,GUIContent.none,GUIStyle.none);
    }
    Vector2 Pos(Site s) => new Vector2(414+80*s.X+40*(s.Y&1),373+69*s.Y);
    void DrawMap()
    {
        for(int i=0;i<100;i++)
        {
            var x=15+(i*137)%774;
            var y=136+(i*97)%465;
            Box(x,y,10+i%11,2,"20444B");
            Box(x+8,y+5,7,1,"275159");
        }
        foreach(var s in game.Map)
        {
            var p=Pos(s);
            float x=p.x,y=p.y;
            float dx=Mathf.Abs(Event.current.mousePosition.x-x);
            float dy=Mathf.Abs(Event.current.mousePosition.y-y);
            bool hover=dx<40 && dy+dx*.58f<46;
            if(hover && Event.current.type==EventType.MouseDown && Event.current.button==0)
            {
                selected=s; tab=0; Event.current.Use();
            }
            float w=selected==s?82:hover?78:75;
            Box(x-w/2,y-w*.58f,w,w*1.16f,hover||s==selected?"FFFFFF":"E2E9DF",tiles[s.Good]);
            if(s.Rich) Text(x-15,y-42,30,"+",22,"FFF1A4",true);
            if(s.Owner>=0)
            {
                Box(x-26,y+10,52,19,flags[s.Owner]);
                Text(x-26,y+5,52,game.Firms[s.Owner].Port==s?"PORT":"Lv "+s.Level,13,Ink,true);
            }
            if(s==selected)
            {
                Box(x-35,y-19,4,38,White);
                Box(x+31,y-19,4,38,White);
            }
        }
        foreach(var s in game.Map.Where(t=>t.Owner==0 && t.Cargo>0))
        {
            var p=Vector2.Lerp(Pos(s),Pos(game.Me.Port),1-(s.ETA-elapsed/50)/s.Delay);
            Box(p.x-5,p.y-5,10,10,Ink); Box(p.x-3,p.y-3,6,6,Gold);
        }
    }
    void Estate()
    {
        var s=selected;
        var f=game.Me;
        bool own=s.Owner==0;
        Text(850,150,385,(s.Rich?"Rich ":"")+Goods[s.Good]+"   /   "+(s.Owner<0?"Unclaimed":Names[s.Owner]),22,hues[s.Good]);
        int rate=(s.Rich?3:2)*Mathf.Max(1,s.Level);
        string route="Port site";
        if(s.Owner>0) route=game.Firms[s.Owner].Port==s?"Rival port":"Rival outpost";
        else if(game.Started && s!=f.Port)
        {
            int delay=game.Delay(0,s);
            route=delay==1?"1 tick to port":delay+" ticks to port";
        }
        Text(850,184,390,$"{rate} per tick     {route}     Bid {game.Bid(s.Good)}",16);
        if(!game.Started)
        {
            Text(850,227,390,"Choose your first resource. Fields feed workers.",16,Muted);
            Text(850,254,390,"A + marks rich land. The first claim is free.",16,Muted);
            if(Btn(850,303,385,"Found Meridian port here",s.Owner<0,true)) game.Found(0,s);
            Text(850,374,385,"THE ISLAND CHARTER",18,Gold);
            Text(850,414,390,"Lead valuation or lead standing with 80+.",16);
            Text(850,448,390,"Buy their charters or declare independence",16);
            Text(850,475,390,"for an early win. See Charters for details.",16);
            Text(850,535,390,"Start paused. Press N to advance one tick.",16,Mint);
            if(Btn(850,590,385,"Scout another island")) ResetRun(game.Seed+1);
            return;
        }
        string status="Upkeep 4 per tick plus haulage.";
        if(s==f.Port) status=$"Port store: {f.Stock[s.Good]} {Goods[s.Good]}   /   See Trade for all goods";
        else if(own) status=$"Stored {s.Stock}    In transit {s.Cargo}    ETA {s.ETA}";
        else if(s.Owner>0) status="This site belongs to "+Names[s.Owner]+".";
        Text(850,216,390,status,16,Muted);
        if(Btn(850,254,385,s.Owner>0?"Rival estate":s.Level==2?"Fully developed":(own?"Double output":"Establish outpost")+"   /   "+s.Cost,
            s.Owner<=0 && s.Level<2 && f.Cash>=s.Cost,true)) game.Build(0,s);
        if(own && s!=f.Port)
        {
            if(Btn(850,297,385,$"Close for {s.Value/2}   /   Lose stored goods and cargo")) game.Close(s);
        }
        else Text(850,304,390,$"Network fee {game.Overhead(0)}   /   Next site {game.Fee(game.Sites(0)+1)} per tick",15,Gold);
        Text(850,342,385,"1 timber + 1 ore   >   2 iron",16);
        if(Btn(850,377,385,$"Build smelter   /   125       Owned {f.Mills}",f.Cash>=125)) game.Factory(0,false);
        Text(850,429,385,"1 iron + 1 timber   >   1 tool",16);
        if(Btn(850,464,385,$"Build smithy   /   150       Owned {f.Smiths}",f.Cash>=150)) game.Factory(0,true);
        Text(850,514,390,"Each workshop costs 2 per tick, even if idle.",15,Muted);
        Text(850,551,390,$"Residents need {game.Reserve(0,0)/2} grain each tick.",16);
        Text(850,582,390,"Imports cost extra. Fees rise after 8 sites.",15,Muted);
        if(Btn(850,631,385,"Manage port stores and exports")) tab=1;
    }
    static readonly string[] Columns={"Port","Firm","Island","Sea","Keep"};
    void TradePanel()
    {
        Text(850,146,250,"PORT    /    Prices per lot",17,Gold);
        if(Btn(1110,142,125,"Lots: "+lot)) lot=lot==1?5:lot==5?10:1;
        Text(850,178,80,"Goods",15,Muted);
        for(int j=0;j<Columns.Length;j++) Text(932+60*j,178,50,Columns[j],15,Muted,true);
        for(int g=0;g<5;g++)
        {
            int y=210+86*g;
            Text(850,y,80,Goods[g],17,g<3?hues[g]:White);
            int[] data={game.Me.Stock[g],game.Stock(0,g),game.Island[g],game.Sea[g],game.Reserve(0,g)};
            for(int j=0;j<5;j++) Text(932+60*j,y,50,data[j].ToString(),16,White,true);
            if(Btn(850,y+32,122,"Buy "+lot+"   "+game.Ask(g)*lot,game.Me.Cash>=game.Ask(g)*lot)) game.Trade(0,g,lot);
            if(Btn(980,y+32,122,"Sell "+lot+"   "+game.Bid(g)*lot,game.Me.Stock[g]>=lot)) game.Trade(0,g,-lot);
            if(Btn(1110,y+32,125,game.Auto[g]?"Auto sell":"Hold",true,game.Auto[g])) game.Auto[g]=!game.Auto[g];
        }
        Text(850,640,390,"Auto sells above Keep. Hold for Crown orders.",15,Muted);
        Text(850,666,390,"Firm includes cargo. Quotes include freight.",15,Muted);
    }
    void Charters()
    {
        Text(850,148,390,"COMPANY             VALUE      STANDING",16,Gold);
        for(int i=0;i<3;i++)
        {
            int y=185+i*66;
            Text(850,y,130,Names[i],18,flags[i]);
            if(game.Firms[i].Bought){ Text(990,y,200,"Acquired"); continue; }
            Text(995,y,95,game.Value(i).ToString());
            Text(1110,y,90,game.Firms[i].Standing.ToString());
            if(i!=0 && Btn(850,y+28,385,"Acquire charter   /   "+game.Buyout(i),game.Started && game.Turn<48 && game.Me.Cash>=game.Buyout(i))) game.Acquire(i);
        }
        Text(850,393,390,"Buy both before tick 48 for an early victory.",16);
        Text(850,425,390,"At 72 lead value or lead standing with 80+.",16);
        Text(850,478,390,"INDEPENDENCE    /    From tick 36",16,Gold);
        Text(850,511,390,$"Output {game.Share}% / 50%    Grain {game.Me.Stock[0]}/12    Tools {game.Me.Stock[4]}/6",16);
        if(Btn(850,551,385,"Declare independence",game.Independent,true)) game.Declare();
        if(Btn(850,614,385,game.Me.Credit==0?"Borrow 120   /   Repay 155 in 8 ticks":"155 due on tick "+game.DebtDue,game.Started && game.Me.Credit==0 && game.Turn<=64)) game.Borrow();
        Text(850,660,390,"Below -100 at settlement ends the charter.",15,Muted);
    }
    void OnGUI()
    {
        if(label==null) label=new GUIStyle(GUI.skin.label){clipping=TextClipping.Clip,wordWrap=false,padding=new RectOffset()};
        float k=Mathf.Min(Screen.width/1280f,Screen.height/800f);
        Box(0,0,Screen.width,Screen.height,Ink);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*k)/2,(Screen.height-800*k)/2,0),Quaternion.identity,Vector3.one*k);
        var f=game.Me;
        Box(0,0,1280,78,Panel);
        Text(24,12,322,"FRONTIER COMPANY",24,Gold);
        Text(25,41,300,"MERIDIAN   /   ISLAND "+game.Seed,14,Muted);
        Text(330,23,240,$"{f.Cash} coins   ({f.Last:+0;-0;0})",20);
        Text(570,23,190,$"Tick {game.Turn} / 72",19);
        if(game.End!=null || confirm)
        {
            Box(240,175,800,440,Panel);
            Text(265,230,750,confirm?"Abandon this expedition?":game.End,30,Gold,true);
            Text(265,296,750,$"Valuation {game.Value(0)}     Standing {f.Standing}     Output share {game.Share}%",20,White,true);
            for(int i=1;i<=2;i++)
                Text(265,342+i*30,750,Names[i]+"    "+(game.Firms[i].Bought?"Acquired":game.Value(i)+" value    "+game.Firms[i].Standing+" standing"),16,flags[i],true);
            if(Btn(310,490,205,"Replay island")) ResetRun(game.Seed);
            if(Btn(535,490,205,"New expedition",true,true)) ResetRun(game.Seed+1);
            if(confirm && Btn(760,490,205,"Return")) confirm=false;
            return;
        }
        int[] speeds={0,1,5,25};
        for(int i=0;i<4;i++)
            if(Btn(755+85*i,22,78,i==0?"Pause":speeds[i]+"x",game.Started,speed==speeds[i])) speed=speeds[i];
        if(Btn(1097,22,76,"Step",game.Started)){ speed=0; Step(); }
        if(Btn(1182,22,78,"Reset")) confirm=true;
        Box(0,76,1280*elapsed/50,3,Gold);
        Text(25,89,610,game.News,14,Mint);
        Text(645,89,165,"+ Rich    /    Gold: you",14,Gold);
        DrawMap();
        Box(820,89,450,613,Panel);
        for(int i=0;i<3;i++)
            if(Btn(835+i*143,100,137,pages[i],i!=1 || game.Started,i==tab)) tab=i;
        if(tab==0) Estate();
        if(tab==1) TradePanel();
        if(tab==2) Charters();
        Box(16,651,790,51,Panel);
        Text(32,662,765,game.Report==""?"Select land, then use Estate to build. Space toggles time.":game.Report,17);
        Box(16,714,1254,74,Panel);
        Text(32,723,720,game.Needed==0?"Crown order fulfilled":$"Crown order    /    {game.Needed} {Goods[game.Order]} for +10 standing and {game.Reward} coins",18,Gold);
        Text(32,751,800,$"Refresh in {6-game.Turn%6} ticks     /     Boom: {Goods[game.Boom]}     /     Slump: {(game.Shock<0?"None":Goods[game.Shock])}     /     Auto-pause on refresh",15,Muted);
        Text(830,736,190,"Standing  "+f.Standing,18);
        if(Btn(1025,734,218,"Deliver from port",game.Started && game.Needed>0 && f.Stock[game.Order]>=game.Needed,true)) game.Deliver();
    }
}
