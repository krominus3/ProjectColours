Shader "Custom/RaymarchingShapes"
{
    Properties
    {
        [Header(Render Settings)]
        _LightDir       ("Light Direction", Vector)   = (0.5, 0.8, 0.3, 0)
        _AmbientColor   ("Ambient", Color)            = (0.15, 0.15, 0.2, 1)
        _MaxSteps       ("Max Steps", Range(16, 256)) = 64
        _MaxDistance    ("Max Distance", Float)       = 100
        _SurfaceEps     ("Surface Epsilon", Float)    = 0.001
        _ShadowSteps    ("Shadow Steps", Range(4, 32)) = 12
        _AOSamples      ("AO Samples", Range(1, 8))   = 3
        _FadeDistance   ("Fade Distance (0 = off)", Float) = 0
        _CloseFadeDist  ("Cheap Shading Dist", Float) = 0.5

        [Header(Optional Bounds Optimization)]
        _BoundsCenter   ("Bounds Center", Vector)     = (0, 0, 0, 0)
        _BoundsRadius   ("Bounds Radius (0 = off)", Float) = 0

        // ---------- SHAPE 0 (base) ----------
        [Header(Shape 0)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape0Type  ("Type", Float)        = 0
        _Shape0Round ("Round", Range(0, 1)) = 0
        _Shape0Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape0Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape0Color ("Color", Color)       = (1, 0.5, 0.2, 1)
        _Shape0Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)

        // ---------- SHAPE 1 ----------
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

        // ---------- SHAPE 2 ----------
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

        // ---------- SHAPE 3 ----------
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

        // ---------- SHAPE 4 ----------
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

        // ---------- SHAPE 5 ----------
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

        // ---------- SHAPE 6 ----------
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

        // ---------- SHAPE 7 ----------
        [Header(Shape 7)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape7Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape7Op    ("Operation", Float)   = 0
        _Shape7Blend ("Blend", Range(0, 2)) = 0.3
        _Shape7Round ("Round", Range(0, 1)) = 0
        _Shape7Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape7Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape7Color ("Color", Color)       = (0.4, 0.8, 1, 1)
        _Shape7Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)

        // ---------- SHAPE 8 ----------
        [Header(Shape 8)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape8Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape8Op    ("Operation", Float)   = 0
        _Shape8Blend ("Blend", Range(0, 2)) = 0.3
        _Shape8Round ("Round", Range(0, 1)) = 0
        _Shape8Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape8Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape8Color ("Color", Color)       = (0.9, 0.6, 0.2, 1)
        _Shape8Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)

        // ---------- SHAPE 9 ----------
        [Header(Shape 9)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape9Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape9Op    ("Operation", Float)   = 0
        _Shape9Blend ("Blend", Range(0, 2)) = 0.3
        _Shape9Round ("Round", Range(0, 1)) = 0
        _Shape9Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape9Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape9Color ("Color", Color)       = (0.2, 0.8, 0.9, 1)
        _Shape9Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)

        // ---------- SHAPE 10 ----------
        [Header(Shape 10)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape10Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape10Op    ("Operation", Float)   = 0
        _Shape10Blend ("Blend", Range(0, 2)) = 0.3
        _Shape10Round ("Round", Range(0, 1)) = 0
        _Shape10Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape10Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape10Color ("Color", Color)       = (0.7, 0.2, 0.9, 1)
        _Shape10Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)

        // ---------- SHAPE 11 ----------
        [Header(Shape 11)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape11Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape11Op    ("Operation", Float)   = 0
        _Shape11Blend ("Blend", Range(0, 2)) = 0.3
        _Shape11Round ("Round", Range(0, 1)) = 0
        _Shape11Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape11Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape11Color ("Color", Color)       = (0.9, 0.5, 0.6, 1)
        _Shape11Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)

        // ---------- SHAPE 12 ----------
        [Header(Shape 12)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape12Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape12Op    ("Operation", Float)   = 0
        _Shape12Blend ("Blend", Range(0, 2)) = 0.3
        _Shape12Round ("Round", Range(0, 1)) = 0
        _Shape12Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape12Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape12Color ("Color", Color)       = (0.5, 0.9, 0.3, 1)
        _Shape12Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)

        // ---------- SHAPE 13 ----------
        [Header(Shape 13)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape13Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape13Op    ("Operation", Float)   = 0
        _Shape13Blend ("Blend", Range(0, 2)) = 0.3
        _Shape13Round ("Round", Range(0, 1)) = 0
        _Shape13Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape13Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape13Color ("Color", Color)       = (0.3, 0.4, 0.9, 1)
        _Shape13Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)

        // ---------- SHAPE 14 ----------
        [Header(Shape 14)]
        [Enum(None, 0, Sphere, 1, Box, 2, Torus, 3, Cylinder, 4, Capsule, 5, Octahedron, 6)]
        _Shape14Type  ("Type", Float)        = 0
        [Enum(Union, 0, Subtract, 1, Intersect, 2)]
        _Shape14Op    ("Operation", Float)   = 0
        _Shape14Blend ("Blend", Range(0, 2)) = 0.3
        _Shape14Round ("Round", Range(0, 1)) = 0
        _Shape14Pos   ("Position", Vector)   = (0, 0, 0, 0)
        _Shape14Size  ("Size", Vector)       = (1, 1, 1, 0)
        _Shape14Color ("Color", Color)       = (0.9, 0.8, 0.7, 1)
        _Shape14Mirror("Mirror (XY, XZ, YZ)", Vector) = (0, 0, 0, 0)
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }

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

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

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
                float4 _BoundsCenter;
                float  _BoundsRadius;

                float  _Shape0Type;  float  _Shape0Round;  float4 _Shape0Pos;  float4 _Shape0Size;  float4 _Shape0Color;  float4 _Shape0Mirror;
                float  _Shape1Type;  float  _Shape1Op;  float  _Shape1Blend;  float  _Shape1Round;  float4 _Shape1Pos;  float4 _Shape1Size;  float4 _Shape1Color;  float4 _Shape1Mirror;
                float  _Shape2Type;  float  _Shape2Op;  float  _Shape2Blend;  float  _Shape2Round;  float4 _Shape2Pos;  float4 _Shape2Size;  float4 _Shape2Color;  float4 _Shape2Mirror;
                float  _Shape3Type;  float  _Shape3Op;  float  _Shape3Blend;  float  _Shape3Round;  float4 _Shape3Pos;  float4 _Shape3Size;  float4 _Shape3Color;  float4 _Shape3Mirror;
                float  _Shape4Type;  float  _Shape4Op;  float  _Shape4Blend;  float  _Shape4Round;  float4 _Shape4Pos;  float4 _Shape4Size;  float4 _Shape4Color;  float4 _Shape4Mirror;
                float  _Shape5Type;  float  _Shape5Op;  float  _Shape5Blend;  float  _Shape5Round;  float4 _Shape5Pos;  float4 _Shape5Size;  float4 _Shape5Color;  float4 _Shape5Mirror;
                float  _Shape6Type;  float  _Shape6Op;  float  _Shape6Blend;  float  _Shape6Round;  float4 _Shape6Pos;  float4 _Shape6Size;  float4 _Shape6Color;  float4 _Shape6Mirror;
                float  _Shape7Type;  float  _Shape7Op;  float  _Shape7Blend;  float  _Shape7Round;  float4 _Shape7Pos;  float4 _Shape7Size;  float4 _Shape7Color;  float4 _Shape7Mirror;
                float  _Shape8Type;  float  _Shape8Op;  float  _Shape8Blend;  float  _Shape8Round;  float4 _Shape8Pos;  float4 _Shape8Size;  float4 _Shape8Color;  float4 _Shape8Mirror;
                float  _Shape9Type;  float  _Shape9Op;  float  _Shape9Blend;  float  _Shape9Round;  float4 _Shape9Pos;  float4 _Shape9Size;  float4 _Shape9Color;  float4 _Shape9Mirror;
                float  _Shape10Type; float  _Shape10Op; float  _Shape10Blend; float  _Shape10Round; float4 _Shape10Pos; float4 _Shape10Size; float4 _Shape10Color; float4 _Shape10Mirror;
                float  _Shape11Type; float  _Shape11Op; float  _Shape11Blend; float  _Shape11Round; float4 _Shape11Pos; float4 _Shape11Size; float4 _Shape11Color; float4 _Shape11Mirror;
                float  _Shape12Type; float  _Shape12Op; float  _Shape12Blend; float  _Shape12Round; float4 _Shape12Pos; float4 _Shape12Size; float4 _Shape12Color; float4 _Shape12Mirror;
                float  _Shape13Type; float  _Shape13Op; float  _Shape13Blend; float  _Shape13Round; float4 _Shape13Pos; float4 _Shape13Size; float4 _Shape13Color; float4 _Shape13Mirror;
                float  _Shape14Type; float  _Shape14Op; float  _Shape14Blend; float  _Shape14Round; float4 _Shape14Pos; float4 _Shape14Size; float4 _Shape14Color; float4 _Shape14Mirror;
            CBUFFER_END

            // Per-fragment cached scale (set once at start of frag).
            static float3 gObjScale;      // local → world multiplier (world size)
            static float3 gInvObjScale;   // world → local divisor
            static float  gMinScale;      // min component of gObjScale

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = pos.positionCS;
                OUT.positionWS = pos.positionWS;
                return OUT;
            }

            // ===================== SCALE HELPERS =====================
            float3 getObjectScale()
            {
                float3x3 o2w;
                o2w[0] = unity_ObjectToWorld._m00_m10_m20;
                o2w[1] = unity_ObjectToWorld._m01_m11_m21;
                o2w[2] = unity_ObjectToWorld._m02_m12_m22;
                return float3(length(o2w[0]), length(o2w[1]), length(o2w[2]));
            }

            // ===================== SDF =====================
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

            // ===================== SHAPE WITH WORLD-SPACE STRETCHING =====================
            // p is in LOCAL object space.
            // We divide by scale so that the "world-size" of the shape follows the object's
            // world size. A sphere of size 1 in an object scaled (3,1,1) becomes a 3×1×1
            // ellipsoid in world space.
            float evalShape(float3 p, float type, float3 pos, float3 size, float round)
            {
                float3 q = (p - pos) * gInvObjScale;
                float3 s = max(size.xyz - round, 0.0);
                float d;

                if (type < 1.5)      d = sdSphere(q, s.x);
                else if (type < 2.5) d = sdBox(q, s);
                else if (type < 3.5) d = sdTorus(q, size.xy);
                else if (type < 4.5) d = sdCylinderY(q, s.x, s.y);
                else if (type < 5.5) d = sdCapsuleY(q, s.x, s.y);
                else if (type < 6.5) d = sdOctahedron(q, s.x);
                else return 1e5;

                // Convert SDF distance back to local units so the marcher stays safe.
                return (d - round) * gMinScale;
            }

            // ===================== MIRROR FOLD =====================
            float3 applyMirrorFold(float3 p, float3 m)
            {
                if (m.x > 0.5) p.z = abs(p.z);
                if (m.y > 0.5) p.y = abs(p.y);
                if (m.z > 0.5) p.x = abs(p.x);
                return p;
            }

            float evalShapeMirrored(float3 p, float type, float3 pos, float3 size, float round, float3 mirror)
            {
                float3 pf   = applyMirrorFold(p,   mirror);
                float3 posf = applyMirrorFold(pos, mirror);
                return evalShape(pf, type, posf, size, round);
            }

            // ===================== BOOLEAN COMBINE =====================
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

            // ===================== MAP =====================
            float2 map(float3 p)
            {
                float2 result = float2(1e5, 0.0);

                if (_Shape0Type > 0.5)
                {
                    result.x = evalShapeMirrored(p, _Shape0Type, _Shape0Pos.xyz, _Shape0Size.xyz, _Shape0Round, _Shape0Mirror.xyz);
                }

                #define APPLY_SHAPE(idx) \
                    if (_Shape##idx##Type > 0.5) { \
                        float d = evalShapeMirrored(p, _Shape##idx##Type, _Shape##idx##Pos.xyz, _Shape##idx##Size.xyz, _Shape##idx##Round, _Shape##idx##Mirror.xyz); \
                        result = combineShapes(result, float2(d, float(idx)), _Shape##idx##Op, _Shape##idx##Blend); \
                    }

                APPLY_SHAPE(1)
                APPLY_SHAPE(2)
                APPLY_SHAPE(3)
                APPLY_SHAPE(4)
                APPLY_SHAPE(5)
                APPLY_SHAPE(6)
                APPLY_SHAPE(7)
                APPLY_SHAPE(8)
                APPLY_SHAPE(9)
                APPLY_SHAPE(10)
                APPLY_SHAPE(11)
                APPLY_SHAPE(12)
                APPLY_SHAPE(13)
                APPLY_SHAPE(14)

                #undef APPLY_SHAPE

                return result;
            }

            // ===================== NORMAL =====================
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

            // ===================== SHADOW =====================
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

            // ===================== AO =====================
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

            // ===================== FRAGMENT =====================
            float4 frag (Varyings IN) : SV_Target
            {
                // Cache scale once per fragment.
                gObjScale    = getObjectScale();
                gInvObjScale = 1.0 / max(gObjScale, 1e-5);
                gMinScale    = min(gObjScale.x, min(gObjScale.y, gObjScale.z));

                // Camera + ray in LOCAL object space.
                // The scene will be stretched in this local space by gInvObjScale.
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

                float3 p = ro + rd * t;
                float3 nLocal = calcNormal(p);

                // Normal from local to world.
                float3x3 o2w = (float3x3)unity_ObjectToWorld;
                float3 n = normalize(mul(nLocal, o2w));

                float3 albedo;
                if      (matID < 0.5)  albedo = _Shape0Color.rgb;
                else if (matID < 1.5)  albedo = _Shape1Color.rgb;
                else if (matID < 2.5)  albedo = _Shape2Color.rgb;
                else if (matID < 3.5)  albedo = _Shape3Color.rgb;
                else if (matID < 4.5)  albedo = _Shape4Color.rgb;
                else if (matID < 5.5)  albedo = _Shape5Color.rgb;
                else if (matID < 6.5)  albedo = _Shape6Color.rgb;
                else if (matID < 7.5)  albedo = _Shape7Color.rgb;
                else if (matID < 8.5)  albedo = _Shape8Color.rgb;
                else if (matID < 9.5)  albedo = _Shape9Color.rgb;
                else if (matID < 10.5) albedo = _Shape10Color.rgb;
                else if (matID < 11.5) albedo = _Shape11Color.rgb;
                else if (matID < 12.5) albedo = _Shape12Color.rgb;
                else if (matID < 13.5) albedo = _Shape13Color.rgb;
                else                   albedo = _Shape14Color.rgb;

                float3 lightDir = normalize(_LightDir.xyz);
                float  diff     = max(dot(n, lightDir), 0.0);

                bool cheap = (t < _CloseFadeDist);

                float shadow = 1.0;
                if (!cheap && diff > 0.001)
                    shadow = softShadow(p + nLocal * 0.01, lightDir, 0.02, 10.0, 8.0);

                float ao = cheap ? 1.0 : calcAO(p, nLocal);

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