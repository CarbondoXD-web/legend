using UnityEngine;
using UnityEngine.UI;

public sealed partial class FarmTour
{
    // Relative humidity is a separate simulated channel in the six weather presets.
    static readonly int[] humidityByClimate={60,76,38,20,87,96};
    readonly Text[] soilNumbers=new Text[6];
    readonly Image[] soilBars=new Image[6];
    Text boardClock,boardWeather,boardTemp,boardRh,boardWind,boardRain,boardWater,boardLine,boardDrone;
    Transform boardFrame;

    void CreateBoard()
    {
        // The landing pad ends at +2.73 m. Keep both posts behind it, inside the north fence.
        boardFrame=new GameObject("智慧大屏").transform;
        boardFrame.SetParent(surface.transform,false);
        boardFrame.position=new Vector3(home.x,.023f,home.z+5.2f);
        void Part(string title,Vector3 at,Vector3 size,string hex,bool solid=false)
        {
            var part=GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name=title;
            part.transform.SetParent(boardFrame,false);
            part.transform.localPosition=at;
            part.transform.localScale=size;
            part.GetComponent<BoxCollider>().enabled=solid;
            var mesh=part.GetComponent<Renderer>();
            mesh.sharedMaterial=flowIndicator.GetComponent<Renderer>().sharedMaterial;
            tint.Clear();
            tint.SetColor("_BaseColor",Paint(hex));
            mesh.SetPropertyBlock(tint);
        }
        foreach(int sign in new[]{-1,1})
        {
            float x=sign*4.25f;
            Part("基座",new Vector3(x,.16f,0),new Vector3(1.24f,.32f,1.03f),"A3B2A6",true);
            Part("立柱",new Vector3(x,.87f,0),new Vector3(.48f,1.16f,.47f),"245052",true);
            Part("反光条",new Vector3(x,.61f,0),new Vector3(.50f,.16f,.49f),"FFC954");
        }
        Part("屏体",new Vector3(0,3.88f,0),new Vector3(12.14f,5.28f,.36f),"143739",true);
        Part("遮檐",new Vector3(0,6.54f,-.12f),new Vector3(12.37f,.18f,.77f),"31635C");
        Part("饰条",new Vector3(0,1.30f,-.184f),new Vector3(11.76f,.053f,.02f),"FFC954");

        var canvas=new GameObject("实时监测",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();
        canvas.renderMode=RenderMode.WorldSpace;
        canvas.worldCamera=lens;
        var face=(RectTransform)canvas.transform;
        face.SetParent(boardFrame,false);
        face.localPosition=new Vector3(0,3.88f,-.195f);
        face.localScale=Vector3.one*.007f;
        face.sizeDelta=new Vector2(1680,700);
        RectTransform Area(string title,float x,float y,float w,float h)
        {
            var r=(RectTransform)new GameObject(title,typeof(RectTransform)).transform;
            r.SetParent(face,false);
            r.anchorMin=r.anchorMax=r.pivot=Vector2.up;
            r.sizeDelta=new Vector2(w,h);
            r.anchoredPosition=new Vector2(x,-y);
            return r;
        }
        Image Fill(float x,float y,float w,float h,string color)
        {
            var img=Area("色块",x,y,w,h).gameObject.AddComponent<Image>();
            img.raycastTarget=false;img.color=Paint(color);
            return img;
        }
        Text Label(float x,float y,float w,float h,string value,int size,string color="FFFCED",bool right=false)
        {
            var t=Area(value,x,y,w,h).gameObject.AddComponent<Text>();
            t.raycastTarget=false;
            t.font=font;t.fontSize=size;t.fontStyle=FontStyle.Bold;
            t.alignment=right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft;
            t.horizontalOverflow=HorizontalWrapMode.Overflow;
            t.verticalOverflow=VerticalWrapMode.Overflow;
            t.text=value;t.color=Paint(color);
            return t;
        }

        const string soft="ADCEC2",mint="66F8C2";
        Fill(0,0,1680,700,"09282D");
        Fill(0,0,1680,110,"10463F");
        var logo=Area("水润荆楚",30,12,86,86).gameObject.AddComponent<RawImage>();
        logo.texture=symbols;logo.uvRect=new Rect(.001f,.751f,.248f,.248f);logo.raycastTarget=false;
        Label(132,0,900,108,"水润荆楚   /   农田环境监测",58);
        Fill(1140,45,18,18,mint);
        Label(1179,0,248,108,"实时模拟",40,mint);
        boardClock=Label(1400,0,241,108,"刷新时间",44,"FFFCED",true);

        Label(42,130,490,68,"气象站",42,soft);
        boardTemp=Label(36,188,309,135,"气温",103);
        boardWeather=Label(325,200,230,118,"天气",49,"FFCE63",true);
        Fill(42,332,514,3,"30605C");
        Label(42,345,260,78,"空气湿度",44,soft);
        boardRh=Label(302,345,252,78,"湿度",53,mint,true);
        Label(42,423,232,78,"风速",44,soft);
        boardWind=Label(275,423,279,78,"风速",48,"FFFCED",true);
        Label(42,501,222,78,"降雨强度",44,soft);
        boardRain=Label(265,501,289,78,"雨量",48,"FFFCED",true);

        Fill(600,141,3,423,"30605C");
        Label(650,130,600,68,"根区土壤含水率",44);
        Label(1210,130,426,68,"北侧在上   目标 30%",36,soft,true);
        for(int cell=0;cell<screenPlots.Length;cell++)
        {
            int id=screenPlots[cell];
            float x=650+cell%3*334,y=216+cell/3*186;
            Fill(x,y,316,168,"133F42");
            Label(x+18,y+17,99,94,labels[id],41,soft);
            soilNumbers[id]=Label(x+103,y+17,195,94,"含水率",57,mint,true);
            Fill(x+20,y+121,276,15,"31595C");
            soilBars[id]=Fill(x+20,y+121,0,15,mint);
            Fill(x+225,y+116,4,25,"FFFCED");
        }
        Fill(0,602,1680,98,"0E3839");
        boardWater=Label(42,603,506,93,"余水",44);
        boardLine=Label(565,603,614,93,"灌溉状态",43);
        boardDrone=Label(1178,603,457,93,"巡检机",41,soft,true);
        RefreshBoard();
        InvokeRepeating(nameof(RefreshBoard),.25f,.25f);
    }

    void RefreshBoard()
    {
        if(!boardFrame.gameObject.activeInHierarchy)return;
        var weather=Weather;
        boardClock.text=System.DateTime.Now.ToString("HH:mm:ss");
        boardTemp.text=$"{weather.TemperatureC:0}°C";
        boardWeather.text=climates[climate];
        boardRh.text=humidityByClimate[climate]+"%";
        boardWind.text=$"{weather.WindMps:0.#} m/s";
        boardRain.text=$"{weather.RainMmPerHour:0.#} mm/h";
        for(int i=0;i<readings.Length;i++)
        {
            float p=readings[i];
            var color=p<18?honey:Paint("66F8C2");
            soilNumbers[i].text=SoilPercent(p);
            soilNumbers[i].color=soilBars[i].color=color;
            // The common 0–40% scale places the 30% target at 75% of the bar.
            soilBars[i].rectTransform.sizeDelta=new Vector2(276*Mathf.Clamp01(p/40f),15);
        }
        boardWater.text=$"剩余水量   {tank:0.00} m³";
        boardLine.text=outlet>=0?labels[outlet]+"  正在灌溉":Weather.HoldSprinklers?"风雨停灌":
            blockedPlot>=0?labels[blockedPlot]+"  支管堵塞":"管网正常";
        boardLine.color=outlet<0 && (Weather.HoldSprinklers||blockedPlot>=0)?honey:Paint("66F8C2");
        boardDrone.text=$"无人机   {battery:0}%  ·  {(returning?"返航":flying?"飞行":"在坪")}";
    }
}
