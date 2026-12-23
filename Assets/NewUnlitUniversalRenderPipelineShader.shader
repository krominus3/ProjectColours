Shader "Custom/RaymarchingShapes"
{
    Properties
    {
        [Header(Render Settings)]
        _LightDir       ("Light Direction", Vector)   = (0.5, 0.8, 0.3, 0)
        _AmbientColor   ("Ambient", Color)            = (0.15, 0.15, 0.2, 1)
        _MaxSteps       ("Max Steps", Range(16, 256)) = 128
        _MaxDistance    ("Max Distance", Float)       = 100
        _SurfaceEps     ("Surface Epsilon", Float)    = 0.001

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
        _Shape0Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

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
        _Shape1Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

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
        _Shape2Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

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
        _Shape3Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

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
        _Shape4Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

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
        _Shape5Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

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
        _Shape6Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)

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
        _Shape7Rot   ("Rot Copies (X, Y, Z)", Vector) = (1, 1, 1, 0)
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
                float4 _BoundsCenter;
                float  _BoundsRadius;

                float  _Shape0Type;  float  _Shape0Round;  float4 _Shape0Pos;  float4 _Shape0Size;  float4 _Shape0Color;  float4 _Shape0Mirror;  float4 _Shape0Rot;
                float  _Shape1Type;  float  _Shape1Op;  float  _Shape1Blend;  float  _Shape1Round;  float4 _Shape1Pos;  float4 _Shape1Size;  float4 _Shape1Color;  float4 _Shape1Mirror;  float4 _Shape1Rot;
                float  _Shape2Type;  float  _Shape2Op;  float  _Shape2Blend;  float  _Shape2Round;  float4 _Shape2Pos;  float4 _Shape2Size;  float4 _Shape2Color;  float4 _Shape2Mirror;  float4 _Shape2Rot;
                float  _Shape3Type;  float  _Shape3Op;  float  _Shape3Blend;  float  _Shape3Round;  float4 _Shape3Pos;  float4 _Shape3Size;  float4 _Shape3Color;  float4 _Shape3Mirror;  float4 _Shape3Rot;
                float  _Shape4Type;  float  _Shape4Op;  float  _Shape4Blend;  float  _Shape4Round;  float4 _Shape4Pos;  float4 _Shape4Size;  float4 _Shape4Color;  float4 _Shape4Mirror;  float4 _Shape4Rot;
                float  _Shape5Type;  float  _Shape5Op;  float  _Shape5Blend;  float  _Shape5Round;  float4 _Shape5Pos;  float4 _Shape5Size;  float4 _Shape5Color;  float4 _Shape5Mirror;  float4 _Shape5Rot;
                float  _Shape6Type;  float  _Shape6Op;  float  _Shape6Blend;  float  _Shape6Round;  float4 _Shape6Pos;  float4 _Shape6Size;  float4 _Shape6Color;  float4 _Shape6Mirror;  float4 _Shape6Rot;
                float  _Shape7Type;  float  _Shape7Op;  float  _Shape7Blend;  float  _Shape7Round;  float4 _Shape7Pos;  float4 _Shape7Size;  float4 _Shape7Color;  float4 _Shape7Mirror;  float4 _Shape7Rot;
            CBUFFER_END

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = pos.positionCS;
                OUT.positionWS = pos.positionWS;
                return OUT;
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

            // ===================== SHAPE WITH ROUNDING =====================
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

            // ===================== ROTATION HELPERS =====================
            float3 rotateX(float3 p, float a) {
                float c = cos(a), s = sin(a);
                return float3(p.x, c*p.y - s*p.z, s*p.y + c*p.z);
            }
            float3 rotateY(float3 p, float a) {
                float c = cos(a), s = sin(a);
                return float3(c*p.x + s*p.z, p.y, -s*p.x + c*p.z);
            }
            float3 rotateZ(float3 p, float a) {
                float c = cos(a), s = sin(a);
                return float3(c*p.x - s*p.y, s*p.x + c*p.y, p.z);
            }

            // ===================== MIRROR FOLD =====================
            // m.x > 0.5: зеркало относительно XY (свёртка Z)
            // m.y > 0.5: зеркало относительно XZ (свёртка Y)
            // m.z > 0.5: зеркало относительно YZ (свёртка X)
            float3 applyMirrorFold(float3 p, float3 m)
            {
                if (m.x > 0.5) p.z = abs(p.z);
                if (m.y > 0.5) p.y = abs(p.y);
                if (m.z > 0.5) p.x = abs(p.x);
                return p;
            }

            // ===================== BOOLEAN COMBINE =====================
            float2 combineShapes(float2 a, float2 b, float op, float k)
            {
                float dA = a.x, idA = a.y;
                float dB = b.x, idB = b.y;

                if (op < 0.5) // Union
                {
                    if (k < 0.0001)
                        return (dB < dA) ? float2(dB, idB) : float2(dA, idA);
                    float h = clamp(0.5 + 0.5 * (dB - dA) / k, 0.0, 1.0);
                    float d = lerp(dB, dA, h) - k * h * (1.0 - h);
                    return float2(d, (h > 0.5) ? idA : idB);
                }
                else if (op < 1.5) // Subtract
                {
                    if (k < 0.0001)
                        return float2(max(dA, -dB), (-dB > dA) ? idB : idA);
                    float h = clamp(0.5 + 0.5 * (dA + dB) / k, 0.0, 1.0);
                    float d = lerp(-dB, dA, h) + k * h * (1.0 - h);
                    return float2(d, (h > 0.5) ? idA : idB);
                }
                else // Intersect
                {
                    if (k < 0.0001)
                        return float2(max(dA, dB), (dB > dA) ? idB : idA);
                    float h = clamp(0.5 + 0.5 * (dA - dB) / k, 0.0, 1.0);
                    float d = lerp(dB, dA, h) + k * h * (1.0 - h);
                    return float2(d, (h > 0.5) ? idA : idB);
                }
            }

            // ===================== APPLY SHAPE WITH COPIES =====================
            // Создаёт Nx * Ny * Nz копий формы через повороты вокруг X/Y/Z,
            // применяет mirror к каждой копии, объединяет копии через min (union),
            // затем комбинирует с result через boolean op.

            float2 applyShapeCopies(
                float2 result,
                float3 p,
                float type, float3 pos, float3 size, float rounding,
                float3 mirror, float3 rotCount,
                float op, float blend, float shapeID
            )
            {
                // floor(x + 0.5) — устойчивее к float-неточности и не конфликтует с именами
                int Nx = clamp((int)floor(rotCount.x + 0.5), 1, 8);
                int Ny = clamp((int)floor(rotCount.y + 0.5), 1, 8);
                int Nz = clamp((int)floor(rotCount.z + 0.5), 1, 8);

                float d_copies = 1e5;

                for (int kx = 0; kx < Nx; kx++)
                {
                    float ax = 2.0 * PI * kx / Nx;
                    for (int ky = 0; ky < Ny; ky++)
                    {
                        float ay = 2.0 * PI * ky / Ny;
                        for (int kz = 0; kz < Nz; kz++)
                        {
                            float az = 2.0 * PI * kz / Nz;

                            float3 p_rot = rotateX(rotateY(rotateZ(p, -az), -ay), -ax);

                            float3 pf   = applyMirrorFold(p_rot, mirror);
                            float3 posf = applyMirrorFold(pos, mirror);

                            float d = evalShape(pf, type, posf, size, rounding);
                            d_copies = min(d_copies, d);
                        }
                    }
                }

                return combineShapes(result, float2(d_copies, shapeID), op, blend);
}

            // ===================== MAP =====================
            float2 map(float3 p)
            {
                float2 result = float2(1e5, 0.0);

                // Shape 0 - base (op = Union, blend = 0 → min)
                if (_Shape0Type > 0.5)
                {
                    result = applyShapeCopies(
                        result, p,
                        _Shape0Type, _Shape0Pos.xyz, _Shape0Size.xyz, _Shape0Round,
                        _Shape0Mirror.xyz, _Shape0Rot.xyz,
                        0.0, 0.0, 0.0
                    );
                }

                // Shapes 1-7 - с boolean
                #define APPLY_SHAPE(idx) \
                    if (_Shape##idx##Type > 0.5) { \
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
                APPLY_SHAPE(7)

                #undef APPLY_SHAPE

                return result;
            }

            // ===================== NORMAL =====================
            float3 calcNormal(float3 p)
            {
                const float2 e = float2(1.0, -1.0) * 0.001;
                return normalize(
                    e.xyy * map(p + e.xyy).x +
                    e.yyx * map(p + e.yyx).x +
                    e.yxy * map(p + e.yxy).x +
                    e.xxx * map(p + e.xxx).x
                );
            }

            // ===================== SHADOW =====================
            float softShadow(float3 ro, float3 rd, float mint, float maxt, float k)
            {
                float res = 1.0, t = mint;
                for (int i = 0; i < 20; i++)
                {
                    float h = map(ro + rd * t).x;
                    if (h < 0.001) return 0.0;
                    res = min(res, k * h / t);
                    if (res < 0.01) return 0.0;
                    t += clamp(h, 0.02, 0.3);
                    if (t > maxt) break;
                }
                return clamp(res, 0.0, 1.0);
            }

            // ===================== AO =====================
            float calcAO(float3 p, float3 n)
            {
                float occ = 0.0, sca = 1.0;
                for (int i = 0; i < 4; i++)
                {
                    float h = 0.01 + 0.14 * i;
                    float d = map(p + n * h).x;
                    occ += (h - d) * sca;
                    sca *= 0.9;
                }
                return clamp(1.0 - 3.0 * occ, 0.0, 1.0);
            }

            // ===================== FRAGMENT =====================
            float4 frag (Varyings IN) : SV_Target
            {
                float3 objPos = TransformObjectToWorld(float3(0, 0, 0));
                float3 ro = _WorldSpaceCameraPos - objPos;
                float3 rd = normalize(IN.positionWS - _WorldSpaceCameraPos);

                if (_BoundsRadius > 0.001)
                {
                    float3 oc = ro - _BoundsCenter.xyz;
                    float b = dot(oc, rd);
                    float c = dot(oc, oc) - _BoundsRadius * _BoundsRadius;
                    if (b * b - c < 0.0) return float4(0.0, 0.0, 0.0, 0.0);
                }

                float t = 0.0, matID = -1.0;
                bool hit = false;

                int maxSteps = (int)_MaxSteps;
                for (int i = 0; i < maxSteps; i++)
                {
                    float3 p = ro + rd * t;
                    float2 res = map(p);
                    if (res.x < _SurfaceEps) { hit = true; matID = res.y; break; }
                    t += res.x;
                    if (t > _MaxDistance) break;
                }

                if (!hit) return float4(0.0, 0.0, 0.0, 0.0);

                float3 p = ro + rd * t;
                float3 n = calcNormal(p);

                // ---- Material color by ID (8 shapes) ----
                float3 albedo;
                if      (matID < 0.5) albedo = _Shape0Color.rgb;
                else if (matID < 1.5) albedo = _Shape1Color.rgb;
                else if (matID < 2.5) albedo = _Shape2Color.rgb;
                else if (matID < 3.5) albedo = _Shape3Color.rgb;
                else if (matID < 4.5) albedo = _Shape4Color.rgb;
                else if (matID < 5.5) albedo = _Shape5Color.rgb;
                else if (matID < 6.5) albedo = _Shape6Color.rgb;
                else                  albedo = _Shape7Color.rgb;

                float3 lightDir = normalize(_LightDir.xyz);
                float  diff     = max(dot(n, lightDir), 0.0);

                float shadow = 1.0;
                if (diff > 0.001)
                    shadow = softShadow(p + n * 0.01, lightDir, 0.01, 10.0, 8.0);

                float ao  = calcAO(p, n);
                float rim = pow(1.0 - max(dot(n, -rd), 0.0), 3.0);

                float3 hVec = normalize(lightDir - rd);
                float  spec = pow(max(dot(n, hVec), 0.0), 32.0) * 0.5;

                float3 col = albedo * (diff * shadow * 0.9 + _AmbientColor.rgb) * ao;
                col += spec * shadow * ao;
                col += rim * 0.3 * albedo;

                return float4(col, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}