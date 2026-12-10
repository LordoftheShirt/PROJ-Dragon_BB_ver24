Shader "Custom/MinimapBiomeMask"
{
    Properties
    {
        [inrange] _StencilID("Stencil ID", Range(0, 255)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent+1" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Blend Zero One
            ZWrite Off
            ZTest Always

            Stencil
            {
                Ref [_StencilID]
                Comp Always
                Pass Replace
            }
        }
    }
}
