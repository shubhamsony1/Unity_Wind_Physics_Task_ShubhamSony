// CTI_PlayerBendSG.hlsl
// Drop this file next to your other CTI shader includes.
// Reference it in a Custom Function node (File mode) with function name: CTI_PlayerBendSG
//
// Wiring (in ShaderGraph):
//   IN:  PositionOS   <- o_PositionOS from CTI_AnimateVertexSG
//   IN:  NormalOS     <- o_NormalOS   from CTI_AnimateVertexSG
//   IN:  PlayerPosWS  <- _PlayerPos   property (Vector3)
//   IN:  BendRadius   <- _PlayerBendRadius  property (Float, default 1.5)
//   IN:  BendStrength <- _PlayerBendStrength property (Float, default 1.0)
//   IN:  BendFalloff  <- _PlayerBendFalloff  property (Float, default 2.0)
//   OUT: o_PositionOS -> VertexDescription.Position
//   OUT: o_NormalOS   -> VertexDescription.Normal
//
// ──────────────────────────────────────────────────────────────────────────────

void CTI_PlayerBendSG(
    float3 PositionOS,       // vertex position in object space (from CTI_AnimateVertexSG)
    float3 NormalOS,         // vertex normal  in object space (from CTI_AnimateVertexSG)
    float3 PlayerPosWS,      // player world position  (_PlayerPos set by C# script)
    float  BendRadius,       // radius of influence in world units  (e.g. 1.5)
    float  BendStrength,     // max bend amount in world units      (e.g. 1.0)
    float  BendFalloff,      // falloff sharpness – higher = sharper edge (e.g. 2.0)
    out float3 o_PositionOS,
    out float3 o_NormalOS
)
{
    // ── 1. Object → World ────────────────────────────────────────────────────
    float3 posWS = TransformObjectToWorld(PositionOS);

    // ── 2. XZ distance from player ───────────────────────────────────────────
    float2 toVertex2D = posWS.xz - PlayerPosWS.xz;
    float  dist       = length(toVertex2D);

    // ── 3. Bend direction: away from player (XZ only) ────────────────────────
    float2 bendDir2D = (dist > 0.001) ? (toVertex2D / dist) : float2(0.0, 1.0);

    // ── 4. Smooth falloff ─────────────────────────────────────────────────────
    //   falloff = 1.0 right at the player, ramps to 0 at BendRadius
    float falloff = 1.0 - saturate(dist / max(BendRadius, 0.001));
    falloff = pow(falloff, max(BendFalloff, 0.01));

    // ── 5. Height mask ────────────────────────────────────────────────────────
    //   Grass/foliage pivots at Y=0 (base). Vertices near the base don't move;
    //   tips bend the most. posOS.y is a good proxy when pivot is at ground.
    //   For trunks (which start above ground) set BendStrength = 0 on that material.
    float heightMask = saturate(PositionOS.y);

    // ── 6. World-space bend offset (horizontal only) ─────────────────────────
    float3 bendWS = float3(bendDir2D.x, 0.0, bendDir2D.y)
                  * falloff * BendStrength * heightMask;

    // ── 7. World direction → Object direction ─────────────────────────────────
    float3 bendOS = TransformWorldToObjectDir(bendWS);

    // ── 8. Output ─────────────────────────────────────────────────────────────
    o_PositionOS = PositionOS + bendOS;

    // Rotate normal to match the bent direction so lighting stays correct.
    // A simple perpendicular tilt: normal leans opposite to the bend.
    float3 bentNormalOS = normalize(NormalOS - bendOS * 0.5);
    o_NormalOS = lerp(NormalOS, bentNormalOS, falloff * heightMask);
}
