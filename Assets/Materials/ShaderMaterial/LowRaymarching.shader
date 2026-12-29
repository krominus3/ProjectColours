Shader "Custom/LowRaymarchingShapes"
{
    Properties
    {
        [Header(Render Settings)]
        _LightDir       ("Light Direction (fallback)", Vector) = (0.5, 0.8, 0.3, 0)
        _AmbientColor   ("Ambient", Color)            = (0.15, 0.15, 0.2, 1)
        _MaxSteps       ("Max Steps", Range(16, 256)) = 64
        _MaxDistance    ("Max Distance", Float)       = 100
        _SurfaceEps     ("Surface Epsilon", Float)    = 0.001
        _ShadowSteps    ("Shadow Steps", Range(4, 32)) = 12
        _AOSamples      ("AO Samples", Range(1, 8))   = 3
        _FadeDistance   ("Fade Distance (0 = off)", Float) = 0
        _CloseFadeDist  ("Cheap Shading Dist", Float) = 0.5
        _SdfShadowBias  ("Shadow Bias", Float)        = 0.02

        [Header(Optional Bounds Optimization)]
        _BoundsCenter   ("Bounds Center", Vector)     = (0, 0, 0, 0)
        _BoundsRadius   ("Bounds Radius (0 = off)", Float) = 0

        [Header(Shape Count Optimization)]
        [IntRange] _ShapeCount ("Active Shape Count (1-7)", Range(1, 7)) = 1

        [Header(Shape 0)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape0Type  ("Type", Float)        = 0
        _Shape0Round ("Round", Range(0, 1)) = 0
        _Shape0Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape0Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape0Color ("Color", Color)       = (1, 0.5, 0.2, 1)
        _Shape0Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)
        _Shape0Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

        [Header(Shape 1)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape1Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape1Op    ("Operation", Float)   = 0
        _Shape1Blend ("Blend", Range(0, 2)) = 0.3
        _Shape1Round ("Round", Range(0, 1)) = 0
        _Shape1Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape1Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape1Color ("Color", Color)       = (0.2, 0.5, 1, 1)
        _Shape1Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)
        _Shape1Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

        [Header(Shape 2)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape2Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape2Op    ("Operation", Float)   = 0
        _Shape2Blend ("Blend", Range(0, 2)) = 0.3
        _Shape2Round ("Round", Range(0, 1)) = 0
        _Shape2Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape2Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape2Color ("Color", Color)       = (1, 1, 0.3, 1)
        _Shape2Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)
        _Shape2Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

        [Header(Shape 3)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape3Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape3Op    ("Operation", Float)   = 0
        _Shape3Blend ("Blend", Range(0, 2)) = 0.3
        _Shape3Round ("Round", Range(0, 1)) = 0
        _Shape3Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape3Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape3Color ("Color", Color)       = (0.8, 0.3, 0.8, 1)
        _Shape3Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)
        _Shape3Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

        [Header(Shape 4)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape4Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape4Op    ("Operation", Float)   = 0
        _Shape4Blend ("Blend", Range(0, 2)) = 0.3
        _Shape4Round ("Round", Range(0, 1)) = 0
        _Shape4Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape4Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape4Color ("Color", Color)       = (0.3, 0.9, 0.5, 1)
        _Shape4Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)
        _Shape4Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

        [Header(Shape 5)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape5Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape5Op    ("Operation", Float)   = 0
        _Shape5Blend ("Blend", Range(0, 2)) = 0.3
        _Shape5Round ("Round", Range(0, 1)) = 0
        _Shape5Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape5Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape5Color ("Color", Color)       = (1, 0.9, 0.4, 1)
        _Shape5Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)
        _Shape5Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

        [Header(Shape 6)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape6Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape6Op    ("Operation", Float)   = 0
        _Shape6Blend ("Blend", Range(0, 2)) = 0.3
        _Shape6Round ("Round", Range(0, 1)) = 0
        _Shape6Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape6Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape6Color ("Color", Color)       = (1, 0.4, 0.4, 1)
        _Shape6Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)
        _Shape6Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }

        // ============================================================
        // PASS 1: ShadowCaster
        // ============================================================
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0
            Cull Off

            HLSLPROGRAM
            #pragma vertex   vertShadow
            #pragma fragment fragShadow
            #pragma target 4.5
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _LightDir;
                float4 _AmbientColor;
                float  _MaxSteps;
                float  _MaxDistance;
                float  _SurfaceEps;
                float  _ShadowSteps;
                float  _AOSamples;
                float  _FadeDistance;
                float  _CloseFadeDist;
                float  _SdfShadowBias;
                float4 _BoundsCenter;
                float  _BoundsRadius;
                float  _ShapeCount;

                float  _Shape0Type;  float  _Shape0Round;  float4 _Shape0Pos;  float4 _Shape0Size;  float4 _Shape0Color;  float4 _Shape0Mirror;  float4 _Shape0Rot;
                float  _Shape1Type;  float  _Shape1Op;  float  _Shape1Blend;  float  _Shape1Round;  float4 _Shape1Pos;  float4 _Shape1Size;  float4 _Shape1Color;  float4 _Shape1Mirror;  float4 _Shape1Rot;
                float  _Shape2Type;  float  _Shape2Op;  float  _Shape2Blend;  float  _Shape2Round;  float4 _Shape2Pos;  float4 _Shape2Size;  float4 _Shape2Color;  float4 _Shape2Mirror;  float4 _Shape2Rot;
                float  _Shape3Type;  float  _Shape3Op;  float  _Shape3Blend;  float  _Shape3Round;  float4 _Shape3Pos;  float4 _Shape3Size;  float4 _Shape3Color;  float4 _Shape3Mirror;  float4 _Shape3Rot;
                float  _Shape4Type;  float  _Shape4Op;  float  _Shape4Blend;  float  _Shape4Round;  float4 _Shape4Pos;  float4 _Shape4Size;  float4 _Shape4Color;  float4 _Shape4Mirror;  float4 _Shape4Rot;
                float  _Shape5Type;  float  _Shape5Op;  float  _Shape5Blend;  float  _Shape5Round;  float4 _Shape5Pos;  float4 _Shape5Size;  float4 _Shape5Color;  float4 _Shape5Mirror;  float4 _Shape5Rot;
                float  _Shape6Type;  float  _Shape6Op;  float  _Shape6Blend;  float  _Shape6Round;  float4 _Shape6Pos;  float4 _Shape6Size;  float4 _Shape6Color;  float4 _Shape6Mirror;  float4 _Shape6Rot;
            CBUFFER_END

            float sdSphere(float3 p, float r) { return length(p) - r; }
            float sdBox(float3 p, float3 b)
            {
                float3 q = abs(p) - b;
                return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
            }
            float sdTorus(float3 p, float2 t)
            {
                float2 q = float2(length(p.xz) - t.x, p.y);
                return length(q) - t.y;
            }
            float sdCylinderY(float3 p, float r, float h)
            {
                float2 d = float2(length(p.xz) - r, abs(p.y) - h);
                return min(max(d.x, d.y), 0.0) + length(max(d, 0.0));
            }
            float sdCapsuleY(float3 p, float r, float h)
            {
                p.y -= clamp(p.y, -h, h);
                return length(p) - r;
            }
            float sdOctahedron(float3 p, float s)
            {
                p = abs(p);
                return (p.x + p.y + p.z - s) * 0.57735027;
            }

            float evalShape(float3 p, float type, float3 pos, float3 size, float round)
            {
                float3 q = p - pos;
                float3 s = max(size.xyz - round, 0.0);
                float d;

                if (type < 1.5)      d = sdSphere(q, s.x);
                else if (type < 2.5) d = sdBox(q, s);
                else if (type < 3.5) d = sdTorus(q, size.xy);
                else if (type < 4.5) d = sdCylinderY(q, s.x, s.y);
                else if (type < 5.5) d = sdCapsuleY(q, s.x, s.y);
                else if (type < 6.5) d = sdOctahedron(q, s.x);
                else return 1e5;

                return d - round;
            }

            float3 applyMirrorFold(float3 p, float3 m)
            {
                if (m.x > 0.5) p.z = abs(p.z);
                if (m.y > 0.5) p.y = abs(p.y);
                if (m.z > 0.5) p.x = abs(p.x);
                return p;
            }

            float2 combineShapes(float2 a, float2 b, float op, float k)
            {
                float dA = a.x, idA = a.y;
                float dB = b.x, idB = b.y;

                if (op < 0.5)
                {
                    if (k < 0.0001)
                        return (dB < dA) ? float2(dB, idB) : float2(dA, idA);
                    float h = clamp(0.5 + 0.5 * (dB - dA) / k, 0.0, 1.0);
                    float d = lerp(dB, dA, h) - k * h * (1.0 - h);
                    return float2(d, (h > 0.5) ? idA : idB);
                }
                else if (op < 1.5)
                {
                    if (k < 0.0001)
                        return float2(max(dA, -dB), (-dB > dA) ? idB : idA);
                    float h = clamp(0.5 + 0.5 * (dA + dB) / k, 0.0, 1.0);
                    float d = lerp(-dB, dA, h) + k * h * (1.0 - h);
                    return float2(d, (h > 0.5) ? idA : idB);
                }
                else
                {
                    if (k < 0.0001)
                        return float2(max(dA, dB), (dB > dA) ? idB : idA);
                    float h = clamp(0.5 + 0.5 * (dA - dB) / k, 0.0, 1.0);
                    float d = lerp(dB, dA, h) + k * h * (1.0 - h);
                    return float2(d, (h > 0.5) ? idA : idB);
                }
            }

            // Cache rotation sin/cos per shape once per fragment.
            // `static` in HLSL is per-thread; each fragment has its own copy.
            static float g_sinX[7][8], g_cosX[7][8];
            static float g_sinY[7][8], g_cosY[7][8];
            static float g_sinZ[7][8], g_cosZ[7][8];
            static int   g_rotMask = 0;

            void ensureShapeRot(int idx, float3 rotCount)
            {
                int bit = 1 << idx;
                if ((g_rotMask & bit) != 0) return;
                g_rotMask |= bit;

                int Nx = clamp(int(rotCount.x), 1, 8);
                int Ny = clamp(int(rotCount.y), 1, 8);
                int Nz = clamp(int(rotCount.z), 1, 8);

                for (int i = 0; i < Nx; i++) { float a = -2.0 * PI * i / Nx; g_sinX[idx][i] = sin(a); g_cosX[idx][i] = cos(a); }
                for (int i = 0; i < Ny; i++) { float a = -2.0 * PI * i / Ny; g_sinY[idx][i] = sin(a); g_cosY[idx][i] = cos(a); }
                for (int i = 0; i < Nz; i++) { float a = -2.0 * PI * i / Nz; g_sinZ[idx][i] = sin(a); g_cosZ[idx][i] = cos(a); }
            }

            float2 applyShapeCopies(
                float2 result,
                float3 p,
                float type, float3 pos, float3 size, float round,
                float3 mirror, float3 rotCount,
                float op, float blend, float shapeID
            )
            {
                int Nx = clamp(int(rotCount.x), 1, 8);
                int Ny = clamp(int(rotCount.y), 1, 8);
                int Nz = clamp(int(rotCount.z), 1, 8);

                float3 posf = applyMirrorFold(pos, mirror);

                if (Nx == 1 && Ny == 1 && Nz == 1)
                {
                    float3 pf = applyMirrorFold(p, mirror);
                    float d = evalShape(pf, type, posf, size, round);
                    return combineShapes(result, float2(d, shapeID), op, blend);
                }

                int sidx = (int)shapeID;
                ensureShapeRot(sidx, rotCount);

                float d_copies = 1e5;

                for (int kz = 0; kz < Nz; kz++)
                {
                    float sa_z = g_sinZ[sidx][kz], ca_z = g_cosZ[sidx][kz];
                    float x0 = ca_z * p.x - sa_z * p.y;
                    float y0 = sa_z * p.x + ca_z * p.y;
                    float z0 = p.z;

                    for (int ky = 0; ky < Ny; ky++)
                    {
                        float sa_y = g_sinY[sidx][ky], ca_y = g_cosY[sidx][ky];
                        float x1 = ca_y * x0 + sa_y * z0;
                        float y1 = y0;
                        float z1 = -sa_y * x0 + ca_y * z0;

                        for (int kx = 0; kx < Nx; kx++)
                        {
                            float sa_x = g_sinX[sidx][kx], ca_x = g_cosX[sidx][kx];
                            float x2 = x1;
                            float y2 = ca_x * y1 - sa_x * z1;
                            float z2 = sa_x * y1 + ca_x * z1;

                            float3 pf = applyMirrorFold(float3(x2, y2, z2), mirror);
                            float d = evalShape(pf, type, posf, size, round);
                            d_copies = min(d_copies, d);
                        }
                    }
                }

                return combineShapes(result, float2(d_copies, shapeID), op, blend);
            }

            float2 map(float3 p)
            {
                int shapeCount = (int)_ShapeCount;
                float2 result = float2(1e5, 0.0);

                if (shapeCount >= 1 && _Shape0Type > 0.5)
                {
                    result = applyShapeCopies(
                        result, p,
                        _Shape0Type, _Shape0Pos.xyz, _Shape0Size.xyz, _Shape0Round,
                        _Shape0Mirror.xyz, _Shape0Rot.xyz,
                        0.0, 0.0, 0.0
                    );
                }

                #define APPLY_SHAPE(idx) \
                    if (shapeCount > idx && _Shape##idx##Type > 0.5) { \
                        result = applyShapeCopies( \
                            result, p, \
                            _Shape##idx##Type, _Shape##idx##Pos.xyz, _Shape##idx##Size.xyz, _Shape##idx##Round, \
                            _Shape##idx##Mirror.xyz, _Shape##idx##Rot.xyz, \
                            _Shape##idx##Op, _Shape##idx##Blend, float(idx) \
                        ); \
                    }

                APPLY_SHAPE(1)
                APPLY_SHAPE(2)
                APPLY_SHAPE(3)
                APPLY_SHAPE(4)
                APPLY_SHAPE(5)
                APPLY_SHAPE(6)

                #undef APPLY_SHAPE

                return result;
            }

            Varyings vertShadow (Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionCS = TransformWorldToHClip(OUT.positionWS);
                return OUT;
            }

            half4 fragShadow (Varyings IN, out float outDepth : SV_Depth) : SV_Target
            {
                if (_ShapeCount < 0.5) discard;

                float4 mainLightPos = _MainLightPosition;
                float3 L;
                float3 ro;
                float3 rd;

                if (mainLightPos.w < 0.5)
                {
                    L = normalize(mainLightPos.xyz);
                    rd = -L;
                    ro = IN.positionWS + L * _MaxDistance;
                }
                else
                {
                    ro = mainLightPos.xyz;
                    rd = normalize(IN.positionWS - ro);
                }

                // Optimized: shadow pass only needs ~half the steps and a
                // slightly looser hit threshold.
                int maxSteps = max(16, (int)_ShadowSteps);
                float eps    = _SurfaceEps * 2.0;
                float maxT   = _MaxDistance * 2.0;

                float t = 0.0;
                float hitT = -1.0;

                for (int i = 0; i < maxSteps; i++)
                {
                    float3 pWS = ro + rd * t;
                    float3 pOS = mul(unity_WorldToObject, float4(pWS, 1.0)).xyz;
                    float d = map(pOS).x;
                    if (d < eps) { hitT = t; break; }
                    t += max(d, 0.005);
                    if (t > maxT) break;
                }

                if (hitT < 0.0) discard;

                float3 hitWS = ro + rd * hitT;
                float4 hitClip = TransformWorldToHClip(hitWS);
                outDepth = hitClip.z / hitClip.w;
                return 0;
            }
            ENDHLSL
        }

        // ============================================================
        // PASS 2: Main raymarch pass
        // ============================================================
        Pass
        {
            Name "Raymarch"
            Tags { "LightMode"="SRPDefaultUnlit" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Off

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile_instancing

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _LightDir;
                float4 _AmbientColor;
                float  _MaxSteps;
                float  _MaxDistance;
                float  _SurfaceEps;
                float  _ShadowSteps;
                float  _AOSamples;
                float  _FadeDistance;
                float  _CloseFadeDist;
                float  _SdfShadowBias;
                float4 _BoundsCenter;
                float  _BoundsRadius;
                float  _ShapeCount;

                float  _Shape0Type;  float  _Shape0Round;  float4 _Shape0Pos;  float4 _Shape0Size;  float4 _Shape0Color;  float4 _Shape0Mirror;  float4 _Shape0Rot;
                float  _Shape1Type;  float  _Shape1Op;  float  _Shape1Blend;  float  _Shape1Round;  float4 _Shape1Pos;  float4 _Shape1Size;  float4 _Shape1Color;  float4 _Shape1Mirror;  float4 _Shape1Rot;
                float  _Shape2Type;  float  _Shape2Op;  float  _Shape2Blend;  float  _Shape2Round;  float4 _Shape2Pos;  float4 _Shape2Size;  float4 _Shape2Color;  float4 _Shape2Mirror;  float4 _Shape2Rot;
                float  _Shape3Type;  float  _Shape3Op;  float  _Shape3Blend;  float  _Shape3Round;  float4 _Shape3Pos;  float4 _Shape3Size;  float4 _Shape3Color;  float4 _Shape3Mirror;  float4 _Shape3Rot;
                float  _Shape4Type;  float  _Shape4Op;  float  _Shape4Blend;  float  _Shape4Round;  float4 _Shape4Pos;  float4 _Shape4Size;  float4 _Shape4Color;  float4 _Shape4Mirror;  float4 _Shape4Rot;
                float  _Shape5Type;  float  _Shape5Op;  float  _Shape5Blend;  float  _Shape5Round;  float4 _Shape5Pos;  float4 _Shape5Size;  float4 _Shape5Color;  float4 _Shape5Mirror;  float4 _Shape5Rot;
                float  _Shape6Type;  float  _Shape6Op;  float  _Shape6Blend;  float  _Shape6Round;  float4 _Shape6Pos;  float4 _Shape6Size;  float4 _Shape6Color;  float4 _Shape6Mirror;  float4 _Shape6Rot;
            CBUFFER_END

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = pos.positionCS;
                OUT.positionWS = pos.positionWS;
                return OUT;
            }

            float sdSphere(float3 p, float r) { return length(p) - r; }
            float sdBox(float3 p, float3 b)
            {
                float3 q = abs(p) - b;
                return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
            }
            float sdTorus(float3 p, float2 t)
            {
                float2 q = float2(length(p.xz) - t.x, p.y);
                return length(q) - t.y;
            }
            float sdCylinderY(float3 p, float r, float h)
            {
                float2 d = float2(length(p.xz) - r, abs(p.y) - h);
                return min(max(d.x, d.y), 0.0) + length(max(d, 0.0));
            }
            float sdCapsuleY(float3 p, float r, float h)
            {
                p.y -= clamp(p.y, -h, h);
                return length(p) - r;
            }
            float sdOctahedron(float3 p, float s)
            {
                p = abs(p);
                return (p.x + p.y + p.z - s) * 0.57735027;
            }

            float evalShape(float3 p, float type, float3 pos, float3 size, float round)
            {
                float3 q = p - pos;
                float3 s = max(size.xyz - round, 0.0);
                float d;

                if (type < 1.5)      d = sdSphere(q, s.x);
                else if (type < 2.5) d = sdBox(q, s);
                else if (type < 3.5) d = sdTorus(q, size.xy);
                else if (type < 4.5) d = sdCylinderY(q, s.x, s.y);
                else if (type < 5.5) d = sdCapsuleY(q, s.x, s.y);
                else if (type < 6.5) d = sdOctahedron(q, s.x);
                else return 1e5;

                return d - round;
            }

            float3 applyMirrorFold(float3 p, float3 m)
            {
                if (m.x > 0.5) p.z = abs(p.z);
                if (m.y > 0.5) p.y = abs(p.y);
                if (m.z > 0.5) p.x = abs(p.x);
                return p;
            }

            float2 combineShapes(float2 a, float2 b, float op, float k)
            {
                float dA = a.x, idA = a.y;
                float dB = b.x, idB = b.y;

                if (op < 0.5)
                {
                    if (k < 0.0001)
                        return (dB < dA) ? float2(dB, idB) : float2(dA, idA);
                    float h = clamp(0.5 + 0.5 * (dB - dA) / k, 0.0, 1.0);
                    float d = lerp(dB, dA, h) - k * h * (1.0 - h);
                    return float2(d, (h > 0.5) ? idA : idB);
                }
                else if (op < 1.5)
                {
                    if (k < 0.0001)
                        return float2(max(dA, -dB), (-dB > dA) ? idB : idA);
                    float h = clamp(0.5 + 0.5 * (dA + dB) / k, 0.0, 1.0);
                    float d = lerp(-dB, dA, h) + k * h * (1.0 - h);
                    return float2(d, (h > 0.5) ? idA : idB);
                }
                else
                {
                    if (k < 0.0001)
                        return float2(max(dA, dB), (dB > dA) ? idB : idA);
                    float h = clamp(0.5 + 0.5 * (dA - dB) / k, 0.0, 1.0);
                    float d = lerp(dB, dA, h) + k * h * (1.0 - h);
                    return float2(d, (h > 0.5) ? idA : idB);
                }
            }

            // Per-fragment cached rotation trig (per-thread static).
            static float g_sinX[7][8], g_cosX[7][8];
            static float g_sinY[7][8], g_cosY[7][8];
            static float g_sinZ[7][8], g_cosZ[7][8];
            static int   g_rotMask = 0;

            void ensureShapeRot(int idx, float3 rotCount)
            {
                int bit = 1 << idx;
                if ((g_rotMask & bit) != 0) return;
                g_rotMask |= bit;

                int Nx = clamp(int(rotCount.x), 1, 8);
                int Ny = clamp(int(rotCount.y), 1, 8);
                int Nz = clamp(int(rotCount.z), 1, 8);

                for (int i = 0; i < Nx; i++) { float a = -2.0 * PI * i / Nx; g_sinX[idx][i] = sin(a); g_cosX[idx][i] = cos(a); }
                for (int i = 0; i < Ny; i++) { float a = -2.0 * PI * i / Ny; g_sinY[idx][i] = sin(a); g_cosY[idx][i] = cos(a); }
                for (int i = 0; i < Nz; i++) { float a = -2.0 * PI * i / Nz; g_sinZ[idx][i] = sin(a); g_cosZ[idx][i] = cos(a); }
            }

            float2 applyShapeCopies(
                float2 result,
                float3 p,
                float type, float3 pos, float3 size, float round,
                float3 mirror, float3 rotCount,
                float op, float blend, float shapeID
            )
            {
                int Nx = clamp(int(rotCount.x), 1, 8);
                int Ny = clamp(int(rotCount.y), 1, 8);
                int Nz = clamp(int(rotCount.z), 1, 8);

                float3 posf = applyMirrorFold(pos, mirror);

                if (Nx == 1 && Ny == 1 && Nz == 1)
                {
                    float3 pf = applyMirrorFold(p, mirror);
                    float d = evalShape(pf, type, posf, size, round);
                    return combineShapes(result, float2(d, shapeID), op, blend);
                }

                int sidx = (int)shapeID;
                ensureShapeRot(sidx, rotCount);

                float d_copies = 1e5;

                for (int kz = 0; kz < Nz; kz++)
                {
                    float sa_z = g_sinZ[sidx][kz], ca_z = g_cosZ[sidx][kz];
                    float x0 = ca_z * p.x - sa_z * p.y;
                    float y0 = sa_z * p.x + ca_z * p.y;
                    float z0 = p.z;

                    for (int ky = 0; ky < Ny; ky++)
                    {
                        float sa_y = g_sinY[sidx][ky], ca_y = g_cosY[sidx][ky];
                        float x1 = ca_y * x0 + sa_y * z0;
                        float y1 = y0;
                        float z1 = -sa_y * x0 + ca_y * z0;

                        for (int kx = 0; kx < Nx; kx++)
                        {
                            float sa_x = g_sinX[sidx][kx], ca_x = g_cosX[sidx][kx];
                            float x2 = x1;
                            float y2 = ca_x * y1 - sa_x * z1;
                            float z2 = sa_x * y1 + ca_x * z1;

                            float3 pf = applyMirrorFold(float3(x2, y2, z2), mirror);
                            float d = evalShape(pf, type, posf, size, round);
                            d_copies = min(d_copies, d);
                        }
                    }
                }

                return combineShapes(result, float2(d_copies, shapeID), op, blend);
            }

            float2 map(float3 p)
            {
                int shapeCount = (int)_ShapeCount;
                float2 result = float2(1e5, 0.0);

                if (shapeCount >= 1 && _Shape0Type > 0.5)
                {
                    result = applyShapeCopies(
                        result, p,
                        _Shape0Type, _Shape0Pos.xyz, _Shape0Size.xyz, _Shape0Round,
                        _Shape0Mirror.xyz, _Shape0Rot.xyz,
                        0.0, 0.0, 0.0
                    );
                }

                #define APPLY_SHAPE(idx) \
                    if (shapeCount > idx && _Shape##idx##Type > 0.5) { \
                        result = applyShapeCopies( \
                            result, p, \
                            _Shape##idx##Type, _Shape##idx##Pos.xyz, _Shape##idx##Size.xyz, _Shape##idx##Round, \
                            _Shape##idx##Mirror.xyz, _Shape##idx##Rot.xyz, \
                            _Shape##idx##Op, _Shape##idx##Blend, float(idx) \
                        ); \
                    }

                APPLY_SHAPE(1)
                APPLY_SHAPE(2)
                APPLY_SHAPE(3)
                APPLY_SHAPE(4)
                APPLY_SHAPE(5)
                APPLY_SHAPE(6)

                #undef APPLY_SHAPE

                return result;
            }

            float3 calcNormal(float3 p)
            {
                const float e = 0.0015;
                const float2 k = float2(1.0, -1.0);
                return normalize(
                    k.xyy * map(p + k.xyy * e).x +
                    k.yyx * map(p + k.yyx * e).x +
                    k.yxy * map(p + k.yxy * e).x +
                    k.xxx * map(p + k.xxx * e).x
                );
            }

            float softShadow(float3 ro, float3 rd, float mint, float maxt, float k)
            {
                float res = 1.0, t = mint;
                int steps = (int)_ShadowSteps;
                for (int i = 0; i < steps; i++)
                {
                    float h = map(ro + rd * t).x;
                    if (h < 0.002) return 0.0;
                    res = min(res, k * h / t);
                    if (res < 0.02) return 0.0;
                    t += clamp(h, 0.05, 0.5);
                    if (t > maxt) break;
                }
                return saturate(res);
            }

            float calcAO(float3 p, float3 n)
            {
                float occ = 0.0, sca = 1.0;
                int samples = (int)_AOSamples;
                for (int i = 0; i < samples; i++)
                {
                    float h = 0.01 + 0.15 * i;
                    occ += (h - map(p + n * h).x) * sca;
                    sca *= 0.85;
                }
                return saturate(1.0 - 2.0 * occ);
            }

            float4 frag (Varyings IN) : SV_Target
            {
                float3 ro = mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1.0)).xyz;
                float3 rdWS = normalize(IN.positionWS - _WorldSpaceCameraPos);
                float3 rd = normalize(mul((float3x3)unity_WorldToObject, rdWS));

                if (_BoundsRadius > 0.001)
                {
                    float3 oc = ro - _BoundsCenter.xyz;
                    float b = dot(oc, rd);
                    float c = dot(oc, oc) - _BoundsRadius * _BoundsRadius;
                    if (b * b - c < 0.0) return float4(0.0, 0.0, 0.0, 0.0);
                }

                float camDist = length(ro);
                int maxSteps = (int)_MaxSteps;
                if (camDist > _MaxDistance * 0.5)
                    maxSteps = max(maxSteps / 2, 24);

                float t = _SurfaceEps;
                float matID = -1.0;
                bool hit = false;

                for (int i = 0; i < maxSteps; i++)
                {
                    float3 p = ro + rd * t;
                    float2 res = map(p);
                    if (res.x < _SurfaceEps) { hit = true; matID = res.y; break; }
                    t += res.x;
                    if (t > _MaxDistance) break;
                }

                if (!hit) return float4(0.0, 0.0, 0.0, 0.0);

                float fade = 1.0;
                if (_FadeDistance > 0.001)
                {
                    fade = saturate(1.0 - t / _FadeDistance);
                    if (fade < 0.01) return float4(0.0, 0.0, 0.0, 0.0);
                }

                float3 pOS = ro + rd * t;
                float3 nLocal = calcNormal(pOS);
                float3 n = normalize(mul(nLocal, (float3x3)unity_WorldToObject));
                float3 pWS = TransformObjectToWorld(pOS);

                float3 albedo;
                if      (matID < 0.5)  albedo = _Shape0Color.rgb;
                else if (matID < 1.5)  albedo = _Shape1Color.rgb;
                else if (matID < 2.5)  albedo = _Shape2Color.rgb;
                else if (matID < 3.5)  albedo = _Shape3Color.rgb;
                else if (matID < 4.5)  albedo = _Shape4Color.rgb;
                else if (matID < 5.5)  albedo = _Shape5Color.rgb;
                else                   albedo = _Shape6Color.rgb;

                float3 lightDir = normalize(_MainLightPosition.xyz);

                float3 pWS_biased = pWS + n * _SdfShadowBias;
                float4 shadowCoord = TransformWorldToShadowCoord(pWS_biased);
                Light mainLight = GetMainLight(shadowCoord);
                float urpShadow = mainLight.shadowAttenuation;

                float  diff = max(dot(n, lightDir), 0.0);
                bool cheap = (t < _CloseFadeDist);

                float selfShadow = 1.0;
                if (!cheap && diff > 0.001)
                {
                    float3 lightDirLocal = normalize(mul((float3x3)unity_WorldToObject, lightDir));
                    selfShadow = softShadow(pOS + nLocal * 0.01, lightDirLocal, 0.02, 10.0, 8.0);
                }

                float shadow = urpShadow * selfShadow;
                float ao = cheap ? 1.0 : calcAO(pOS, nLocal);

                float rim = pow(1.0 - max(dot(n, -rdWS), 0.0), 3.0);
                float3 hVec = normalize(lightDir - rdWS);
                float  spec = pow(max(dot(n, hVec), 0.0), 32.0) * 0.5;

                float3 col = albedo * (diff * shadow * 0.9 + _AmbientColor.rgb) * ao;
                col += spec * shadow * ao;
                col += rim * 0.3 * albedo;

                return float4(col, fade);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}