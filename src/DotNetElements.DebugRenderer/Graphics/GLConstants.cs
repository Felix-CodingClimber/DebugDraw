namespace DotNetElements.DebugRenderer.Core.Graphics;

internal static class GLConst
{
    public const int GLFalse = 0;

    public const uint PrimitiveType_Lines = 0x1;
    public const uint PrimitiveType_Triangles = 0x4;

    public const uint DrawElementsType_UnsignedInt = 0x1405;

    public const uint GLEnum_CullFace = 0xB44;
    public const uint GLEnum_DepthTest = 0xB71;
    public const uint GLEnum_Blend = 0xBE2;
    public const uint DepthFunction_Lequal = 0x203;
    public const uint BlendingFactor_SrcAlpha = 0x302;
    public const uint BlendingFactor_OneMinusSrcAlpha = 0x303;
    public const uint GetPName_DepthFunc = 0xB74;
    public const uint GetPName_BlendSrc = 0xBE1;
    public const uint GetPName_BlendDst = 0xBE0;

    public const uint BufferTargetARB_ShaderStorageBuffer = 0x90D2;
    public const uint BufferTargetARB_DrawIndirectBuffer = 0x8F3F;
    public const uint BufferTargetARB_ElementArrayBuffer = 0x8893;
    public const uint BufferStorageMask_None = 0;
    public const uint VertexBufferObjectUsage_StaticDraw = 0x88E4;
    public const uint VertexBufferObjectUsage_DynamicDraw = 0x88E8;
    public const uint BufferStorageMask_MapWriteBit = 0x2;
    public const uint BufferStorageMask_MapPersistentBit = 0x40;
    public const uint BufferStorageMask_MapCoherentBit = 0x80;
    public const uint MapBufferAccessMask_WriteBit = 0x2;
    public const uint MapBufferAccessMask_PersistentBit = 0x40;
    public const uint MapBufferAccessMask_CoherentBit = 0x80;

    public const uint ShaderType_VertexShader = 0x8B31;
    public const uint ShaderType_FragmentShader = 0x8B30;
    public const uint ShaderParameterName_CompileStatus = 0x8B81;
    public const uint ProgramPropertyARB_LinkStatus = 0x8B82;
    public const uint ProgramInterface_Uniform = 0x92E1;
    public const uint ProgramInterfacePName_ActiveResources = 0x92F5;
    public const uint ProgramInterfacePName_MaxNameLength = 0x92F6;
    public const uint ProgramResourceProperty_BlockIndex = 0x92FD;
    public const uint ProgramResourceProperty_NameLength​ = 0x92F9;
    public const uint ProgramResourceProperty_Location = 0x930E;

}