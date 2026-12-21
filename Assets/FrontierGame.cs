using UnityEngine;
using System.IO;
using System.Linq;
using static Frontier.Expedition;
using Frontier;

public sealed partial class FrontierGame : MonoBehaviour
{
    Expedition game;
    public Expedition Campaign=>game;
    Site selected;
    Town town;
    Texture2D[] tiles;
    GUIStyle label;
    int tab,speed,good,product=5,overlay;
    float elapsed,zoom=1;
    Vector2 pan;
    bool confirm,autoPause=true;
    string notice="";
    float messageUntil;
    readonly string[] pages={"Estates","Industry","Exchange","Accounts","Charters"};
    readonly string[] flags={"FFE298","F68065","87BBFF","CBA9EB"};
    const string White="F4ECD9", Gold="EABC66", Ink="102328", Mint="71D6B2", Muted="9DB9B7";
    const string Panel="173137", Raised="22444A", Red="FF967A";
    string SavePath=>Path.Combine(Application.persistentDataPath,"LivingIsland.json");
    Firm Me=>game.Me;
    static string Sign(int n)=>n.ToString("+0;-0;0");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="SampleScene")
            new GameObject("Living Island").AddComponent<FrontierGame>();
    }

    void Awake()
    {
        tiles=Enumerable.Range(0,5).Select(Paint).ToArray();
        Open(new Expedition(System.Environment.TickCount & 65535));
    }
    void OnDestroy() { foreach(var t in tiles) Destroy(t); }
    void Open(Expedition run)
    {
        game=run;
        town=game.Started?game.Hub(0):null;
        selected=town==null?run.Map.First(s=>s.X==0 && s.Y==0):game.Center(town);
        confirm=false; speed=tab=good=overlay=0; product=5;
        elapsed=0; zoom=1; pan=Vector2.zero; notice="";
    }
    void Notify(string msg)
    {
        notice=msg; messageUntil=Time.realtimeSinceStartup+4;
    }
    void Save()
    {
        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            string next=SavePath+".tmp";
            File.WriteAllText(next,JsonUtility.ToJson(game));
            if(File.Exists(SavePath)) File.Replace(next,SavePath,null);
            else File.Move(next,SavePath);
            Notify("Expedition saved locally.");
        }
        catch(System.Exception e){ Notify("Save failed: "+e.Message); }
    }
    void Load()
    {
        try
        {
            var run=JsonUtility.FromJson<Expedition>(File.ReadAllText(SavePath));
            if(run.Version!=2 || run.Map.Count==0 || !run.Started) throw new InvalidDataException();
            Open(run);
            Notify("Saved expedition restored. Time paused.");
            GUIUtility.ExitGUI();
        }
        catch(ExitGUIException){ throw; }
        catch(System.Exception){ Notify("Cannot read the expedition save."); }
    }
    void Step()
    {
        speed=0; elapsed=0;
        game.Tick();
    }
    void Update()
    {
        if(confirm || game.Finished || !game.Started) return;
        if(Input.GetKeyDown(KeyCode.Space)) speed=speed==0?2:0;
        if(Input.GetKeyDown(KeyCode.N)) { Step(); return; }
        elapsed+=Time.deltaTime*speed;
        while(elapsed>=2 && speed!=0)
        {
            elapsed-=2;
            game.Advance();
            if(game.Finished || (game.Beat==0 && (Me.Cash<0 || (autoPause && game.Month%4==0)))) speed=0;
        }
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
        Color ground=C(new[]{"B9934A","377963","677B85","4C515B","6969A0"}[g]);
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
            if(g==0 || g==4)
            {
                for(int j=0;j<18;j++) Line(x,y+j,2,"664728");
                for(int j=0;j<4;j++) for(int k=0;k<4;k++)
                {
                    Line(x-2-k,y+7+4*j+k,3,g==4?"DACFFF":"FFE096");
                    Line(x+1+k,y+7+4*j+k,3,g==4?"ACB8FF":"F7C35D");
                }
            }
            else
            {
                Line(x-2,y-3,5,"463A2A");
                for(int j=0;j<25;j++)
                {
                    int w=g==1?(26-j)/3+(24-j)%8/3:(25-j)/2;
                    Line(x-w,y+j,w+1,g==1?"97CF80":g==3?"8895A1":j>17?"FFFFFF":"CBD7DB");
                    Line(x+1,y+j,w,g==1?"174E42":g==3?"242C36":j>17?"AAC2CB":"374E60");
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
    void Select(Site s)
    {
        selected=s;
        if(s.Town>=0 && game.Towns[s.Town].Owner==0) town=game.Towns[s.Town];
        else if(s.Town<0 && game.Started) town=game.Nearby(0,s)??town;
    }
    void Cycle(int delta)
    {
        var list=game.Owned(0).ToList();
        town=list[(list.IndexOf(town)+delta+list.Count)%list.Count];
        selected=game.Center(town);
        pan=Vector2.zero; zoom=1;
    }
    void Header()
    {
        Box(0,0,1280,72,Panel);
        Text(23,9,260,"LIVING ISLAND",23,Gold);
        Text(24,36,255,"MERIDIAN    /    CHART "+game.Seed,13,Muted);
        Text(277,9,176,$"{Me.Cash} coins",21);
        Text(278,37,173,"Operations  "+Sign(Me.Last),15,Me.Last<0?Red:Mint);
        Text(449,9,180,game.Started?$"{game.Owned(0).Sum(t=>t.People)} workers":"Unsettled",20);
        Text(449,37,184,$"Standing   {Me.Standing} / 12",15,Muted);
        Text(634,9,196,"Month "+Mathf.Min(48,game.Month+1)+" / 48",20);
        string phase=game.Beat<5?"Harvest":game.Beat<12?"Workshops":game.Beat<16?"Dispatch":"Market";
        Text(635,37,194,"Next   /   "+phase,15,Mint);
        int[] rates={0,1,2,4,8};
        for(int i=0;i<rates.Length;i++)
            if(Btn(827+62*i,18,57,i==0?"Pause":rates[i]+"x",game.Started,speed==rates[i])) speed=rates[i];
        if(Btn(1139,18,115,"End month",game.Started)) Step();
        Box(0,69,1280*(game.Beat+elapsed/2)/Beats,3,Gold);
        for(int j=0;j<5;j++)
            if(Btn(18+j*132,83,126,pages[j],j==0||game.Started,j==tab)) tab=j;
        if(game.Started)
        {
            if(Btn(692,83,37,"<")) Cycle(-1);
            Text(731,86,154,town.Name,16,Gold,true);
            if(Btn(886,83,37,">")) Cycle(1);
        }
        if(Btn(950,83,90,"Save",game.Started)) Save();
        if(Btn(1048,83,90,"Load",File.Exists(SavePath))) { if(!game.Started) Load(); else { confirm=true; speed=0; } }
        if(Btn(1146,83,108,"Menu")) { confirm=true; speed=0; }
    }
    void Footer()
    {
        Box(16,702,1248,82,Panel);
        Text(32,710,800,Time.realtimeSinceStartup<messageUntil && notice!=""?notice:game.News,16,Mint);
        string order=game.Quantity==0?"Order fulfilled":$"Crown seeks {game.Quantity} {Goods[game.Order]}    /    +2 standing    +{game.Reward} coins";
        Text(32,745,575,order,18,Gold);
        Text(608,745,220,$"Refresh in {4-game.Month%4} mo",15,Muted);
        if(Btn(832,727,194,"Deliver locally",town!=null && game.Quantity>0 && town.Stock[game.Order]>=game.Quantity,true)) game.Deliver(town);
        if(Btn(1037,727,207,"Auto-pause: "+(autoPause?"orders":"off"))) autoPause=!autoPause;
    }
    void Menu()
    {
        Box(200,114,880,565,Panel);
        Text(220,153,840,game.Finished?game.End:"Expedition log",30,Gold,true);
        Text(225,200,830,$"Chart {game.Seed}     /     {game.Month} months     /     Value {game.Value(0)}     /     Standing {Me.Standing}",18,White,true);
        for(int i=0;i<4;i++)
        {
            int y=267+i*48;
            Text(318,y,183,Names[i],19,flags[i]);
            Text(509,y,480,game.Firms[i].Out?"Charter closed":$"Value {game.Value(i)}      Standing {game.Firms[i].Standing}      Share {game.Firms[i].Output*100/Mathf.Max(1,game.Firms.Sum(f=>f.Output))}%",16);
        }
        Text(248,486,786,"Restarting or loading discards unsaved progress.",16,Muted,true);
        if(Btn(255,539,177,"Replay chart")) Open(new Expedition(game.Seed));
        if(Btn(447,539,177,"New island",true,true)) Open(new Expedition(game.Seed+1));
        if(Btn(639,539,177,"Load save",File.Exists(SavePath))) Load();
        if(Btn(831,539,177,"Resume",!game.Finished)) confirm=false;
    }
    void OnGUI()
    {
        if(label==null) label=new GUIStyle(GUI.skin.label){clipping=TextClipping.Clip,wordWrap=false,padding=new RectOffset()};
        float k=Mathf.Min(Screen.width/1280f,Screen.height/800f);
        Box(0,0,Screen.width,Screen.height,Ink);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*k)/2,(Screen.height-800*k)/2,0),Quaternion.identity,Vector3.one*k);
        if(game.Finished || confirm) { Menu(); return; }
        Header();
        if(tab==0) { Atlas(); Estate(); }
        if(tab==1) Industry();
        if(tab==2) Market();
        if(tab==3) Accounts();
        if(tab==4) Charters();
        Footer();
    }
}
