using UnityEngine;

public sealed partial class FarmTour
{
    public Texture2D symbols;
    static Color Paint(string value)
    {
        ColorUtility.TryParseHtmlString("#"+value,out var color);
        return color;
    }
    static readonly Color paper=Paint("FFFCED"), ink=Paint("104A40"), outline=Paint("2C624B"),
        jade=Paint("11976A"), pressed=Paint("087953"), sage=Paint("F4F5E4"), pale=Paint("D5DFCA"),
        muted=Paint("4A7160"), honey=Paint("FFC954"), ochre=Paint("98591A"), russet=Paint("A04108"),
        warning=Paint("FFEDBA"), azure=Paint("16A6C2"), orange=Paint("F99B20"), white=Color.white;
    enum Symbol { Logo,Drone,Plant,Layers,Drop,Alert,Probe,Go,Monitor,Wheel,Reset,Person,Eye,Check,Plots,Pin }
    static void Box(Rect r,Color c,float radius=0)
    {
        if(Event.current.type!=EventType.Repaint||r.width<=0)return;
        GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
    }
    static Rect In(Rect r,float d) => new Rect(r.x+d,r.y+d,r.width-d*2,r.height-d*2);
    static Rect Offset(Rect r,float y) => new Rect(r.x,r.y+y,r.width,r.height);
    static bool Hot(Rect r) => r.Contains(Event.current.mousePosition);
    static bool Tap(Rect r) => GUI.Button(r,GUIContent.none,GUIStyle.none);
    void Icon(float x,float y,float size,Symbol icon,Color tint)
    {
        if(Event.current.type!=EventType.Repaint)return;
        int i=(int)icon;
        GUI.color=tint;
        GUI.DrawTextureWithTexCoords(new Rect(x,y,size,size),symbols,
            new Rect(i%4*.25f+.001f,(3-i/4)*.25f+.001f,.248f,.248f));
        GUI.color=white;
    }
    void Type(float x,float y,float width,float height,string label,int size,Color c,
        TextAnchor align=TextAnchor.MiddleLeft,bool bold=true)
    {
        if(Event.current.type!=EventType.Repaint)return;
        normal.fontSize=size;
        normal.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        normal.normal.textColor=c;normal.hover.textColor=c;normal.active.textColor=c;
        normal.alignment=align;
        GUI.Label(new Rect(x,y,width,height),label,normal);
    }
    void Center(Rect r,string text,int size,Color c) => Type(r.x,r.y,r.width,r.height,text,size,c,TextAnchor.MiddleCenter);
    static void Card(Rect r,bool gold=false,float radius=24)
    {
        for(int j=1;j<=10;j++)
            Box(Offset(In(r,-j*1.2f),10+j*.32f),new Color(.025f,.15f,.09f,.022f-j*.0015f),radius+j*1.2f);
        Color rim=gold?ochre:outline;
        Box(Offset(r,7),rim,radius);
        Box(r,rim,radius);
        Box(In(r,2.5f),gold?Paint("E7A039"):pale,radius-2.5f);
        var face=In(r,2.5f);face.height-=4;
        Box(face,gold?honey:paper,radius-2.5f);
    }
    static void Tile(Rect r,bool active,bool hover=false)
    {
        if(!active){Box(r,hover?pale:sage,16);return;}
        Box(r,pressed,16);
        r.height-=6;Box(r,hover?Paint("14AB78"):jade,16);
        r.height=3;r.x+=12;r.width-=24;Box(r,new Color(1,1,1,.18f),2);
    }
    void Keycap(float x,float y,string key,float size=40)
    {
        var rect=new Rect(x,y-size*.5f,size,size);
        Box(Offset(rect,4),new Color(.06f,.18f,.09f,.29f),10);
        Box(rect,Paint("A3B5A5"),10);
        Box(In(rect,1.5f),paper,9);
        Center(rect,key,(int)(size*(key.Length==1?.59f:.39f)),ink);
    }
    bool ActionButton(Rect r,string key,string title,bool active=true,bool arrow=false)
    {
        Tile(r,active,Hot(r));
        float k=Mathf.Min(46,r.height-19);
        float y=r.center.y-(active?3:0);
        Keycap(r.x+17,y,key,k);
        Color color=active?white:ink;
        int fontSize=arrow?(title.Length>6?25:28):r.width<200?22:24;
        Center(new Rect(r.x+k+25,r.y,r.width-k-(arrow?73:35),r.height-(active?6:0)),title,fontSize,color);
        if(arrow)Icon(r.xMax-45,y-14,27,Symbol.Go,color);
        return Tap(r);
    }
    void Header(float w)
    {
        Card(new Rect(32,26,284,94));
        Icon(53,43,64,Symbol.Logo,white);
        Type(135,38,172,47,"水润荆楚",36,ink);
        Type(136,81,166,30,"联 调 预 览",20,muted);
        float x=w/2-402;
        Card(new Rect(x,26,804,90));
        for(int i=0;i<3;i++)
        {
            var tab=new Rect(x+12+i*262,37,255,69);
            bool active=view==i;
            Tile(tab,active,Hot(tab));
            Keycap(tab.x+27,72,(i+1).ToString());
            Icon(tab.x+80,57,32,(Symbol)(i+1),active?white:ink);
            Type(tab.x+125,38,128,68,modes[i],27,active?white:ink);
            if(Tap(tab))SwitchView(i);
        }
        bool inCab=view==1&&Driving;
        var action=new Rect(w-319,27,286,81);
        Card(action,true);
        Keycap(action.x+37,70,inCab?"G":view==2?(detail?"R":"Tab"):"F");
        Icon(action.x+92,53,34,inCab?Symbol.Wheel:view==2?Symbol.Reset:Symbol.Drone,Paint("583911"));
        string title=inCab?(combine.Cutting?"收起割台":"放下割台"):view==2?(detail?"剖面复位":"切换田块"):FlightAction;
        Type(action.x+141,29,139,75,title,28,Paint("583911"));
        if(Tap(action))
        {
            if(inCab)combine.ToggleHeader();
            else if(view==2&&!detail)Select((selected+1)%6);
            else if(view==2){sectionAngle=0;sectionHeight=12;sectionDistance=9;}
            else ToggleFlight();
        }
    }
    void Marker(Vector3 pos,int id,bool chosen)
    {
        var p=lens.WorldToScreenPoint(pos);
        float s=GUI.matrix.m00;
        float x=p.x/s, y=(Screen.height-p.y)/s;
        if(p.z<0 || y<209 || y>Screen.height/s-152 || x<64 || x>Screen.width/s-64)return;
        var rect=new Rect(x-48,y-66,96,49);
        Box(Offset(rect,5),new Color(.08f,.19f,.11f,.42f),14);
        Box(rect,paper,14);Box(In(rect,3),chosen||Hot(rect)?jade:outline,11);
        Center(rect,labels[id],28,white);
        Icon(x-12,y-18,24,Symbol.Pin,paper);
        if(view==0 && NeedsSample(id))
            Icon(x+32,y-78,32,Symbol.Alert,honey);
        if(Tap(rect))Select(id);
    }
    void Meter(float x,float y,float w,float fraction,Color c)
    {
        Box(new Rect(x,y,w,14),Paint("C3CFBA"),7);
        Box(new Rect(x,y+3,w,11),Paint("D4DDCC"),6);
        Box(new Rect(x,y,w*Mathf.Clamp01(fraction),14),c,7);
    }
    void Reading(float y)
    {
        Card(new Rect(26,y,627,111));
        Icon(41,y+37,39,Symbol.Drop,azure);
        Type(87,y+4,85,101,labels[selected],35,ink);
        Box(new Rect(171,y+27,3,59),Paint("CFD8C3"));
        float reading=readings[selected];
        bool alert=view==2?selected==blockedPlot:reading<18||NeedsSample(selected);
        Type(195,y+22,159,47,"模拟含水率",24,ink);
        Type(328,y+16,103,53,SoilPercent(reading),30,ink,TextAnchor.MiddleRight);
        Meter(195,y+76,231,reading/100,alert?orange:jade);
        Box(new Rect(447,y+29,153,56),alert?warning:Paint("D7F1D8"),15);
        Icon(460,y+42,29,alert?Symbol.Alert:Symbol.Check,alert?russet:pressed);
        string message=view==2?(alert?"支管堵塞":"支管畅通"):view==1&&Time.time<readoutUntil?"复测完成":alert?"优先复核":"地块监测";
        Type(497,y+29,103,56,message,22,alert?russet:pressed);
    }
    void GroundPrompt(float w,float y)
    {
        float x=w-660;
        Card(new Rect(x,y,634,111));
        bool room=AtTerminal(),machine=combine.CanBoard(walker.transform.position);
        int near=NearestProbe();
        if(room||machine||near>=0)
        {
            Icon(x+28,y+36,42,room?Symbol.Monitor:machine?Symbol.Wheel:Symbol.Probe,ink);
            Type(x+82,y+5,206,101,room?"控制室电脑":machine?"联合收割机":"土壤传感器",24,ink);
            string action=room?"操作灌溉终端":machine?"登上收割机":"查看 "+labels[near]+" 探头";
            if(ActionButton(new Rect(x+306,y+17,313,79),"E",action,true,true))UseStation();
            return;
        }
        Icon(x+23,y+34,41,Symbol.Person,ink);
        Type(x+77,y+17,212,38,"WASD  行走",24,ink);
        Type(x+77,y+55,210,36,firstPerson?(Looking?"鼠标环视   Esc 释放":"点击画面恢复环视"):"右键环视   Shift 跑步",19,muted);
        if(ActionButton(new Rect(x+287,y+19,132,75),"C","换人",false))ToggleSkin();
        if(ActionButton(new Rect(x+428,y+19,190,75),"V",firstPerson?"第三人称":"第一人称"))
        TogglePerson();
    }
    void ViewPrompt(float w,float y)
    {
        float x=w-660;
        Card(new Rect(x,y,634,111));
        Icon(x+26,y+35,40,view==0?Symbol.Eye:Symbol.Layers,ink);
        Type(x+85,y+16,343,40,view==0?"拖动旋转 · 中键平移":"右键旋转 · 滚轮缩放",24,ink);
        Type(x+85,y+56,334,35,view==0?"滚轮缩放    点击田号选区":"Tab 切换查看的地块",20,muted);
        if(ActionButton(new Rect(x+413,y+18,204,77),view==0?"R":"Tab",view==0?"复位":"换田",true,true))
        {
            if(view==0)ResetAir();
            else Select((selected+1)%6);
        }
    }
    void Instruments(float w,float y)
    {
        Card(new Rect(26,y,645,111));
        Icon(41,y+32,45,Symbol.Wheel,ink);
        Type(99,y+9,172,46,"联合收割机",26,ink);
        Type(99,y+53,204,40,(combine.Speed*3.6f).ToString("0.0")+" km/h",25,muted);
        Box(new Rect(290,y+19,3,68),pale);
        string mode=combine.Automatic?combine.PilotNote:combine.Blocked?"行驶受阻":combine.Cutting?"收割模式":"转场模式";
        Type(318,y+11,302,43,mode,25,combine.Blocked?russet:pressed);
        Type(318,y+53,336,41,"模拟已收   "+(combine.CutCells*.375f).ToString("0.0")+" m²",22,ink);
        float x=w-837;
        Card(new Rect(x,y,811,111));
        Type(x+29,y+13,353,43,"W/S 前进倒车    A/D 转向",23,ink);
        Type(x+29,y+56,353,37,cabFirst?(Looking?"鼠标环视    Esc 释放":"点击画面恢复环视"):"空格刹车    右键环视",21,muted);
        if(ActionButton(new Rect(x+398,y+18,209,77),"V",cabFirst?"跟车视角":"驾驶室",false))ToggleCab();
        if(ActionButton(new Rect(x+620,y+18,173,77),"E","下车"))UseStation();
        string note=Time.time<hintUntil?hint:combine.NeedHeader?"按 G 放下割台后向前收割":"";
        if(note!="")
        {
            var r=new Rect(w/2-254,y-111,508,73);
            Card(r,true);Center(r,note,26,ink);
        }
    }
    void WaterPlan(float x,float y)
    {
        Box(new Rect(x,y,392,391),sage,18);
        Type(x+21,y+12,354,42,$"配水试算  ·  余量 {tank:0.00} m³",24,ink);
        Type(x+22,y+57,85,34,"分区",20,muted);
        for(int i=0;i<6;i++)
        {
            if(i==selected)Box(new Rect(x+8,y+95+i*40,376,39),Paint("CFEBD7"),10);
            Type(x+22,y+94+i*40,88,40,labels[i],21,i==selected?pressed:ink);
        }
        for(int mode=0;mode<2;mode++)
        {
            int pick=mode==0?(strategy==0?1:0):strategy;
            var plan=Plan(pick);
            Type(x+138+mode*116,y+57,113,34,strategies[pick],20,mode==0?muted:pressed);
            for(int id=0;id<6;id++)
            {
                double water=plan[id];
                Type(x+138+mode*116,y+94+40*id,114,40,water.ToString("0.00")+" m³",20,water>0?pressed:muted);
            }
        }
        Type(x+22,y+342,356,37,blockedPlot<0?"支管畅通 · 右列为所选方案":"理论需水 · A03 堵塞时停泵",19,ochre);
    }
    void StationUI(float w,float h)
    {
        float x=(w-1060)/2,y=(h-552)/2;
        Box(new Rect(x+10,y-10,1040,572),outline);
        Card(new Rect(x,y,1060,552));
        Icon(x+29,y+17,56,Symbol.Logo,white);
        Type(x+101,y+14,263,61,"灌溉控制终端",32,ink);
        Type(x+371,y+20,456,51,status,21,muted);
        if(ActionButton(new Rect(x+845,y+15,188,60),"E","退出终端",false)){Operating=false;SwitchView(1);}
        Box(new Rect(x+28,y+86,1004,2),pale);
        Type(x+30,y+98,349,39,"田块分布    ·    北侧在上",22,muted);
        if(ActionButton(new Rect(x+388,y+91,201,49),"F",returning?"返航中":flying?"召回":"巡田",false))ToggleFlight();
        for(int i=0;i<6;i++)
        {
            int id=screenPlots[i];
            float px=x+31+i%3*190,py=y+146+i/3*130;
            var tile=new Rect(px,py,178,118);
            bool chosen=selected==id;
            Tile(tile,chosen,Hot(tile));
            bool dry=readings[id]<18;
            Type(px+15,py+6,106,37,labels[id],23,chosen?white:ink);
            Icon(px+131,py+12,29,dry?Symbol.Alert:Symbol.Plant,chosen?paper:dry?ochre:jade);
            Type(px+16,py+38,154,43,SoilPercent(readings[id]),31,chosen?white:ink);
            Meter(px+16,py+86,145,readings[id]/100,dry?orange:chosen?honey:jade);
            if(Tap(tile))Select(id);
        }
        Type(x+34,y+398,563,40,labels[selected]+"     目标 30%     估算需水 "+Demand(selected).ToString("0.0")+" m³",22,ink);
        if(ActionButton(new Rect(x+31,y+452,170,68),"3","地下"))SwitchView(2);
        if(ActionButton(new Rect(x+211,y+452,199,68),"B",strategies[strategy],false))CyclePlan();
        if(ActionButton(new Rect(x+420,y+452,170,68),"P",outlet>=0?"停泵":"配水"))ToggleWater(false);
        Box(new Rect(x+611,y+116,2,401),pale);
        WaterPlan(x+634,y+119);
    }
    void OnGUI()
    {
        if(!symbols||!terminal||!combine)return;
        if(normal==null)normal=new GUIStyle(GUI.skin.label){font=font,padding=new RectOffset(),wordWrap=false,clipping=TextClipping.Clip};
        float s=Mathf.Min(Screen.width/1920f,Screen.height/1080f);
        // 终端与场景中的显示器对齐。常驻控件缩小，小屏保留文字可读性。
        s*=Operating?1.414f:Mathf.Lerp(.94f,.85f,Mathf.InverseLerp(.67f,1f,s));
        if(s<=0)return;
        float w=Screen.width/s,h=Screen.height/s;
        GUI.matrix=Matrix4x4.Scale(new Vector3(s,s,1));
        if(Operating)StationUI(w,h);
        else
        {
            if(view!=2)Rain(w,h);
            if(view==0)DroneMap(s);
            Header(w);
            if(view==0)
            {
                for(int i=0;i<fields.Length;i++)
                {
                    var p=fields[i].position+Vector3.up*.8f;
                    float px=lens.WorldToScreenPoint(p).x/s;
                    if(followDrone || px<510 || (compare || ShowFlightPanel) && px>w-510)continue;
                    Marker(p,i,i==selected);
                }
                AirControls(w);
                DroneControls(w);
            }
            if(view==1&&!Driving)
            {
                DroneGuide(w);
                int nearest=NearestProbe();
                int id=nearest>=0?nearest:selected;
                var point=samples[id].position+Vector3.up*2.11f;
                if((lens.transform.position-point).sqrMagnitude<625&&!Physics.Linecast(lens.transform.position,point,1))
                    Marker(point,id,true);
            }
            if(view==2)SoilControls(w,h);
            if(view==0 || view==1 && Driving)PilotControls(w,h);
            if(view==1 && Driving)Instruments(w,h-145);
            else if(view!=2||detail)
            {
                Reading(h-145);
                if(view==1)GroundPrompt(w,h-145);
                else ViewPrompt(w,h-145);
            }
        }
        GUI.matrix=Matrix4x4.identity;
    }
}
