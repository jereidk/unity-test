import os
nom=["Hidden/VolFx/"+x for x in "Chromatic Comics Dissolve Distort Grain Invert Jpeg Posterize Scanlines Sharpen Slice Warp Watercolor".split()]+["Hidden/Vol/ColorMap","Hidden/Vol/Glitch","Hidden/Vol/Outline"]
P=("Pass{HLSLPROGRAM\n#pragma vertex vert\n#pragma fragment frag\nsampler2D _MainTex;\nstruct vi{float4 v:POSITION;float2 u:TEXCOORD0;};\nstruct fi{float4 v:SV_POSITION;float2 u:TEXCOORD0;};\nfi vert(vi a){fi o;o.v=a.v;o.u=a.u;return o;}\nhalf4 frag(fi i):SV_Target{return tex2D(_MainTex,i.u);}\nENDHLSL}\n")*4
H='Tags{"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline"}\nZTest Always ZWrite Off ZClip false Cull Off\n'
UI='Shader "Shader Graphs/UI_SoftDialateSprite"{Properties{_MainTex("T",2D)="white"{} _Color("C",Color)=(1,1,1,1)}SubShader{Tags{"Queue"="Transparent" "RenderType"="Transparent"}Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha\nPass{CGPROGRAM\n#pragma vertex vert\n#pragma fragment frag\n#include "UnityCG.cginc"\nsampler2D _MainTex;fixed4 _Color;\nstruct vi{float4 v:POSITION;float4 c:COLOR;float2 u:TEXCOORD0;};\nstruct fi{float4 v:SV_POSITION;fixed4 c:COLOR;float2 u:TEXCOORD0;};\nfi vert(vi a){fi o;o.v=UnityObjectToClipPos(a.v);o.c=a.c*_Color;o.u=a.u;return o;}\nfixed4 frag(fi i):SV_Target{return tex2D(_MainTex,i.u)*i.c;}\nENDCG}}}\n'
d="p/Assets/Stubs";os.makedirs(d,exist_ok=True)
for n in nom:open(d+"/"+n.replace("/","_")+".shader","w").write('Shader "'+n+'"{SubShader{'+H+P+'}}\n')
open(d+"/UI_SoftDialateSprite.shader","w").write(UI)
print("stubs:",len(nom)+1)
