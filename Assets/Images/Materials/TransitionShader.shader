Shader "Unlit/TransitionShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ScreenSize ("Screen Size", Vector) = (1, 1, 0, 0) // 画面の大きさ（解像度）
        _Offset ("Offset", Vector) = (0, 0, 0, 0) // 表示位置のずれ
    }

    SubShader
    {
        Tags { "Queue"="Transparent" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : TEXCOORD0; // カメラ座標を格納する変数
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            float4 _ScreenSize; // プロパティ: 画面の大きさ
            float4 _Offset; // プロパティ: 表示位置のずれ

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);

                // ワールド座標をカメラ座標に変換
                o.pos = mul(unity_ObjectToWorld, v.vertex);

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 画面の大きさと表示位置のずれを適用
                float2 screenUV = i.pos.xy / i.pos.w;
                screenUV = (screenUV + 1.0) * 0.5;
                screenUV *= _ScreenSize.xy; // 画面の大きさを掛ける
                screenUV += _Offset.xy; // 表示位置のずれを加える

                // テクスチャからサンプリング
                fixed4 col = tex2D(_MainTex, screenUV);
                return col;
            }
            ENDCG
        }
    }
}
