using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using FrostySdk.IO;
using FrostySdk.Managers;
using System.Diagnostics;
using System.Runtime.InteropServices;
using FrostySdk;
using FrostySdk.Managers.Entries;
using FrostySdk.Resources;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;

namespace MeshSetPlugin.Resources
{
    internal class MeshContainer
    {
        public class RelocPtr
        {
            public string Type;
            public long Offset;
            public object Data;
            public long DataOffset;

            public RelocPtr(string type, object data)
            {
                Type = type;
                Data = data;
            }
        }

        public class RelocArray : RelocPtr
        {
            public int Count;

            public RelocArray(string type, int count, object arrayData)
                : base(type, arrayData)
            {
                Count = count;
            }
        }

        private List<RelocPtr> relocPtrs = new List<RelocPtr>();
        private Dictionary<RelocPtr, string> strings = new Dictionary<RelocPtr, string>();

        public MeshContainer()
        {
        }

        public void AddString(object obj, string data, bool ignoreNull = false)
        {
            RelocPtr ptr = new RelocPtr("STR", obj);

            relocPtrs.Add(ptr);
            strings.Add(ptr, data + ((ignoreNull) ? "" : "\0"));
        }

        public void AddRelocPtr(string type, object obj)
        {
            relocPtrs.Add(new RelocPtr(type, obj));
        }

        public void WriteRelocPtr(string type, object obj, NativeWriter writer)
        {
            RelocPtr ptr = FindRelocPtr(type, obj);
            ptr.Offset = writer.Position;
            writer.Write(0xdeadbeefdeadbeef);
        }

        public void AddRelocArray(string type, int count, object arrayObj)
        {
            relocPtrs.Add(new RelocArray(type, count, arrayObj));
        }

        public void WriteRelocArray(string type, object arrayObj, NativeWriter writer)
        {
            RelocArray array = FindRelocPtr(type, arrayObj) as RelocArray;
            array.Offset = writer.Position + 4;
            writer.Write(array.Count);
            writer.Write(0xdeadbeefdeadbeef);
        }

        public void AddOffset(string type, object data, NativeWriter writer)
        {
            RelocPtr ptr = FindRelocPtr(type, data);
            if (ptr != null)
            {
                ptr.DataOffset = writer.Position;
            }
        }

        public void WriteStrings(NativeWriter writer)
        {
            foreach (var ptr in strings.Keys)
            {
                ptr.DataOffset = writer.Position;
                writer.WriteFixedSizedString(strings[ptr], strings[ptr].Length);
            }
        }

        public void FixupRelocPtrs(NativeWriter writer)
        {
            // fixup pointers
            foreach (RelocPtr ptr in relocPtrs)
            {
                writer.Position = ptr.Offset;
                writer.Write(ptr.DataOffset);
            }
        }

        public void WriteRelocTable(NativeWriter writer)
        {
            // relocation table
            writer.Position = writer.Length;
            foreach (RelocPtr ptr in relocPtrs)
            {
                writer.Write((uint)ptr.Offset);
            }
        }

        private RelocPtr FindRelocPtr(string type, object obj)
        {
            foreach (var ptr in relocPtrs)
            {
                if (ptr.Type == type && ptr.Data.Equals(obj))
                {
                    return ptr;
                }
            }
            return null;
        }
    }

    #region -- Helpers --
    internal static class ReaderExtensions
    {
        public static Vec3 ReadVec3(this NativeReader reader)
        {
            Vec3 vec = new Vec3
            {
                x = reader.ReadFloat(),
                y = reader.ReadFloat(),
                z = reader.ReadFloat(),
                pad = reader.ReadFloat() // padding
            };

            return vec;
        }
        public static Vec2 ReadVec2(this NativeReader reader)
        {
            Vec2 vec = new Vec2
            {
                x = reader.ReadFloat(),
                y = reader.ReadFloat()
            };
            return vec;
        }
        public static AxisAlignedBox2 ReadAxisAlignedBox2(this NativeReader reader)
        {
            AxisAlignedBox2 aab = new AxisAlignedBox2
            {
                min = reader.ReadVec2(),
                max = reader.ReadVec2()
            };
            return aab;
        }
        public static AxisAlignedBox ReadAxisAlignedBox(this NativeReader reader)
        {
            AxisAlignedBox aab = new AxisAlignedBox
            {
                min = reader.ReadVec3(),
                max = reader.ReadVec3()
            };
            return aab;
        }
        public static LinearTransform ReadLinearTransform(this NativeReader reader)
        {
            LinearTransform lt = new LinearTransform
            {
                right = reader.ReadVec3(),
                up = reader.ReadVec3(),
                forward = reader.ReadVec3(),
                trans = reader.ReadVec3()
            };
            return lt;
        }
    }
    internal static class WriterExtensions
    {
        public static void Write(this NativeWriter writer, Vec3 vec)
        {
            writer.Write(vec.x);
            writer.Write(vec.y);
            writer.Write(vec.z);
            writer.Write(vec.pad); // padding
        }
        public static void Write(this NativeWriter writer, AxisAlignedBox aab)
        {
            writer.Write(aab.min);
            writer.Write(aab.max);
        }
        public static void Write(this NativeWriter writer, LinearTransform lt)
        {
            writer.Write(lt.right);
            writer.Write(lt.up);
            writer.Write(lt.forward);
            writer.Write(lt.trans);
        }
    }
    #endregion

    #region -- Enumerations --
    public enum MeshType
    {
        MeshType_Rigid = 0,
        MeshType_Skinned = 1,
        MeshType_Composite = 2,
    }

    public enum IndexBufferFormat
    {
        IndexBufferFormat_16Bit = 0x0,
        IndexBufferFormat_32Bit = 0x1,
    }

    public enum PrimitiveType
    {
        PrimitiveType_PointList = 0x0,
        PrimitiveType_LineList = 0x1,
        PrimitiveType_LineStrip = 0x2,
        PrimitiveType_TriangleList = 0x3,
        PrimitiveType_TriangleStrip = 0x5,
        PrimitiveType_QuadList = 0x7,
        PrimitiveType_XenonRectList = 0x8,
        PrimitiveType_TrianglePatch = 0x9,
        PrimitiveTypeCount = 0xA,
    };

    [Flags]
    public enum MeshLayoutFlags : uint
    {
        IsBaseLod = 1 << 0,
        StreamInstancingEnable = 1 << 4,
        StreamingEnable = 1 << 6,
        VertexAnimationEnable = 1 << 7,
        Deformation = 1 << 8,
        MultiStreamEnable = 1 << 9,
        SubsetSortingEnable = 1 << 10,
        Inline = 1 << 11,
        AlternateBatchSorting = 1 << 12,
        ProjectedDecalsEnable = 1 << 15,
        ClothEnabled = 1 << 16,
        SrvEnable = 1 << 17,
        IsMeshFront = 1 << 28,
        IsDataAvailable = 1 << 29
    }

    [Flags]
    public enum MeshSetLayoutFlags : ulong
    {
        StreamingEnable = 1ul << 0,
        HalfResRenderEnable = 1ul << 1,
        StreamInstancingEnable = 1ul << 2,
        MovableParts = 1ul << 3,
        DrawProcessEnable = 1ul << 4,
        StreamingEnableAlways = 1ul << 5,
        DeformationEnable = 1ul << 6,
        UseLastLodForShadow = 1ul << 8,

        CastShadowLowEnable = 1ul << 9,
        CastShadowMediumEnable = 1ul << 10,
        CastShadowHighEnable = 1ul << 11,
        CastShadowUltraEnable = 1ul << 12,

        CastDynamicReflectionLowEnable = 1ul << 13,
        CastDynamicReflectionMediumEnable = 1ul << 14,
        CastDynamicReflectionHighEnable = 1ul << 15,
        CastDynamicReflectionUltraEnable = 1ul << 16,

        CastPlanarReflectionLowEnable = 1ul << 17,
        CastPlanarReflectionMediumEnable = 1ul << 18,
        CastPlanarReflectionHighEnable = 1ul << 19,
        CastPlanarReflectionUltraEnable = 1ul << 20,

        CastStaticReflectionLowEnable = 1ul << 21,
        CastStaticReflectionMediumEnable = 1ul << 22,
        CastStaticReflectionHighEnable = 1ul << 23,
        CastStaticReflectionUltraEnable = 1ul << 24,

        SubsetSortingEnable = 1ul << 26,
        LodFadeEnable = 1ul << 27,
        ProjectedDecalsEnable = 1ul << 28,
        ClothEnable = 1ul << 29,
        ZPassEnable = 1ul << 30,

        CastDistantShadowCache = 1ul << 31,

        // FIFA extra
        CastPlanarShadowLowEnable = 1ul << 32,
        CastPlanarShadowMediumEnable = 1ul << 33,
        CastPlanarShadowHighEnable = 1ul << 34,
        CastPlanarShadowUltraEnable = 1ul << 35,

        CastShadowInBakedLowEnable = 1ul << 36,
        CastShadowInBakedMediumEnable = 1ul << 37,
        CastShadowInBakedHighEnable = 1ul << 38,
        CastShadowInBakedUltraEnable = 1ul << 39,

        ForwardDepthPassEnable = 1ul << 40
    }

    public enum MeshSubsetCategory
    {
        MeshSubsetCategory_Opaque = 0x0,
        MeshSubsetCategory_Transparent = 0x1,
        MeshSubsetCategory_TransparentDecal = 0x2,
        MeshSubsetCategory_ZOnly = 0x3,
        MeshSubsetCategory_Shadow = 0x4,
        MeshSubsetCategoryCount = 0x5,
    }

    [Flags]
    public enum MeshSubsetCategoryFlags : ushort
    {
        MeshSubsetCategoryFlags_Opaque = 1 << 0,
        MeshSubsetCategoryFlags_Transparent = 1 << 1,
        MeshSubsetCategoryFlags_TransparentDecal = 1 << 2,
        MeshSubsetCategoryFlags_ZOnly = 1 << 3,
        MeshSubsetCategoryFlags_Shadow = 1 << 4,
        MeshSubsetCategoryFlags_DynamicReflection = 1 << 5, // DAI
        MeshSubsetCategoryFlags_PlanarReflection = 1 << 6,  // DAI
        MeshSubsetCategoryFlags_StaticReflection = 1 << 7,
        MeshSubsetCategoryFlags_ShadowOverride = 1 << 8,
        MeshSubsetCategoryFlags_DynamicReflectionOverride = 1 << 9,
        MeshSubsetCategoryFlags_PlanarReflectionOverride = 1 << 10,
        MeshSubsetCategoryFlags_StaticReflectionOverride = 1 << 11,
        MeshSubsetCategoryFlags_SunShadow = 1 << 12,
        MeshSubsetCategoryFlags_SunShadowOverride = 1 << 13,
        MeshSubsetCategoryFlags_LocalShadow = 1 << 14,
        MeshSubsetCategoryFlags_LocalShadowOverride = 1 << 15,

        MeshSubsetCategoryFlags_Normal = 0x7,
        MeshSubsetCategoryFlags_AllShadow = 0x5010,
        MeshSubsetCategoryFlags_All = 0xFFFF,
    }
    #endregion

    #region -- Structures --
    public struct Vec3
    {
        public float x, y, z;
        internal float pad;

        public static bool operator ==(Vec3 left, Vec3 right)
        {
            return left.Equals(right);
        }
        public static bool operator !=(Vec3 left, Vec3 right)
        {
            return !left.Equals(right);
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        public override bool Equals(object obj)
        {
            Vec3 v3 = (Vec3)obj;
            return v3.x == x && v3.y == y && v3.z == z && v3.pad == pad;
        }
    }
    public struct Vec2
    {
        public float x, y;

        public static bool operator ==(Vec2 left, Vec2 right)
        {
            return left.Equals(right);
        }
        public static bool operator !=(Vec2 left, Vec2 right)
        {
            return !left.Equals(right);
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        public override bool Equals(object obj)
        {
            Vec2 v2 = (Vec2)obj;
            return v2.x == x && v2.y == y;
        }
    }
    public struct AxisAlignedBox2
    {
        public Vec2 min;
        public Vec2 max;

        public static bool operator ==(AxisAlignedBox2 left, AxisAlignedBox2 right)
        {
            return left.Equals(right);
        }
        public static bool operator !=(AxisAlignedBox2 left, AxisAlignedBox2 right)
        {
            return !left.Equals(right);
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        public override bool Equals(object obj)
        {
            AxisAlignedBox2 aab2 = (AxisAlignedBox2)obj;
            return aab2.min == min && aab2.max == max;
        }
    }
    public struct AxisAlignedBox
    {
        public Vec3 min, max;

        public static bool operator ==(AxisAlignedBox left, AxisAlignedBox right)
        {
            return left.Equals(right);
        }
        public static bool operator !=(AxisAlignedBox left, AxisAlignedBox right)
        {
            return !left.Equals(right);
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        public override bool Equals(object obj)
        {
            AxisAlignedBox aab = (AxisAlignedBox)obj;
            return aab.min == min && aab.max == max;
        }
    }
    public struct LinearTransform
    {
        public Vec3 right, up, forward, trans;

        public static bool operator ==(LinearTransform left, LinearTransform right)
        {
            return left.Equals(right);
        }
        public static bool operator !=(LinearTransform left, LinearTransform right)
        {
            return !left.Equals(right);
        }
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
        public override bool Equals(object obj)
        {
            LinearTransform lt = (LinearTransform)obj;
            return lt.right == right && lt.up == up && lt.forward == forward && lt.trans == trans;
        }
    }
    #endregion

    #region -- Mesh --

    #region -- Section --
    public class MeshSetSection
    {
        public TangentSpaceCompressionType TangentSpaceCompressionType;
        public string Name => m_materialName;
        public int MaterialId => m_materialId;
        public uint LightMapUvMappingIndex => m_lightMapUvMappingIndex;
        public uint PrimitiveCount { get => m_primitiveCount; set => m_primitiveCount = value; }
        public uint StartIndex { get => m_startIndex; set => m_startIndex = value; }
        public uint VertexOffset { get => m_vertexOffset; set => m_vertexOffset = value; }
        public uint VertexCount { get => m_vertexCount; set => m_vertexCount = value; }
        public GeometryDeclarationDesc[] GeometryDeclDesc => m_geometryDeclarationDesc;
        public List<ushort> BoneList => m_boneList;
        public uint VertexStride => m_vertexStride;
        public PrimitiveType PrimitiveType => m_primitiveType;
        public byte BonesPerVertex
        {
            get => m_bonesPerVertex;
            set
            {
                m_bonesPerVertex = value;
                if (m_bonesPerVertex > 8)
                {
                    m_bonesPerVertex = 8;
                }
            }
        }
        public int DeclCount
        {
            get
            {
                switch (ProfilesLibrary.DataVersion)
                {
                    case (int)ProfileVersion.MirrorsEdgeCatalyst:
                    case (int)ProfileVersion.Battlefield1:
                    case (int)ProfileVersion.StarWarsBattlefrontII:
                    case (int)ProfileVersion.Battlefield5:
                    case (int)ProfileVersion.StarWarsSquadrons:
                        return 2;
                    default: return 1;
                }
            }
        }
        public bool HasUnknown => m_hasUnknown;
        public bool HasUnknown2 => m_hasUnknown2;
        public bool HasUnknown3 => m_hasUnknown3;

        private long m_offset1;
        private long m_offset2;
        private string m_materialName;
        private int m_materialId;
        private uint m_lightMapUvMappingIndex;
        private uint m_primitiveCount;
        private uint m_startIndex;
        private uint m_vertexOffset;
        private uint m_vertexCount;
        private GeometryDeclarationDesc[] m_geometryDeclarationDesc = new GeometryDeclarationDesc[2];
        private byte m_vertexStride;
        private PrimitiveType m_primitiveType;
        private byte m_bonesPerVertex;
        private ushort m_unk1;
        private uint m_unk2;

        private bool m_hasUnknown;
        private bool m_hasUnknown2;
        private bool m_hasUnknown3;

        private long m_unknownHash1;
        private long m_unknownHash2;
        private uint m_unknownHash3;

        private List<ushort> m_boneList = new List<ushort>();
        private List<float> m_texCoordRatios = new List<float>();
        private byte[] m_unknownData = null;
        private AxisAlignedBox m_boundingBox;
        private int m_sectionIndex;

        internal MeshSetSection()
        {
        }

        public MeshSetSection(NativeReader reader, AssetManager am, int index)
        {
            m_sectionIndex = index;
            m_offset1 = reader.ReadLong(); // runtime ptr, so always 0

            if (ProfilesLibrary.IsLoaded(ProfileVersion.MirrorsEdgeCatalyst, ProfileVersion.Battlefield1,
                ProfileVersion.StarWarsBattlefrontII, ProfileVersion.Battlefield5,
                ProfileVersion.StarWarsSquadrons))
            {
                m_offset2 = reader.ReadLong();
            }

            long stringOffset = reader.ReadLong(); // materialName

            long boneListOffset = 0;
            uint boneCount = 0;

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden22, ProfileVersion.Fifa22, ProfileVersion.Battlefield2042,
                ProfileVersion.Madden23, ProfileVersion.Fifa23, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
            {
                boneListOffset = reader.ReadLong();
                boneCount = reader.ReadUShort();

                m_bonesPerVertex = reader.ReadByte();
                m_unk1 = reader.ReadByte();

                m_materialId = reader.ReadUShort();

                m_vertexStride = reader.ReadByte();
                m_primitiveType = (PrimitiveType)reader.ReadByte();

                m_primitiveCount = reader.ReadUInt();
                m_startIndex = reader.ReadUInt();
                m_vertexOffset = reader.ReadUInt();
                m_vertexCount = reader.ReadUInt();

                m_unk2 = reader.ReadUInt();

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Battlefield2042, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
                {
                    if (ProfilesLibrary.IsLoaded(ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
                    {
                        reader.ReadLong();
                    }
                    long unk = reader.ReadLong(); // probably some runtime ptr
                    Debug.Assert(unk == 0);
                }

                // texcoord ratios
                for (int i = 0; i < 6; i++)
                {
                    m_texCoordRatios.Add(reader.ReadFloat());
                }
            }
            else
            {
                m_materialId = reader.ReadInt();
                if (!ProfilesLibrary.IsLoaded(ProfileVersion.DragonAgeInquisition, ProfileVersion.Battlefield4,
                    ProfileVersion.PlantsVsZombiesGardenWarfare, ProfileVersion.NeedForSpeedRivals,
                    ProfileVersion.NeedForSpeedEdge))
                {
                    m_lightMapUvMappingIndex = reader.ReadUInt();
                }

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
                {
                    // texcoord ratios
                    for (int i = 0; i < 6; i++)
                    {
                        m_texCoordRatios.Add(reader.ReadFloat());
                    }
                }

                m_primitiveCount = reader.ReadUInt();
                m_startIndex = reader.ReadUInt();
                m_vertexOffset = reader.ReadUInt();
                m_vertexCount = reader.ReadUInt();

                // Fifa 21 stores boundingBox not at the end
                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
                {
                    m_boundingBox = reader.ReadAxisAlignedBox();
                }

                m_vertexStride = reader.ReadByte();
                m_primitiveType = (PrimitiveType)reader.ReadByte();

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
                {
                    m_unk1 = reader.ReadUShort();
                }

                m_bonesPerVertex = reader.ReadByte();
                boneCount = reader.ReadByte();

                // Fifa 21 stores boneCount in a USHORT
                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
                {
                    boneCount = reader.ReadUShort();
                }

                // Fifa 17/18 store boneCount in a UINT
                else if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa17, ProfileVersion.Fifa18,
                    ProfileVersion.Madden19, ProfileVersion.Fifa19,
                    ProfileVersion.Anthem, ProfileVersion.Madden20,
                    ProfileVersion.Fifa20, ProfileVersion.PlantsVsZombiesBattleforNeighborville,
                    ProfileVersion.NeedForSpeedHeat))
                {
                    boneCount = reader.ReadUInt();
                }

                // MEC/BF1/SWBF2/SWS
                else if (ProfilesLibrary.IsLoaded(ProfileVersion.MirrorsEdgeCatalyst, ProfileVersion.Battlefield1,
                    ProfileVersion.StarWarsBattlefrontII, ProfileVersion.Battlefield5,
                    ProfileVersion.StarWarsSquadrons))
                {
                    reader.ReadUInt();
                    reader.ReadUInt();
                    reader.ReadUInt();

                    if (ProfilesLibrary.IsLoaded(ProfileVersion.StarWarsBattlefrontII, ProfileVersion.Battlefield5,
                        ProfileVersion.StarWarsSquadrons))
                    {
                        m_bonesPerVertex = reader.ReadByte();
                        reader.ReadByte();
                        boneCount = reader.ReadUShort();
                    }
                    else
                    {
                        m_bonesPerVertex = reader.ReadByte();
                        boneCount = reader.ReadUShort();
                        reader.ReadByte();
                    }
                }

                // boneIndices
                boneListOffset = reader.ReadLong();

                // Fifa18/SWBF2/NFS Payback/Anthem
                if (ProfilesLibrary.IsLoaded(ProfileVersion.StarWarsBattlefrontII, ProfileVersion.NeedForSpeedPayback,
                    ProfileVersion.Fifa18, ProfileVersion.Madden19,
                    ProfileVersion.Fifa19, ProfileVersion.Anthem,
                    ProfileVersion.Madden20, ProfileVersion.Fifa20,
                    ProfileVersion.PlantsVsZombiesBattleforNeighborville, ProfileVersion.NeedForSpeedHeat,
                    ProfileVersion.StarWarsSquadrons))
                {
                    reader.ReadULong();
                }

                // Fifa 17/18
                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa17, ProfileVersion.Fifa18,
                    ProfileVersion.Madden19))
                {
                    long unknownOffset = reader.ReadLong();
                    if (unknownOffset != 0)
                    {
                        m_hasUnknown = true;
                    }

                    unknownOffset = reader.ReadLong();
                    if (unknownOffset != 0)
                    {
                        m_hasUnknown2 = true;
                    }

                    unknownOffset = reader.ReadLong();
                    if (unknownOffset != 0)
                    {
                        m_hasUnknown3 = true;
                    }
                }

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
                {
                    m_unknownHash1 = reader.ReadLong(); // some hash
                }
            }

            // geometry declarations
            for (int geomDeclId = 0; geomDeclId < DeclCount; geomDeclId++)
            {
                m_geometryDeclarationDesc[geomDeclId].Elements = new GeometryDeclarationDesc.Element[GeometryDeclarationDesc.MaxElements];
                m_geometryDeclarationDesc[geomDeclId].Streams = new GeometryDeclarationDesc.Stream[GeometryDeclarationDesc.MaxStreams];

                for (int i = 0; i < GeometryDeclarationDesc.MaxElements; i++)
                {
                    GeometryDeclarationDesc.Element elem = new GeometryDeclarationDesc.Element
                    {
                        Usage = (VertexElementUsage)reader.ReadByte(),
                        Format = (VertexElementFormat)reader.ReadByte(),
                        Offset = reader.ReadByte(),
                        StreamIndex = reader.ReadByte()
                    };

                    m_geometryDeclarationDesc[geomDeclId].Elements[i] = elem;
                }
                for (int i = 0; i < GeometryDeclarationDesc.MaxStreams; i++)
                {
                    GeometryDeclarationDesc.Stream stream = new GeometryDeclarationDesc.Stream
                    {
                        VertexStride = reader.ReadByte(),
                        Classification = (VertexElementClassification)reader.ReadByte()
                    };

                    m_geometryDeclarationDesc[geomDeclId].Streams[i] = stream;
                }

                m_geometryDeclarationDesc[geomDeclId].ElementCount = reader.ReadByte();
                m_geometryDeclarationDesc[geomDeclId].StreamCount = reader.ReadByte();
                reader.ReadBytes(2); // padding
            }
            if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
            {
                reader.Pad(16);
            }
            else if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden22, ProfileVersion.Fifa22, ProfileVersion.Battlefield2042,
                ProfileVersion.Madden23, ProfileVersion.Fifa23, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
            {
                m_unknownHash1 = reader.ReadLong(); // some hash

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa22, ProfileVersion.Fifa23))
                {
                    m_unknownHash2 = reader.ReadLong(); // some other hash
                }
                else if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden22, ProfileVersion.Battlefield2042, ProfileVersion.Madden23, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
                {
                    m_unknownHash3 = reader.ReadUInt(); // some other hash
                }

                reader.Pad(16);
                if (ProfilesLibrary.IsLoaded(ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
                {
                    reader.ReadBytes(16);
                }
                m_boundingBox = reader.ReadAxisAlignedBox();
            }
            else
            {
                // texcoord ratios
                for (int i = 0; i < 6; i++)
                {
                    m_texCoordRatios.Add(reader.ReadFloat());
                }

                // unknown data block
                int count = 0;
                switch (ProfilesLibrary.DataVersion)
                {
                    case (int)ProfileVersion.MassEffectAndromeda:
                        count = 48;
                        break;
                    case (int)ProfileVersion.NeedForSpeed:
                    case (int)ProfileVersion.PlantsVsZombiesGardenWarfare2:
                    case (int)ProfileVersion.NeedForSpeedPayback:
                        count = 40;
                        break;
                    case (int)ProfileVersion.StarWarsBattlefront:
                    case (int)ProfileVersion.MirrorsEdgeCatalyst:
                    case (int)ProfileVersion.Fifa17:
                    case (int)ProfileVersion.Battlefield1:
                    case (int)ProfileVersion.Fifa19:
                    case (int)ProfileVersion.Anthem:
                    case (int)ProfileVersion.Battlefield5:
                    case (int)ProfileVersion.Madden20:
                    case (int)ProfileVersion.PlantsVsZombiesBattleforNeighborville:
                    case (int)ProfileVersion.NeedForSpeedHeat:
                    case (int)ProfileVersion.Fifa20:
                        count = 36;
                        break;
                    default:
                        count = 44;
                        break;
                }
                m_unknownData = reader.ReadBytes(count);
            }

            // section data bone list
            long curPos = reader.Position;
            reader.Position = boneListOffset;
            for (int k = 0; k < boneCount; k++)
            {
                m_boneList.Add(reader.ReadUShort());
            }

            // strings
            reader.Position = stringOffset;
            m_materialName = reader.ReadNullTerminatedString();
            reader.Position = curPos;
        }

        public void SetBones(IEnumerable<ushort> bones)
        {
            m_boneList.Clear();
            foreach (ushort boneId in bones)
            {
                //if ((boneId & 0x8000) == 0)
                m_boneList.Add(boneId);
            }
        }

        //public void SetVertexElements(List<GeometryDeclarationDesc.Element> inVertexElements)
        //{
        //    for (int declId = 0; declId < DeclCount; declId++)
        //    {
        //        vertexStride = 0;
        //        geometryDeclarationDesc[declId].Elements = new GeometryDeclarationDesc.Element[GeometryDeclarationDesc.MaxElements];

        //        for (int elemId = 0; elemId < GeometryDeclarationDesc.MaxElements; elemId++)
        //        {
        //            geometryDeclarationDesc[declId].Elements[elemId].Offset = 0xFF;
        //            if (elemId < inVertexElements.Count)
        //            {
        //                GeometryDeclarationDesc.Element elem = inVertexElements[elemId];
        //                elem.Offset = (byte)vertexStride;
        //                geometryDeclarationDesc[declId].Elements[elemId] = elem;
        //                geometryDeclarationDesc[declId].ElementCount++;
        //                vertexStride += (byte)elem.Size;
        //            }
        //        }

        //        geometryDeclarationDesc[declId].Streams = new GeometryDeclarationDesc.Stream[GeometryDeclarationDesc.MaxStreams];
        //        geometryDeclarationDesc[declId].Streams[0].VertexStride = vertexStride;
        //        geometryDeclarationDesc[declId].StreamCount = 1;

        //        if(declId == 1)
        //            geometryDeclarationDesc[declId].StreamCount = 2;
        //    }
        //}

        internal void PreProcess(MeshContainer meshContainer)
        {
            meshContainer.AddString(m_sectionIndex + ":" + m_materialName, m_materialName);
            if (m_boneList.Count > 0)
            {
                meshContainer.AddRelocPtr("BONELIST", m_boneList);
            }
        }

        internal void Process(NativeWriter writer, MeshContainer meshContainer)
        {
            writer.Write(m_offset1);

            if (ProfilesLibrary.IsLoaded(ProfileVersion.MirrorsEdgeCatalyst, ProfileVersion.Battlefield1,
                            ProfileVersion.StarWarsBattlefrontII, ProfileVersion.Battlefield5,
                            ProfileVersion.StarWarsSquadrons))
            {
                writer.Write(m_offset2);
            }

            meshContainer.WriteRelocPtr("STR", m_sectionIndex + ":" + m_materialName, writer);

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden22, ProfileVersion.Fifa22, ProfileVersion.Battlefield2042,
                ProfileVersion.Madden23, ProfileVersion.Fifa23, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
            {
                if (m_boneList.Count > 0)
                {
                    meshContainer.WriteRelocPtr("BONELIST", m_boneList, writer);
                }
                else
                {
                    writer.Write(0L);
                }
                writer.Write((ushort)m_boneList.Count);

                writer.Write(m_bonesPerVertex);
                writer.Write((byte)m_unk1);

                writer.Write((ushort)m_materialId);

                writer.Write(m_vertexStride);
                writer.Write((byte)m_primitiveType);

                writer.Write(m_primitiveCount);
                writer.Write(m_startIndex);
                writer.Write(m_vertexOffset);
                writer.Write(m_vertexCount);

                writer.Write(m_unk2);

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Battlefield2042, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
                {
                    writer.Write(0L);
                }

                // texcoord ratios
                for (int i = 0; i < 6; i++)
                {
                    writer.Write(m_texCoordRatios[i]);
                }
            }
            else
            {
                writer.Write(m_materialId);
                if (!ProfilesLibrary.IsLoaded(ProfileVersion.DragonAgeInquisition, ProfileVersion.Battlefield4,
                    ProfileVersion.PlantsVsZombiesGardenWarfare, ProfileVersion.NeedForSpeedRivals, ProfileVersion.NeedForSpeedEdge))
                {
                    writer.Write(m_lightMapUvMappingIndex);
                }

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
                {
                    // texcoord ratios
                    for (int i = 0; i < 6; i++)
                    {
                        writer.Write(m_texCoordRatios[i]);
                    }
                }

                writer.Write(m_primitiveCount);
                writer.Write(m_startIndex);
                writer.Write(m_vertexOffset);
                writer.Write(m_vertexCount);

                // Fifa 21 stores boundingBox not at the end
                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
                {
                    writer.Write(m_boundingBox);
                }

                writer.Write(m_vertexStride);
                writer.Write((byte)m_primitiveType);

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
                {
                    writer.Write(m_unk1);
                }

                // Fifa 21 stores boneCount in a USHORT
                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
                {
                    writer.Write(m_bonesPerVertex);
                    writer.Write((byte)0x00);
                    writer.Write((ushort)m_boneList.Count);
                }

                // Fifa17/Fifa18/Madden19/Fifa19/Anthem/Madden20/Fifa20 store boneCount in a UINT
                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa17, ProfileVersion.Fifa18,
                        ProfileVersion.Madden19, ProfileVersion.Fifa19,
                        ProfileVersion.Anthem, ProfileVersion.Madden20,
                        ProfileVersion.Fifa20, ProfileVersion.PlantsVsZombiesBattleforNeighborville,
                        ProfileVersion.NeedForSpeedHeat))
                {
                    writer.Write(m_bonesPerVertex);
                    writer.Write((byte)0x00);
                    writer.Write(m_boneList.Count);
                }

                // MEC/BF1/SWBF2/BFV store boneCount as a ushort
                else if (ProfilesLibrary.IsLoaded(ProfileVersion.MirrorsEdgeCatalyst, ProfileVersion.Battlefield1,
                                    ProfileVersion.StarWarsBattlefrontII, ProfileVersion.Battlefield5,
                                    ProfileVersion.StarWarsSquadrons))
                {
                    writer.Write((ushort)0x00); // padding

                    writer.Write((uint)0x00);
                    writer.Write((uint)0x00);
                    writer.Write((uint)0x00);

                    if (ProfilesLibrary.IsLoaded(ProfileVersion.StarWarsBattlefrontII, ProfileVersion.Battlefield5,
                                            ProfileVersion.StarWarsSquadrons))
                    {
                        writer.Write(m_bonesPerVertex);
                        writer.Write((byte)0x00);
                        writer.Write((ushort)m_boneList.Count);
                    }
                    else
                    {
                        writer.Write(m_bonesPerVertex);
                        writer.Write((ushort)m_boneList.Count);
                        writer.Write((byte)0x00);
                    }
                }
                else
                {
                    writer.Write(m_bonesPerVertex);
                    writer.Write((byte)m_boneList.Count);
                }

                if (m_boneList.Count > 0)
                {
                    meshContainer.WriteRelocPtr("BONELIST", m_boneList, writer);
                }
                else
                {
                    writer.Write((ulong)0);
                }

                // Fifa18/SWBF2/NFS Payback/Anthem
                if (ProfilesLibrary.IsLoaded(ProfileVersion.StarWarsBattlefrontII, ProfileVersion.NeedForSpeedPayback,
                        ProfileVersion.Fifa18, ProfileVersion.Madden19,
                        ProfileVersion.Fifa19, ProfileVersion.Anthem,
                        ProfileVersion.Madden20, ProfileVersion.Fifa20,
                        ProfileVersion.PlantsVsZombiesBattleforNeighborville, ProfileVersion.NeedForSpeedHeat,
                        ProfileVersion.StarWarsSquadrons, ProfileVersion.Fifa21))
                {
                    // unknown
                    writer.Write((ulong)0);
                }

                // Fifa 17/18
                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa17, ProfileVersion.Fifa18,
                                    ProfileVersion.Madden19))
                {
                    // @todo
                }

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
                {
                    writer.Write(m_unknownHash1);
                }
            }

            // geometry declarations
            for (int declId = 0; declId < DeclCount; declId++)
            {
                for (int elemId = 0; elemId < m_geometryDeclarationDesc[declId].Elements.Length; elemId++)
                {
                    writer.Write((byte)m_geometryDeclarationDesc[declId].Elements[elemId].Usage);
                    writer.Write((byte)m_geometryDeclarationDesc[declId].Elements[elemId].Format);
                    writer.Write(m_geometryDeclarationDesc[declId].Elements[elemId].Offset);
                    writer.Write(m_geometryDeclarationDesc[declId].Elements[elemId].StreamIndex);
                }
                for (int streamId = 0; streamId < m_geometryDeclarationDesc[declId].Streams.Length; streamId++)
                {
                    writer.Write(m_geometryDeclarationDesc[declId].Streams[streamId].VertexStride);
                    writer.Write((byte)m_geometryDeclarationDesc[declId].Streams[streamId].Classification);
                }
                writer.Write(m_geometryDeclarationDesc[declId].ElementCount);
                writer.Write(m_geometryDeclarationDesc[declId].StreamCount);
                writer.Write((ushort)0); // padding
            }

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa21))
            {
                writer.WritePadding(16);
            }
            else if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden22, ProfileVersion.Fifa22, ProfileVersion.Battlefield2042,
                ProfileVersion.Madden23, ProfileVersion.Fifa23, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
            {
                // some hash
                writer.Write(m_unknownHash1);

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa22, ProfileVersion.Fifa23))
                {
                    // some other hash
                    writer.Write(m_unknownHash2);
                }
                else if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden22, ProfileVersion.Battlefield2042, ProfileVersion.Madden23, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
                {
                    // some other hash
                    writer.Write(m_unknownHash3);
                }

                writer.WritePadding(16);
                writer.Write(m_boundingBox);
            }
            else
            {
                // texcoord ratios
                for (int i = 0; i < 6; i++)
                {
                    writer.Write(m_texCoordRatios[i]);
                }

                // unknown data
                writer.Write(m_unknownData);
            }

        }
    }
    #endregion

    #region -- Lod --
    public class MeshSetLod
    {
        internal const int InlineDataAlignment = 16;

        [StructLayout(LayoutKind.Explicit)]
        struct IndexBufferFormatStruct
        {
            [FieldOffset(0)] public int format;
            [FieldOffset(0)] public IndexBufferFormat formatEnum;
        }

        public MeshType Type { get => m_meshType; set => m_meshType = value; }
        public List<MeshSetSection> Sections => m_sections;
        public MeshLayoutFlags Flags => m_flags;
        public int IndexUnitSize
        {
            get
            {
                if (ProfilesLibrary.IsLoaded(ProfileVersion.DragonAgeInquisition, ProfileVersion.Battlefield4,
                    ProfileVersion.PlantsVsZombiesGardenWarfare, ProfileVersion.NeedForSpeedRivals))
                {
                    return (m_indexBufferFormat.formatEnum == IndexBufferFormat.IndexBufferFormat_16Bit) ? 16 : 32;
                }

                int value = (int)Enum.Parse(TypeLibrary.GetType("RenderFormat"), "RenderFormat_R32_UINT");
                return (m_indexBufferFormat.format == value) ? 32 : 16;
            }
        }
        public uint IndexBufferSize { get => m_indexBufferSize; set => m_indexBufferSize = value; }
        public uint VertexBufferSize { get => m_vertexBufferSize; set => m_vertexBufferSize = value; }
        public int AdjacencyBufferSize => m_adjacencyBufferSize;
        public Guid ChunkId { get => m_chunkId; set => m_chunkId = value; }
        internal long ChunkIdOffset { get; private set; }
        public string FullName
        {
            get { return m_shaderDebugName; }
            set
            {
                m_shaderDebugName = value + m_shortName.Substring(m_shortName.LastIndexOf("_"));
                m_name = value + m_shortName.Substring(m_shortName.LastIndexOf("_"));
                m_shortName = value.Substring(value.LastIndexOf("/") + 1) + m_shortName.Substring(m_shortName.LastIndexOf("_"));
                m_nameHash = (uint)Frosty.Hash.Fnv1.HashString(m_name);
            }
        }
        public string Name
        {
            get { return m_name; }
            set
            {
                m_shaderDebugName = "Mesh:" + value + m_shortName.Substring(m_shortName.LastIndexOf("_"));
                m_name = value + m_shortName.Substring(m_shortName.LastIndexOf("_"));
                m_shortName = value.Substring(value.LastIndexOf("/") + 1) + m_shortName.Substring(m_shortName.LastIndexOf("_"));
                m_nameHash = (uint)Frosty.Hash.Fnv1.HashString(m_name);
            }
        }
        public string ShortName
        {
            get { return m_shortName; }
            set
            {
                m_shortName = value + m_shortName.Substring(m_shortName.LastIndexOf("_"));
                m_name = m_name.Substring(0, m_name.LastIndexOf("/") + 1) + m_shortName;
                m_shaderDebugName = "Mesh:" + m_name;
                m_nameHash = (uint)Frosty.Hash.Fnv1.HashString(m_name);
            }
        }
        public int BoneCount => m_boneIndexArray.Count;
        public List<uint> BoneIndexArray => m_boneIndexArray;
        public List<uint> BoneShortNameArray => m_boneShortNameArray;
        public int PartCount => m_partBoundingBoxes.Count;
        public List<AxisAlignedBox> PartBoundingBoxes => m_partBoundingBoxes;
        public List<LinearTransform> PartTransforms => m_partTransforms;
        public List<List<int>> PartIndices => m_partIndices;
        public byte[] InlineData => m_inlineData;
        public List<List<byte>> CategorySubsetIndices => m_subsetCategories;
        public int MaxCategories
        {
            get
            {
                switch (ProfilesLibrary.DataVersion)
                {
                    case (int)ProfileVersion.NeedForSpeedRivals:
                    case (int)ProfileVersion.DragonAgeInquisition:
                    case (int)ProfileVersion.Battlefield4:
                    case (int)ProfileVersion.PlantsVsZombiesGardenWarfare:
                        return 4;
                    default:
                        return 5;
                }
            }
        }
        public bool HasAdjacencyInMesh
        {
            get
            {
                switch (ProfilesLibrary.DataVersion)
                {
                    case (int)ProfileVersion.NeedForSpeedRivals:
                    case (int)ProfileVersion.DragonAgeInquisition:
                    case (int)ProfileVersion.Battlefield4:
                    case (int)ProfileVersion.PlantsVsZombiesGardenWarfare:
                    case (int)ProfileVersion.MirrorsEdgeCatalyst:
                    case (int)ProfileVersion.Battlefield1:
                    case (int)ProfileVersion.StarWarsBattlefrontII:
                    case (int)ProfileVersion.Battlefield5:
                    case (int)ProfileVersion.StarWarsSquadrons:
                        return true;
                    default:
                        return false;
                }
            }
        }
        public int LodIndex => m_lodIndex;


        private MeshType m_meshType;
        private uint m_maxInstances;
        private uint m_unknownUInt;
        private MeshLayoutFlags m_flags;
        private IndexBufferFormatStruct m_indexBufferFormat;
        private uint m_indexBufferSize;
        private uint m_vertexBufferSize;
        private int m_adjacencyBufferSize;
        private Guid m_chunkId;
        private string m_shaderDebugName;
        private string m_name;
        private string m_shortName;
        private uint m_nameHash;
        private List<MeshSetSection> m_sections = new List<MeshSetSection>();
        private List<List<byte>> m_subsetCategories = new List<List<byte>>();

        //private uint boneCount;
        private List<uint> m_boneIndexArray = new List<uint>();
        private List<uint> m_boneShortNameArray = new List<uint>();

        private List<AxisAlignedBox> m_partBoundingBoxes = new List<AxisAlignedBox>();
        private List<LinearTransform> m_partTransforms = new List<LinearTransform>();
        private List<List<int>> m_partIndices = new List<List<int>>();

        private byte[] m_inlineData;
        private uint m_inlineDataOffset;
        private byte[] m_adjacencyData;
        private bool m_hasBoneShortNames;

        private int m_lodIndex;

        public MeshSetLod(NativeReader reader, AssetManager am, ref int sectionIndex)
        {
            m_meshType = (MeshType)reader.ReadUInt();
            m_maxInstances = reader.ReadUInt();

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Anthem))
            {
                m_unknownUInt = reader.ReadUInt();
            }

            uint sectionCount = reader.ReadUInt();
            long sectionOffset = reader.ReadLong();

            // sections
            long curPos = reader.Position;
            reader.Position = sectionOffset;
            for (int i = 0; i < sectionCount; i++)
            {
                m_sections.Add(new MeshSetSection(reader, am, sectionIndex++));
            }

            reader.Position = curPos;

            // section categories
            for (int i = 0; i < MaxCategories; i++)
            {
                int count = reader.ReadInt();
                long subsetCategoryOffset = reader.ReadLong();
                m_subsetCategories.Add(new List<byte>());
                curPos = reader.Position;
                reader.Position = subsetCategoryOffset;
                for (int z = 0; z < count; z++)
                {
                    m_subsetCategories[i].Add(reader.ReadByte());
                }

                reader.Position = curPos;
            }

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa18, ProfileVersion.Madden19))
            {
                m_unknownUInt = reader.ReadUInt();
            }

            m_flags = (MeshLayoutFlags)reader.ReadUInt();

            if (!ProfilesLibrary.IsLoaded(ProfileVersion.DragonAgeInquisition, ProfileVersion.PlantsVsZombiesGardenWarfare,
                ProfileVersion.Battlefield4, ProfileVersion.NeedForSpeedRivals))
            {
                m_indexBufferFormat.format = reader.ReadInt();
            }
            else
            {
                m_indexBufferFormat.formatEnum = (IndexBufferFormat)reader.ReadInt();
            }

            m_indexBufferSize = reader.ReadUInt();
            m_vertexBufferSize = reader.ReadUInt();

            if (HasAdjacencyInMesh)
            {
                m_adjacencyBufferSize = reader.ReadInt();
                m_adjacencyData = new byte[m_adjacencyBufferSize];
            }

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Battlefield2042, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
            {
                reader.ReadLong();
                if (ProfilesLibrary.IsLoaded(ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
                {
                    reader.ReadUInt();
                }
            }

            ChunkIdOffset = reader.Position;
            m_chunkId = reader.ReadGuid();
            m_inlineDataOffset = reader.ReadUInt();

            long adjacencyBufferOffset = 0;
            if (HasAdjacencyInMesh)
            {
                adjacencyBufferOffset = reader.ReadLong();
            }
            // Skip the FFFFFFFF
            if (ProfilesLibrary.IsLoaded(ProfileVersion.DragonAgeVeilguard))
            {
                reader.ReadUInt();
            }
            long stringOffset01 = reader.ReadLong();
            long stringOffset02 = reader.ReadLong();
            long stringOffset03 = reader.ReadLong();

            m_nameHash = reader.ReadUInt();
            reader.ReadLong();

            // Bones/Parts
            uint bonePartCount = 0;
            long bonePartOffset01 = 0;
            long bonePartOffset02 = 0;
            long bonePartOffset03 = 0;

            // Fifa 17/18/SWBF2/NFS Payback/SWS/MEA/Anthem
            if (MeshSet.HasNewPartBoneLayout)
            {
                if (m_meshType == MeshType.MeshType_Skinned)
                {
                    bonePartCount = reader.ReadUInt();
                    bonePartOffset01 = reader.ReadLong();
                }
                else if (m_meshType == MeshType.MeshType_Composite)
                {
                    bonePartOffset03 = reader.ReadLong();
                }
            }
            else
            {
                // All others
                bonePartCount = reader.ReadUInt();
                if (m_meshType >= MeshType.MeshType_Skinned)
                {
                    bonePartOffset01 = reader.ReadLong();
                    bonePartOffset02 = reader.ReadLong();

                    if (m_meshType == MeshType.MeshType_Composite)
                    {
                        bonePartOffset03 = reader.ReadLong();
                    }
                }
            }

            reader.Pad(16);

            // bone data
            curPos = reader.Position;
            if (m_meshType == MeshType.MeshType_Skinned)
            {
                reader.Position = bonePartOffset01;
                for (int i = 0; i < bonePartCount; i++)
                {
                    m_boneIndexArray.Add(reader.ReadUInt());
                }

                if (bonePartOffset02 != 0)
                {
                    reader.Position = bonePartOffset02;
                    for (int i = 0; i < bonePartCount; i++)
                    {
                        m_boneShortNameArray.Add(reader.ReadUInt());
                    }
                }
            }

            // part data
            else if (m_meshType == MeshType.MeshType_Composite)
            {
                if (bonePartOffset01 != 0)
                {
                    reader.Position = bonePartOffset01;
                    for (int i = 0; i < bonePartCount; i++)
                    {
                        m_partBoundingBoxes.Add(reader.ReadAxisAlignedBox());
                    }
                }
                if (bonePartOffset02 != 0)
                {
                    reader.Position = bonePartOffset02;
                    for (int i = 0; i < bonePartCount; i++)
                    {
                        m_partTransforms.Add(reader.ReadLinearTransform());
                    }
                }
                if (bonePartOffset03 != 0)
                {
                    reader.Position = bonePartOffset03;

                    for (int s = 0; s < sectionCount; s++)
                    {
                        List<int> sectionPartIndices = new List<int>();
                        for (int i = 0; i < 0x18; i++)
                        {
                            int b = reader.ReadByte();
                            for (int j = 0; j < 8; j++)
                            {
                                if ((b & 0x01) != 0)
                                {
                                    sectionPartIndices.Add((i * 8) + j);
                                }
                                b >>= 1;
                            }
                        }
                        m_partIndices.Add(sectionPartIndices);
                    }
                }
            }

            // adjacency data
            reader.Position = adjacencyBufferOffset;
            m_adjacencyData = reader.ReadBytes(m_adjacencyBufferSize);

            // strings
            reader.Position = stringOffset01;
            m_shaderDebugName = reader.ReadNullTerminatedString();
            reader.Position = stringOffset02;
            m_name = reader.ReadNullTerminatedString();
            reader.Position = stringOffset03;
            m_shortName = reader.ReadNullTerminatedString();
            reader.Position = curPos;

            m_hasBoneShortNames = m_boneShortNameArray.Count > 0;

            m_lodIndex = m_shortName.Last() - '0';
        }

        public void SetIndexBufferFormatSize(int newSize)
        {
            if (!ProfilesLibrary.IsLoaded(ProfileVersion.DragonAgeInquisition, ProfileVersion.PlantsVsZombiesGardenWarfare,
                                        ProfileVersion.Battlefield4, ProfileVersion.NeedForSpeedRivals))
            {
                m_indexBufferFormat.format = (int)((newSize == 2)
                    ? Enum.Parse(TypeLibrary.GetType("RenderFormat"), "RenderFormat_R16_UINT")
                    : Enum.Parse(TypeLibrary.GetType("RenderFormat"), "RenderFormat_R32_UINT")
                    );
            }
            else
            {
                m_indexBufferFormat.formatEnum = (newSize == 2)
                    ? IndexBufferFormat.IndexBufferFormat_16Bit
                    : IndexBufferFormat.IndexBufferFormat_32Bit;
            }
        }

        public bool IsSectionInCategory(MeshSetSection section, MeshSubsetCategory category)
        {
            int index = GetSectionIndex(section);
            if ((int)category >= m_subsetCategories.Count)
            {
                return false;
            }

            return m_subsetCategories[(int)category].Contains((byte)index);
        }

        public bool IsSectionRenderable(MeshSetSection section)
        {
            return section.PrimitiveCount > 0 && (
                IsSectionInCategory(section, MeshSubsetCategory.MeshSubsetCategory_Opaque) ||
                IsSectionInCategory(section, MeshSubsetCategory.MeshSubsetCategory_Transparent) ||
                IsSectionInCategory(section, MeshSubsetCategory.MeshSubsetCategory_TransparentDecal)
                );
        }

        public void SetSectionCategory(MeshSetSection inSection, MeshSubsetCategory category)
        {
            byte index = (byte)GetSectionIndex(inSection);
            if (index == 0xFF)
            {
                return;
            }

            if (!m_subsetCategories[(int)category].Contains(index))
            {
                m_subsetCategories[(int)category].Add(index);
            }
        }

        public void SetParts(List<LinearTransform> inPartTransforms, List<AxisAlignedBox> inPartBBoxes)
        {
            m_partTransforms = inPartTransforms;
            m_partBoundingBoxes = inPartBBoxes;

            if (m_partTransforms.Count != m_partBoundingBoxes.Count)
            {
                for (int i = 0; i < m_partBoundingBoxes.Count; i++)
                {
                    if (i >= m_partTransforms.Count)
                    {
                        m_partTransforms.Add(new LinearTransform()
                        {
                            right = new Vec3() { x = 1.0f, y = 0.0f, z = 0.0f },
                            up = new Vec3() { x = 0.0f, y = 1.0f, z = 0.0f },
                            forward = new Vec3() { x = 0.0f, y = 0.0f, z = 1.0f },
                            trans = new Vec3() { x = 0.0f, y = 0.0f, z = 0.0f }
                        });
                    }
                }
            }
        }

        public void ClearBones()
        {
            m_boneIndexArray.Clear();
            m_boneShortNameArray.Clear();
        }

        public void AddBones(IEnumerable<ushort> bones, IEnumerable<string> boneNames)
        {
            foreach (ushort boneId in bones)
            {
                if (!m_boneIndexArray.Contains(boneId))
                {
                    m_boneIndexArray.Add(boneId);
                }
            }
            if (m_hasBoneShortNames)
            {
                foreach (string boneName in boneNames)
                {
                    uint hash = (uint)Frosty.Hash.Fnv1.HashString(boneName.ToLower());
                    if (!m_boneShortNameArray.Contains(hash))
                    {
                        m_boneShortNameArray.Add(hash);
                    }
                }
            }
        }

        public MeshSubsetCategoryFlags GetSectionCategories(int index)
        {
            MeshSubsetCategoryFlags flags = 0;
            for (int i = 0; i < m_subsetCategories.Count; i++)
            {
                if (m_subsetCategories[i].Contains((byte)index))
                {
                    flags |= (MeshSubsetCategoryFlags)(1 << i);
                }
            }
            return flags;
        }

        public void ClearCategories()
        {
            for (int i = 0; i < m_subsetCategories.Count; i++)
            {
                m_subsetCategories[i].Clear();
            }
        }

        public void ReadInlineData(NativeReader reader)
        {
            if (m_chunkId == Guid.Empty)
            {
                m_inlineData = reader.ReadBytes((int)(m_vertexBufferSize + m_indexBufferSize));
                reader.Pad(InlineDataAlignment);
            }
        }

        public void SetInlineData(byte[] inBuffer)
        {
            m_inlineData = inBuffer;
            m_chunkId = Guid.Empty;
        }

        private int GetSectionIndex(MeshSetSection inSection)
        {
            int index = -1;
            for (int i = 0; i < m_sections.Count; i++)
            {
                if (m_sections[i] == inSection)
                {
                    index = i;
                    break;
                }
            }
            return index;
        }

        internal void PreProcess(MeshContainer meshContainer, ref uint inInlineDataOffset)
        {
            m_inlineDataOffset = 0xFFFFFFFF;
            if (m_chunkId == Guid.Empty && m_inlineData != null)
            {
                m_inlineDataOffset = inInlineDataOffset;
                uint length = (uint)m_inlineData.Length;
                inInlineDataOffset = checked(inInlineDataOffset + ((length + InlineDataAlignment - 1) & ~(uint)(InlineDataAlignment - 1)));
            }

            meshContainer.AddRelocArray("SECTION", m_sections.Count, m_sections);
            foreach (var section in m_sections)
            {
                section.PreProcess(meshContainer);
            }
            foreach (var category in m_subsetCategories)
            {
                meshContainer.AddRelocArray("SUBSET", category.Count, category);
            }
            if (HasAdjacencyInMesh && m_inlineDataOffset != 0xFFFFFFFF)
            {
                meshContainer.AddRelocPtr("ADJACENCY", m_adjacencyData);
            }
            meshContainer.AddString(m_shaderDebugName, "Mesh:", true);
            meshContainer.AddString(m_name, m_name.Replace(m_shortName, ""), true);
            meshContainer.AddString(m_shortName, m_shortName);

            if (m_meshType == MeshType.MeshType_Skinned)
            {
                if (m_boneIndexArray.Count != 0)
                {
                    meshContainer.AddRelocPtr("BONES", m_boneIndexArray);
                }

                if (m_boneShortNameArray.Count != 0 && !MeshSet.HasNewPartBoneLayout)
                {
                    meshContainer.AddRelocPtr("BONESNAMES", m_boneShortNameArray);
                }
            }
            else if (m_meshType == MeshType.MeshType_Composite)
            {
                if (!MeshSet.HasNewPartBoneLayout)
                {
                    if (m_partBoundingBoxes.Count != 0)
                    {
                        meshContainer.AddRelocPtr("PARTBBOX", m_partBoundingBoxes);
                    }

                    if (m_partTransforms.Count != 0)
                    {
                        meshContainer.AddRelocPtr("PARTTRANSFORM", m_partTransforms);
                    }
                }
                if (m_partIndices.Count != 0)
                {
                    meshContainer.AddRelocPtr("PARTINDICES", m_partIndices);
                }
            }
        }

        internal void Process(NativeWriter writer, MeshContainer meshContainer)
        {
            writer.Write((int)m_meshType);
            writer.Write(m_maxInstances);

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Anthem))
            {
                writer.Write(m_unknownUInt);
            }

            meshContainer.WriteRelocArray("SECTION", m_sections, writer);
            foreach (var category in m_subsetCategories)
            {
                meshContainer.WriteRelocArray("SUBSET", category, writer);
            }

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa18, ProfileVersion.Madden19))
            {
                writer.Write(m_unknownUInt);
            }

            writer.Write((int)m_flags);

            if (!ProfilesLibrary.IsLoaded(ProfileVersion.DragonAgeInquisition, ProfileVersion.PlantsVsZombiesGardenWarfare,
                            ProfileVersion.Battlefield4, ProfileVersion.NeedForSpeedRivals))
            {
                writer.Write(m_indexBufferFormat.format);
            }
            else
            {
                writer.Write((int)m_indexBufferFormat.formatEnum);
            }

            writer.Write(m_indexBufferSize);
            writer.Write(m_vertexBufferSize);

            if (HasAdjacencyInMesh)
            {
                writer.Write(m_adjacencyData.Length);
            }

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Battlefield2042, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
            {
                writer.Write(0L);
            }

            writer.Write(m_chunkId);
            writer.Write(m_inlineDataOffset);

            if (HasAdjacencyInMesh)
            {
                if (m_inlineDataOffset != 0xFFFFFFFF)
                {
                    meshContainer.WriteRelocPtr("ADJACENCY", m_adjacencyData, writer);
                }
                else
                {
                    writer.Write((long)0);
                }
            }
            meshContainer.WriteRelocPtr("STR", m_shaderDebugName, writer);
            meshContainer.WriteRelocPtr("STR", m_name, writer);
            meshContainer.WriteRelocPtr("STR", m_shortName, writer);

            writer.Write(m_nameHash);
            writer.Write((long)0); // unknown

            if (m_meshType == MeshType.MeshType_Skinned)
            {
                writer.Write(BoneCount);

                if (m_boneIndexArray.Count != 0)
                {
                    meshContainer.WriteRelocPtr("BONES", m_boneIndexArray, writer);
                }
                if (m_boneShortNameArray.Count != 0 && !MeshSet.HasNewPartBoneLayout)
                {
                    meshContainer.WriteRelocPtr("BONESNAMES", m_boneShortNameArray, writer);
                }
            }
            else if (m_meshType == MeshType.MeshType_Composite)
            {
                if (!MeshSet.HasNewPartBoneLayout)
                {
                    if (m_partBoundingBoxes.Count != 0)
                    {
                        meshContainer.WriteRelocPtr("PARTBBOX", m_partBoundingBoxes, writer);
                    }
                    if (m_partTransforms.Count != 0)
                    {
                        meshContainer.WriteRelocPtr("PARTTRANSFORM", m_partTransforms, writer);
                    }
                }
                if (m_partIndices.Count != 0)
                {
                    meshContainer.WriteRelocPtr("PARTINDICES", m_partIndices, writer);
                }
            }
            writer.WritePadding(16);
        }
    }
    #endregion

    #region -- MeshSet --
    public class MeshSet : Resource
    {
        public TangentSpaceCompressionType TangentSpaceCompressionType
        {
            get => m_tangentSpaceCompressionType;
            set
            {
                m_tangentSpaceCompressionType = value;
                foreach (MeshSetLod lod in m_lods)
                {
                    foreach (MeshSetSection section in lod.Sections)
                    {
                        section.TangentSpaceCompressionType = value;
                    }
                }
            }
        }
        public AxisAlignedBox BoundingBox => m_boundingBox;
        public List<MeshSetLod> Lods => m_lods;
        public MeshType Type { get => m_meshType; set => m_meshType = value; }
        public MeshSetLayoutFlags Flags => m_flags;
        public string FullName
        {
            get => m_fullname;
            set
            {
                m_fullname = value.ToLower();
                m_nameHash = (uint)Frosty.Hash.Fnv1.HashString(m_fullname);

                int id = m_fullname.LastIndexOf('/');
                m_name = (id != -1) ? m_fullname.Substring(id + 1) : "";
            }
        }
        public string Name
        {
            get => m_name;
            set
            {
                m_name = value.ToLower();


                int id = m_fullname.LastIndexOf('/');
                m_fullname = ((id != -1) ? m_fullname.Substring(0, id + 1) : "") + m_name;

                m_nameHash = (uint)Frosty.Hash.Fnv1.HashString(m_fullname);
            }
        }
        public uint NameHash { get => m_nameHash; set => m_nameHash = value; }

        public int HeaderSize => BitConverter.ToUInt16(resMeta, 0x0c);

        public const int MaxLodCount = 6;

        public static bool HasNewPartBoneLayout
        {
            get
            {
                switch (ProfilesLibrary.DataVersion)
                {
                    case (int)ProfileVersion.Anthem:
                    case (int)ProfileVersion.Fifa17:
                    case (int)ProfileVersion.Fifa18:
                    case (int)ProfileVersion.Fifa19:
                    case (int)ProfileVersion.Fifa20:
                    case (int)ProfileVersion.Fifa21:
                    case (int)ProfileVersion.Fifa22:
                    case (int)ProfileVersion.Fifa23:
                    case (int)ProfileVersion.Madden19:
                    case (int)ProfileVersion.Madden20:
                    case (int)ProfileVersion.Madden21:
                    case (int)ProfileVersion.Madden22:
                    case (int)ProfileVersion.Madden23:
                    case (int)ProfileVersion.MassEffectAndromeda:
                    case (int)ProfileVersion.NeedForSpeedHeat:
                    case (int)ProfileVersion.NeedForSpeedPayback:
                    case (int)ProfileVersion.PlantsVsZombiesBattleforNeighborville:
                    case (int)ProfileVersion.StarWarsBattlefrontII:
                    case (int)ProfileVersion.StarWarsSquadrons:
                    case (int)ProfileVersion.Battlefield2042:
                    case (int)ProfileVersion.NeedForSpeedUnbound:
                    case (int)ProfileVersion.DeadSpace:
                    case (int)ProfileVersion.DragonAgeVeilguard:
                        return true;
                    default:
                        return false;
                }
            }
        }

        private TangentSpaceCompressionType m_tangentSpaceCompressionType;
        private AxisAlignedBox m_boundingBox;
        private string m_fullname;
        private string m_name;
        private uint m_nameHash;
        private MeshType m_meshType;
        private byte m_unk;
        private MeshSetLayoutFlags m_flags;
        private ushort[] m_lodFadeDistanceFactors = new ushort[MaxLodCount * 2];
        private uint[] m_unknownUInts = new uint[4];
        private short m_shaderDrawOrder;
        private short m_shaderDrawOrderUserSlot;
        private short m_shaderDrawOrderSubOrder;
        private List<MeshSetLod> m_lods = new List<MeshSetLod>();
        private long m_payloadPrefixLength;

        private ushort m_unknownUShort;
        private ushort[] m_unknownUShorts = new ushort[6];

        private uint m_bonePartCount;
        private uint m_boneCount;
        private List<ushort> m_boneIndices = new List<ushort>();
        private List<AxisAlignedBox> m_boneBoundingBoxes = new List<AxisAlignedBox>();
        private List<AxisAlignedBox> m_partBoundingBoxes = new List<AxisAlignedBox>();
        private List<LinearTransform> m_partTransforms = new List<LinearTransform>();

        private byte[] m_unknownbfv;

        public MeshSet()
        {
        }

        /// <summary>Returns streamed chunk IDs and their byte offsets in the original RES payload.</summary>
        public IEnumerable<(long Offset, Guid Id)> EnumerateStreamedChunkReferences()
        {
            foreach (MeshSetLod lod in m_lods)
            {
                if (lod.ChunkId != Guid.Empty)
                {
                    yield return (m_payloadPrefixLength + lod.ChunkIdOffset, lod.ChunkId);
                }
            }
        }

        // Return a stream that excludes the first 0x10 bytes, so the offsets encountered during reading don't need
        // have 0x10 added to them to make sense
        public static Stream TrimIfNeeded(Stream inputStream)
        {
            int bytesToTrim;
            if (ProfilesLibrary.IsLoaded(ProfileVersion.DragonAgeVeilguard))
            {
                bytesToTrim = 0x10;
            }
            else
            {
                bytesToTrim = 0x00;
            }
            if (inputStream == null) throw new ArgumentNullException(nameof(inputStream));

            if (inputStream.Length < bytesToTrim)
            {
                throw new InvalidOperationException("Stream length is less than 16 bytes.");
            }
            inputStream.Position = bytesToTrim;

            byte[] remainingData = new byte[inputStream.Length - bytesToTrim];
            inputStream.Read(remainingData, 0, remainingData.Length);

            MemoryStream trimmedStream = new MemoryStream(remainingData);

            return trimmedStream;
        }

        public override void Read(NativeReader reader, AssetManager am, ResAssetEntry entry, ModifiedResource modifiedData)
        {
            base.Read(reader, am, entry, modifiedData);
            if (ProfilesLibrary.IsLoaded(ProfileVersion.PlantsVsZombiesBattleforNeighborville))
            {
                resMeta = entry.ModifiedEntry?.ResMeta ?? resMeta;
            }

            using (var trimmedStream = TrimIfNeeded(reader.BaseStream))
            using (NativeReader innerReader = new NativeReader(trimmedStream))
            {
                m_payloadPrefixLength = reader.Length - innerReader.Length;
                //using (FileStream fileStream = new FileStream(@"E:/" + entry.Filename, FileMode.Create, FileAccess.Write))
                //{
                //    innerReader.BaseStream.CopyTo(fileStream);
                //    innerReader.BaseStream.Position = 0;
                //}
                m_boundingBox = innerReader.ReadAxisAlignedBox();

                List<long> lodOffsets = new List<long>();
                for (int i = 0; i < MaxLodCount; i++)
                {
                    lodOffsets.Add(innerReader.ReadLong());
                }

                if (!ProfilesLibrary.IsLoaded(ProfileVersion.NeedForSpeedRivals, ProfileVersion.DragonAgeInquisition,
                    ProfileVersion.Battlefield4, ProfileVersion.PlantsVsZombiesGardenWarfare))
                {
                    innerReader.ReadLong();
                }

                long fullnameOffset = innerReader.ReadLong();
                long nameOffset = innerReader.ReadLong();

                m_nameHash = innerReader.ReadUInt();

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Battlefield2042, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
                {
                    m_meshType = (MeshType)innerReader.ReadByte();
                    m_unk = innerReader.ReadByte();

                    for (int i = 0; i < MaxLodCount * 2 - 1; i++)
                    {
                        m_lodFadeDistanceFactors[i] = innerReader.ReadUShort();
                    }

                    for (int i = 0; i < 4; i++)
                    {
                        m_unknownUInts[i] = innerReader.ReadUInt();
                    }
                }
                else
                {
                    m_meshType = (MeshType)innerReader.ReadUInt();
                }

                if (!ProfilesLibrary.IsLoaded(ProfileVersion.Fifa17, ProfileVersion.MassEffectAndromeda,
                    ProfileVersion.NeedForSpeedEdge, ProfileVersion.NeedForSpeedRivals,
                    ProfileVersion.PlantsVsZombiesGardenWarfare, ProfileVersion.DragonAgeInquisition,
                    ProfileVersion.Battlefield4, ProfileVersion.PlantsVsZombiesGardenWarfare2,
                    ProfileVersion.NeedForSpeed, ProfileVersion.Battlefield2042, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
                {
                    for (int i = 0; i < MaxLodCount * 2; i++)
                    {
                        m_lodFadeDistanceFactors[i] = innerReader.ReadUShort();
                    }
                }
                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa17, ProfileVersion.Fifa18,
                    ProfileVersion.Madden19, ProfileVersion.Fifa19,
                    ProfileVersion.Madden20, ProfileVersion.Fifa20,
                    ProfileVersion.Madden21, ProfileVersion.Fifa21,
                    ProfileVersion.Madden22, ProfileVersion.Fifa22,
                    ProfileVersion.Madden23, ProfileVersion.Fifa23))
                {
                    m_flags = (MeshSetLayoutFlags)innerReader.ReadULong();
                }
                else
                {
                    m_flags = (MeshSetLayoutFlags)innerReader.ReadUInt();
                }

                if (HasNewPartBoneLayout)
                {
                    if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden22, ProfileVersion.Madden23))
                    {
                        m_shaderDrawOrder = innerReader.ReadShort();
                        m_shaderDrawOrderUserSlot = innerReader.ReadShort();
                    }
                    else
                    {
                        m_shaderDrawOrder = innerReader.ReadByte();
                        m_shaderDrawOrderUserSlot = innerReader.ReadByte();
                    }
                    m_shaderDrawOrderSubOrder = innerReader.ReadShort();

                    if (ProfilesLibrary.IsLoaded(ProfileVersion.DeadSpace))
                    {
                        innerReader.ReadUInt();
                    }
                }

                if (ProfilesLibrary.IsLoaded(ProfileVersion.NeedForSpeedEdge, ProfileVersion.Madden20, ProfileVersion.DragonAgeVeilguard))
                {
                    m_unknownUShort = innerReader.ReadUShort();
                }

                ushort lodCount = innerReader.ReadUShort();
                ushort sectionCount = innerReader.ReadUShort();

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden22, ProfileVersion.Battlefield2042, ProfileVersion.Madden23, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace))
                {
                    for (int i = 0; i < 6; i++)
                    {
                        m_unknownUShorts[i] = innerReader.ReadUShort();
                    }
                }

                if (ProfilesLibrary.IsLoaded(ProfileVersion.DragonAgeVeilguard))
                {
                    innerReader.ReadBytes(0x22);
                }

                // part/bone data not stored per lod
                if (m_meshType != MeshType.MeshType_Rigid && HasNewPartBoneLayout)
                {
                    if (m_meshType == MeshType.MeshType_Skinned)
                    {
                        m_boneCount = innerReader.ReadUShort();
                        if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden20, ProfileVersion.Madden22, ProfileVersion.Madden23))
                        {
                            m_bonePartCount = innerReader.ReadUInt();
                        }
                        else
                        {
                            m_bonePartCount = innerReader.ReadUShort();
                        }

                        if (m_boneCount != 0 || m_bonePartCount != 0)
                        {
                            long boneIndicesOffset = innerReader.ReadLong();
                            long boneBoundingBoxesOffset = innerReader.ReadLong();
                            long curPos = innerReader.Position;

                            if (boneIndicesOffset != 0)
                            {
                                innerReader.Position = boneIndicesOffset;

                                for (int i = 0; i < m_bonePartCount; i++)
                                {
                                    m_boneIndices.Add(innerReader.ReadUShort());
                                }
                            }
                            if (boneBoundingBoxesOffset != 0)
                            {
                                innerReader.Position = boneBoundingBoxesOffset;
                                for (int i = 0; i < m_bonePartCount; i++)
                                {
                                    m_boneBoundingBoxes.Add(innerReader.ReadAxisAlignedBox());
                                }
                            }

                            innerReader.Position = curPos;
                        }
                    }
                    else
                    {
                        m_bonePartCount = innerReader.ReadUShort();
                        if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden20, ProfileVersion.Madden22, ProfileVersion.Madden23))
                        {
                            m_boneCount = innerReader.ReadUInt();
                        }
                        else
                        {
                            m_boneCount = innerReader.ReadUShort();
                        }

                        if (m_boneCount != 0 || m_bonePartCount != 0)
                        {
                            long partTransformsOffset = innerReader.ReadLong();
                            long partBoundingBoxesOffset = innerReader.ReadLong();
                            long curPos = innerReader.Position;

                            if (partTransformsOffset != 0)
                            {
                                innerReader.Position = partTransformsOffset;
                                for (int i = 0; i < m_bonePartCount; i++)
                                {
                                    m_partTransforms.Add(innerReader.ReadLinearTransform());
                                }
                            }
                            if (partBoundingBoxesOffset != 0)
                            {
                                innerReader.Position = partBoundingBoxesOffset;
                                for (int i = 0; i < m_bonePartCount; i++)
                                {
                                    m_partBoundingBoxes.Add(innerReader.ReadAxisAlignedBox());
                                }
                            }

                            innerReader.Position = curPos;
                        }
                    }
                }

                innerReader.Pad(16);

                if (ProfilesLibrary.IsLoaded(ProfileVersion.Battlefield5))
                {
                    m_unknownbfv = innerReader.ReadBytes(16);
                }

                // lods
                int z = 0;
                for (int i = 0; i < lodCount; i++)
                {
                    Debug.Assert(innerReader.Position == lodOffsets[i]);
                    m_lods.Add(new MeshSetLod(innerReader, am, ref z));

                    if (HasNewPartBoneLayout)
                    {
                        m_lods[i].SetParts(m_partTransforms, m_partBoundingBoxes);
                    }
                }

                // strings
                innerReader.Pad(16);
                innerReader.Position = fullnameOffset;
                m_fullname = innerReader.ReadNullTerminatedString();
                innerReader.Position = nameOffset;
                m_name = innerReader.ReadNullTerminatedString();

                // Fifa 17/18/19 unknown blocks
                if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa17, ProfileVersion.Fifa18,
                    ProfileVersion.Madden19, ProfileVersion.Fifa19))
                {
                    innerReader.Pad(16);
                    foreach (MeshSetLod lod in m_lods)
                    {
                        foreach (MeshSetSection section in lod.Sections)
                        {
                            if (section.HasUnknown)
                            {
                                innerReader.Position += section.VertexCount * sizeof(uint);
                            }
                        }
                    }
                    innerReader.Pad(16);
                    List<int> sectionCounts = new List<int>();
                    foreach (MeshSetLod lod in m_lods)
                    {
                        foreach (MeshSetSection section in lod.Sections)
                        {
                            if (section.HasUnknown2)
                            {
                                int totalCount = 0;
                                for (int i = 0; i < section.VertexCount; i++)
                                {
                                    totalCount += innerReader.ReadUShort();
                                }

                                sectionCounts.Add(totalCount);
                            }
                        }
                    }
                    innerReader.Pad(16);
                    foreach (MeshSetLod lod in m_lods)
                    {
                        foreach (MeshSetSection section in lod.Sections)
                        {
                            if (section.HasUnknown3)
                            {
                                innerReader.Position += sectionCounts[0] * sizeof(ushort);
                                sectionCounts.RemoveAt(0);
                            }
                        }
                    }
                }

                //inline data
                uint inlineDataOffset = BitConverter.ToUInt32(resMeta, 0);
                uint inlineDataSize = BitConverter.ToUInt32(resMeta, 4);

                if (inlineDataOffset != 0 && inlineDataSize != 0)
                {
                    innerReader.Position = inlineDataOffset;
                    foreach (MeshSetLod lod in m_lods)
                    {
                        lod.ReadInlineData(innerReader);
                    }
                }
            }
        }

        public override byte[] SaveBytes()
        {
            MeshContainer meshContainer = new MeshContainer();
            PreProcess(meshContainer);

            using (NativeWriter writer = new NativeWriter(new MemoryStream()))
            {
                Process(writer, meshContainer);

                uint startInlineRelocPos = (uint)writer.Position;
                uint inlineDataSize = 0;
                uint relocTableSize = 0;

                // inline data
                foreach (var lod in m_lods)
                {
                    if (lod.ChunkId == Guid.Empty)
                    {
                        writer.Write(lod.InlineData);
                        writer.WritePadding(MeshSetLod.InlineDataAlignment);
                    }
                }
                inlineDataSize = (uint)(writer.Position - startInlineRelocPos);

                // relocation table
                meshContainer.FixupRelocPtrs(writer);
                meshContainer.WriteRelocTable(writer);

                relocTableSize = (uint)(writer.Position - startInlineRelocPos - inlineDataSize);

                unsafe
                {
                    // update the res meta
                    fixed (byte* ptr = &resMeta[0])
                    {
                        *(uint*)(ptr + 0) = startInlineRelocPos;
                        *(uint*)(ptr + 4) = inlineDataSize;
                        *(uint*)(ptr + 8) = relocTableSize;
                    }
                }

                return writer.ToByteArray();
            }
        }

        private bool HasPartTransforms(List<LinearTransform> partTransformList)
        {
            LinearTransform nt = new LinearTransform()
            {
                right = new Vec3() { x = 1.0f, y = 0.0f, z = 0.0f },
                up = new Vec3() { x = 0.0f, y = 1.0f, z = 0.0f },
                forward = new Vec3() { x = 0.0f, y = 0.0f, z = 1.0f },
                trans = new Vec3() { x = 0.0f, y = 0.0f, z = 0.0f }
            };

            if (partTransformList.Count == 0)
            {
                return false;
            }

            foreach (var lt in partTransformList)
            {
                if (lt == nt)
                {
                    return false;
                }
            }

            return true;
        }

        private void PreProcess(MeshContainer meshContainer)
        {
            uint inlineDataOffset = 0;
            foreach (var lod in m_lods)
            {
                lod.PreProcess(meshContainer, ref inlineDataOffset);
            }

            foreach (var lod in m_lods)
            {
                meshContainer.AddRelocPtr("LOD", lod);
            }

            meshContainer.AddString(m_fullname, m_fullname.Replace(m_name, ""), true);
            meshContainer.AddString(m_name, m_name);

            if (HasNewPartBoneLayout)
            {
                if (m_meshType == MeshType.MeshType_Skinned)
                {
                    if (m_boneIndices.Count != 0)
                    {
                        meshContainer.AddRelocPtr("BONEINDICES", m_boneIndices);
                    }

                    if (m_boneBoundingBoxes.Count != 0)
                    {
                        meshContainer.AddRelocPtr("BONEBBOXES", m_boneBoundingBoxes);
                    }
                }
                else if (m_meshType == MeshType.MeshType_Composite)
                {
                    if (HasPartTransforms(m_partTransforms))
                    {
                        meshContainer.AddRelocPtr("PARTTRANSFORM", m_partTransforms);
                    }

                    if (m_partBoundingBoxes.Count != 0)
                    {
                        meshContainer.AddRelocPtr("PARTBBOXES", m_partBoundingBoxes);
                    }
                }
            }
        }

        private void Process(NativeWriter writer, MeshContainer meshContainer)
        {
            // header
            writer.Write(m_boundingBox);
            for (int i = 0; i < MaxLodCount; i++)
            {
                if (i < m_lods.Count)
                {
                    meshContainer.WriteRelocPtr("LOD", m_lods[i], writer);
                }
                else
                {
                    writer.Write((ulong)0);
                }
            }

            if (!ProfilesLibrary.IsLoaded(ProfileVersion.NeedForSpeedRivals, ProfileVersion.DragonAgeInquisition,
                ProfileVersion.Battlefield4, ProfileVersion.PlantsVsZombiesGardenWarfare))
            {
                writer.Write((long)0);
            }

            meshContainer.WriteRelocPtr("STR", m_fullname, writer);
            meshContainer.WriteRelocPtr("STR", m_name, writer);
            writer.Write(m_nameHash);

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Battlefield2042, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
            {
                writer.Write((byte)m_meshType);
                writer.Write(m_unk);

                for (int i = 0; i < MaxLodCount * 2 - 1; i++)
                {
                    writer.Write(m_lodFadeDistanceFactors[i]);
                }

                for (int i = 0; i < 4; i++)
                {
                    writer.Write(m_unknownUInts[i]);
                }
            }
            else
            {
                writer.Write((uint)m_meshType);
            }

            if (!ProfilesLibrary.IsLoaded(ProfileVersion.Fifa17, ProfileVersion.MassEffectAndromeda,
                ProfileVersion.NeedForSpeedEdge, ProfileVersion.NeedForSpeedRivals,
                ProfileVersion.PlantsVsZombiesGardenWarfare, ProfileVersion.DragonAgeInquisition,
                ProfileVersion.Battlefield4, ProfileVersion.PlantsVsZombiesGardenWarfare2,
                ProfileVersion.NeedForSpeed, ProfileVersion.Battlefield2042, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
            {
                for (int i = 0; i < MaxLodCount * 2; i++)
                {
                    writer.Write(m_lodFadeDistanceFactors[i]);
                }
            }

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Fifa17, ProfileVersion.Fifa18,
                            ProfileVersion.Madden19, ProfileVersion.Fifa19,
                            ProfileVersion.Madden20, ProfileVersion.Fifa20,
                            ProfileVersion.Madden21, ProfileVersion.Fifa21,
                            ProfileVersion.Madden22, ProfileVersion.Fifa22,
                            ProfileVersion.Madden23, ProfileVersion.Fifa23))
            {
                writer.Write((ulong)m_flags);
            }
            else
            {
                writer.Write((uint)m_flags);
            }

            if (HasNewPartBoneLayout)
            {
                if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden22, ProfileVersion.Madden23))
                {
                    writer.Write(m_shaderDrawOrder);
                    writer.Write(m_shaderDrawOrderUserSlot);
                }
                else
                {
                    writer.Write((byte)m_shaderDrawOrder);
                    writer.Write((byte)m_shaderDrawOrderUserSlot);
                }
                writer.Write(m_shaderDrawOrderSubOrder);
            }

            if (ProfilesLibrary.IsLoaded(ProfileVersion.NeedForSpeedEdge, ProfileVersion.Madden20))
            {
                writer.Write(m_unknownUShort);
            }

            writer.Write((ushort)m_lods.Count);

            ushort sectionCount = 0;
            foreach (var lod in m_lods)
            {
                sectionCount += (ushort)lod.Sections.Count;
            }

            writer.Write(sectionCount);

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden22, ProfileVersion.Battlefield2042, ProfileVersion.Madden23, ProfileVersion.NeedForSpeedUnbound, ProfileVersion.DeadSpace, ProfileVersion.DragonAgeVeilguard))
            {
                for (int i = 0; i < 6; i++)
                {
                    writer.Write(m_unknownUShorts[i]);
                }
            }

            // part/bone data not stored per lod
            if (m_meshType != MeshType.MeshType_Rigid && HasNewPartBoneLayout)
            {
                if (m_meshType == MeshType.MeshType_Skinned)
                {
                    writer.Write((ushort)m_boneCount);
                    if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden20, ProfileVersion.Madden22, ProfileVersion.Madden23))
                    {
                        writer.Write(m_bonePartCount);
                    }
                    else
                    {
                        writer.Write((ushort)m_bonePartCount);
                    }

                    if (m_boneCount != 0 || m_bonePartCount != 0)
                    {
                        if (m_boneIndices.Count != 0)
                        {
                            meshContainer.WriteRelocPtr("BONEINDICES", m_boneIndices, writer);
                        }
                        else
                        {
                            writer.Write((long)0);
                        }

                        if (m_boneBoundingBoxes.Count != 0)
                        {
                            meshContainer.WriteRelocPtr("BONEBBOXES", m_boneBoundingBoxes, writer);
                        }
                        else
                        {
                            writer.Write((long)0);
                        }
                    }
                }
                else
                {
                    writer.Write((ushort)m_bonePartCount);
                    if (ProfilesLibrary.IsLoaded(ProfileVersion.Madden20, ProfileVersion.Madden22, ProfileVersion.Madden23))
                    {
                        writer.Write(m_boneCount);
                    }
                    else
                    {
                        writer.Write((ushort)m_boneCount);
                    }

                    if (m_boneCount != 0 || m_bonePartCount != 0)
                    {
                        if (HasPartTransforms(m_partTransforms))
                        {
                            meshContainer.WriteRelocPtr("PARTTRANSFORM", m_partTransforms, writer);
                        }
                        else
                        {
                            writer.Write((long)0);
                        }

                        if (m_partBoundingBoxes.Count != 0)
                        {
                            meshContainer.WriteRelocPtr("PARTBBOXES", m_partBoundingBoxes, writer);
                        }
                        else
                        {
                            writer.Write((long)0);
                        }
                    }
                }
            }

            writer.WritePadding(16);

            if (ProfilesLibrary.IsLoaded(ProfileVersion.Battlefield5))
            {
                writer.Write(m_unknownbfv);
            }

#if FROSTY_DEVELOPER
            Debug.Assert(writer.Position == HeaderSize);
#endif

            // lods
            foreach (var lod in m_lods)
            {
                meshContainer.AddOffset("LOD", lod, writer);
                lod.Process(writer, meshContainer);
            }

            // sections
            foreach (var lod in m_lods)
            {
                meshContainer.AddOffset("SECTION", lod.Sections, writer);
                foreach (var section in lod.Sections)
                {
                    section.Process(writer, meshContainer);
                }
            }
            writer.WritePadding(16);

            // section bone list
            foreach (var lod in m_lods)
            {
                foreach (var section in lod.Sections)
                {
                    if (section.BoneList.Count > 0)
                    {
                        meshContainer.AddOffset("BONELIST", section.BoneList, writer);
                        foreach (var idx in section.BoneList)
                        {
                            writer.Write(idx);
                        }
                    }
                }
            }

            writer.WritePadding(16);

            // strings
            meshContainer.WriteStrings(writer);

            // Fifa 17/18 unkown block

            writer.WritePadding(16);

            // categories
            foreach (var lod in m_lods)
            {
                foreach (var category in lod.CategorySubsetIndices)
                {
                    meshContainer.AddOffset("SUBSET", category, writer);
                    writer.Write(category.ToArray());
                }
            }

            writer.WritePadding(16);

            // LOD bones
            foreach (var lod in m_lods)
            {
                if (m_meshType == MeshType.MeshType_Skinned)
                {
                    meshContainer.AddOffset("BONES", lod.BoneIndexArray, writer);
                    foreach (var idx in lod.BoneIndexArray)
                    {
                        writer.Write(idx);
                    }

                    if (lod.BoneShortNameArray.Count != 0 && !HasNewPartBoneLayout)
                    {
                        meshContainer.AddOffset("BONESNAMES", lod.BoneShortNameArray, writer);
                        foreach (var idx in lod.BoneShortNameArray)
                        {
                            writer.Write(idx);
                        }
                    }
                }
                else if (m_meshType == MeshType.MeshType_Composite)
                {
                    if (!HasNewPartBoneLayout)
                    {
                        if (lod.PartBoundingBoxes.Count != 0)
                        {
                            meshContainer.AddOffset("PARTBBOXES", lod.PartBoundingBoxes, writer);
                            foreach (var bbox in m_partBoundingBoxes)
                            {
                                writer.Write(bbox);
                            }

                            writer.WritePadding(16);
                        }
                        if (HasPartTransforms(lod.PartTransforms))
                        {
                            meshContainer.AddOffset("PARTTRANSFORM", lod.PartTransforms, writer);
                            foreach (var lt in m_partTransforms)
                            {
                                writer.Write(lt);
                            }

                            writer.WritePadding(16);
                        }
                    }
                    if (lod.PartIndices.Count != 0)
                    {
                        meshContainer.AddOffset("PARTINDICES", lod.PartIndices, writer);
                        foreach (var section in lod.PartIndices)
                        {
                            byte[] buffer = new byte[0x18];
                            for (int i = 0; i < section.Count; i++)
                            {
                                int index = section[i] / 8;
                                buffer[index] |= (byte)(1 << (section[i] % 8));
                            }
                            writer.Write(buffer);
                        }
                    }
                }
            }

            writer.WritePadding(16);

            if (HasNewPartBoneLayout)
            {
                if (m_meshType == MeshType.MeshType_Skinned)
                {
                    if (m_boneIndices.Count != 0)
                    {
                        meshContainer.AddOffset("BONEINDICES", m_boneIndices, writer);
                        foreach (var idx in m_boneIndices)
                        {
                            writer.Write(idx);
                        }

                        writer.WritePadding(16);
                    }
                    if (m_boneBoundingBoxes.Count != 0)
                    {
                        meshContainer.AddOffset("BONEBBOXES", m_boneBoundingBoxes, writer);
                        foreach (var bbox in m_boneBoundingBoxes)
                        {
                            writer.Write(bbox);
                        }

                        writer.WritePadding(16);
                    }
                }
                else if (m_meshType == MeshType.MeshType_Composite)
                {
                    if (HasPartTransforms(m_partTransforms))
                    {
                        meshContainer.AddOffset("PARTTRANSFORM", m_partTransforms, writer);
                        foreach (var lt in m_partTransforms)
                        {
                            writer.Write(lt);
                        }

                        writer.WritePadding(16);
                    }

                    if (m_partBoundingBoxes.Count != 0)
                    {
                        meshContainer.AddOffset("PARTBBOXES", m_partBoundingBoxes, writer);
                        foreach (var bbox in m_partBoundingBoxes)
                        {
                            writer.Write(bbox);
                        }

                        writer.WritePadding(16);
                    }
                }
            }
        }
    }
    #endregion

    #endregion

#nullable enable
    #region Neighborville mesh geometry

    internal sealed record MeshGeometry(IReadOnlyList<MeshGeometry.Section> Sections)
    {
        public IReadOnlyList<Matrix4x4> PartTransforms { get; init; } = [];

        internal readonly record struct RadiosityCoordinate(Vector2 UV, uint ChartId);

        public readonly record struct BoneInfluence(ushort PaletteIndex, byte Weight);

        public sealed record SkinBinding(ushort[] BonePalette, BoneInfluence[] Influences, int SlotsPerVertex);

        public sealed record Section(int Index, string Name, int MaterialId, MeshSubsetCategoryFlags Categories, Vector3[] Positions, int[] Indices)
        {
            public Vector3[]? Normals { get; init; }
            public Vector3[]? Tangents { get; init; }
            public Vector3[]? Bitangents { get; init; }
            public int[]? CompositePartIndices { get; init; }
            public SkinBinding? Skin { get; init; }
            public IReadOnlyDictionary<int, Vector2[]> TextureCoordinates { get; init; } = new Dictionary<int, Vector2[]>();
            public IReadOnlyDictionary<int, Vector4[]> VertexColors { get; init; } = new Dictionary<int, Vector4[]>();
            internal RadiosityCoordinate[]? RadiosityCoordinates { get; init; }
            internal ReadOnlyMemory<byte> PreservedVertices { get; init; }
        }

    }

    internal sealed class MeshSetGeometry
    {
        internal bool IsSkinned => m_lods.Any(lod => lod.IsSkinned);
        internal bool IsRigid => m_lods.All(lod => !lod.IsSkinned && !lod.IsComposite);
        internal bool CanImportComposite => m_lods.All(lod => lod.IsComposite && lod.PartTransforms.Length > 0);

        private const int c_sectionSize = 224;
        private const int c_sectionCountOffset = 24;
        private const int c_sectionPaletteCountOffset = 44;
        private const int c_declarationOffset = 64;
        private const int c_maxVertexStreams = 16;
        private const int c_indexFormatOffset = 84;
        private const int c_chunkOffset = 96;
        private const int c_inlineOffset = c_chunkOffset + 16;
        private const int c_maxLods = 6;
        private const int c_partTransformSize = 64;
        private const byte c_position = (byte)VertexElementUsage.Pos;
        private const byte c_boneIndices = (byte)VertexElementUsage.BoneIndices;
        private const byte c_boneIndices2 = (byte)VertexElementUsage.BoneIndices2;
        private const byte c_boneWeights = (byte)VertexElementUsage.BoneWeights;
        private const byte c_boneWeights2 = (byte)VertexElementUsage.BoneWeights2;
        private const byte c_normal = (byte)VertexElementUsage.Normal;
        private const byte c_tangent = (byte)VertexElementUsage.Tangent;
        private const byte c_bitangent = (byte)VertexElementUsage.Binormal;
        private const byte c_bitangentSign = (byte)VertexElementUsage.BinormalSign;
        private const byte c_color0 = (byte)VertexElementUsage.Color0;
        private const byte c_color1 = (byte)VertexElementUsage.Color1;
        private const byte c_texCoord0 = (byte)VertexElementUsage.TexCoord0;
        private const byte c_texCoord7 = (byte)VertexElementUsage.TexCoord7;
        private const byte c_radiosityTexCoord = (byte)VertexElementUsage.RadiosityTexCoord;
        private readonly byte[] m_resource;
        private readonly byte[] m_metadata;
        private readonly Lod[] m_lods;
        private MeshSetGeometry(byte[] inResource, byte[] inMetadata, Lod[] inLods)
        {
            m_resource = inResource;
            m_metadata = inMetadata;
            m_lods = inLods;
        }

        internal static MeshSetGeometry Read(byte[] inResource, ReadOnlySpan<byte> inMetadata, ProfileVersion inProfile)
        {
            if (inProfile != ProfileVersion.PlantsVsZombiesBattleforNeighborville)
            {
                throw new NotSupportedException("This MeshSet reader requires Battle for Neighborville.");
            }

            int count = BinaryPrimitives.ReadUInt16LittleEndian(ReadRange(inResource, 144, sizeof(ushort)));
            if (count is < 1 or > c_maxLods)
            {
                throw new InvalidDataException("The MeshSet LOD count is invalid.");
            }

            long inlineOffset = BinaryPrimitives.ReadUInt32LittleEndian(ReadRange(inMetadata, 0, sizeof(uint)));
            uint inlineSize = BinaryPrimitives.ReadUInt32LittleEndian(ReadRange(inMetadata, 4, sizeof(uint)));
            long inlineEnd = inlineOffset + inlineSize;
            if (inlineEnd > inResource.Length)
            {
                throw new InvalidDataException("The MeshSet inline buffer exceeds the resource.");
            }

            Lod[] lods = new Lod[count];
            for (int index = 0; index < count; index++)
            {
                long offset = ReadLong(ReadRange(inResource, 32 + index * sizeof(long), sizeof(long)));
                ReadOnlySpan<byte> lod = ReadRange(inResource, offset, c_chunkOffset + 20);
                uint sectionCount = ReadUInt(lod[8..]);
                long sectionOffset = ReadLong(lod[12..]);
                ReadRange(inResource, sectionOffset, (long)sectionCount * c_sectionSize);
                uint format = ReadUInt(lod[c_indexFormatOffset..]);
                int indexSize = format switch
                {
                    33 => sizeof(ushort),
                    46 => sizeof(uint),
                    _ => throw new InvalidDataException($"The MeshSet index format {format} is invalid.")
                };
                uint indexBytes = ReadUInt(lod[(c_indexFormatOffset + 4)..]);
                uint vertexBytes = ReadUInt(lod[(c_indexFormatOffset + 8)..]);
                Guid chunk = new(lod.Slice(c_chunkOffset, 16));
                MeshSubsetCategoryFlags[] categories = ReadCategories(inResource, lod[20..], (int)sectionCount);
                MeshType meshType = (MeshType)ReadUInt(lod);
                bool isSkinned = meshType == MeshType.MeshType_Skinned;
                bool isComposite = meshType == MeshType.MeshType_Composite;
                Matrix4x4[] transforms = isComposite ? ReadCompositeTransforms(inResource) : [];
                long lodInlineOffset = 0;
                if (chunk == Guid.Empty)
                {
                    lodInlineOffset = inlineOffset + ReadUInt(lod[c_inlineOffset..]);
                    if (inlineSize == 0 || lodInlineOffset + vertexBytes + indexBytes > inlineEnd)
                    {
                        throw new InvalidDataException("The MeshSet LOD has no complete inline geometry.");
                    }
                }
                lods[index] = new Lod(sectionOffset, categories, chunk, lodInlineOffset, vertexBytes, indexBytes, indexSize, isSkinned, isComposite, transforms);
            }
            return new MeshSetGeometry(inResource, inMetadata.ToArray(), lods);
        }

        private List<MeshGeometry.Section> ReadPassSections(Lod lod, ReadOnlySpan<byte> vertices, ReadOnlySpan<byte> indices,
            CancellationToken inToken)
        {
            int countOffset = c_sectionCountOffset;
            List<MeshGeometry.Section> sections = new(lod.Categories.Length);
            for (int index = 0; index < lod.Categories.Length; index++)
            {
                inToken.ThrowIfCancellationRequested();
                ReadOnlySpan<byte> section = m_resource.AsSpan((int)lod.SectionOffset + index * c_sectionSize, c_sectionSize);
                uint count = ReadUInt(section[(countOffset + 12)..]);
                if (count == 0 || section[countOffset + 17] != 3)
                {
                    continue;
                }
                long indexCount = (long)ReadUInt(section[countOffset..]) * 3;
                ReadOnlySpan<byte> indexBytes = ReadRange(indices, (long)ReadUInt(section[(countOffset + 4)..]) * lod.IndexWidth,
                    indexCount * lod.IndexWidth);
                int[] triangles = new int[(int)indexCount];
                for (int vertex = 0; vertex < triangles.Length; vertex++)
                {
                    ReadOnlySpan<byte> value = indexBytes[(vertex * lod.IndexWidth)..];
                    uint local = lod.IndexWidth == 2 ? BinaryPrimitives.ReadUInt16LittleEndian(value) : ReadUInt(value);
                    if (local >= count)
                    {
                        throw new InvalidDataException("A MeshSet triangle index exceeds its section vertices.");
                    }
                    triangles[vertex] = (int)local;
                }
                VertexLayout layout = new(section[c_declarationOffset..], vertices, ReadUInt(section[(countOffset + 8)..]), count, c_maxVertexStreams);
                sections.Add(new MeshGeometry.Section(index, ReadSectionName(section), unchecked((int)ReadUInt(section[16..])),
                    lod.Categories[index], layout.ReadPositions(), triangles)
                {
                    CompositePartIndices = lod.IsComposite ? layout.ReadCompositePartIndices() : null
                });
            }
            return sections;
        }

        private ReadOnlySpan<byte> ReadLodData(Lod inLod, Func<Guid, byte[]> inReadChunk) =>
            inLod.Chunk == Guid.Empty ? ReadRange(m_resource, inLod.InlineOffset, (long)inLod.VertexSize + inLod.IndexSize)
                : inReadChunk(inLod.Chunk);

        private string ReadSectionName(ReadOnlySpan<byte> inSection)
        {
            long offset = ReadLong(inSection[8..]);
            ReadOnlySpan<byte> name = ReadRange(m_resource, offset, m_resource.Length - offset);
            int end = name.IndexOf((byte)0);
            return end >= 0 ? Encoding.UTF8.GetString(name[..end]) : throw new InvalidDataException("The MeshSet section name is unterminated.");
        }

        private static MeshSubsetCategoryFlags[] ReadCategories(
            ReadOnlySpan<byte> inResource, ReadOnlySpan<byte> inTables, int inSectionCount)
        {
            MeshSubsetCategoryFlags[] categories = new MeshSubsetCategoryFlags[inSectionCount];
            for (int index = 0; index < (int)MeshSubsetCategory.MeshSubsetCategoryCount; index++)
            {
                ReadOnlySpan<byte> table = inTables[(index * (sizeof(uint) + sizeof(long)))..];
                uint count = ReadUInt(table);
                if (count == 0)
                {
                    continue;
                }

                long offset = ReadLong(table[sizeof(uint)..]);
                foreach (byte section in ReadRange(inResource, offset, count))
                {
                    if (section >= categories.Length)
                    {
                        throw new InvalidDataException("A MeshSet category references an unavailable section.");
                    }
                    categories[section] |= (MeshSubsetCategoryFlags)(1 << index);
                }
            }
            return categories;
        }

        private static Matrix4x4[] ReadCompositeTransforms(ReadOnlySpan<byte> inResource)
        {
            ReadOnlySpan<byte> header = ReadRange(inResource, 148, 12);
            int count = BinaryPrimitives.ReadUInt16LittleEndian(header);
            long transformOffset = ReadLong(header[4..]);
            if (count == 0)
            {
                return [];
            }
            if (transformOffset == 0)
            {
                Matrix4x4[] identity = new Matrix4x4[(int)count];
                Array.Fill(identity, Matrix4x4.Identity);
                return identity;
            }

            ReadOnlySpan<byte> transforms = ReadRange(inResource, transformOffset, (long)count * c_partTransformSize);
            Matrix4x4[] result = new Matrix4x4[(int)count];
            for (int part = 0; part < result.Length; part++)
            {
                ReadOnlySpan<byte> matrix = transforms[(part * c_partTransformSize)..];
                Vector3 right = ReadFloatVector(matrix);
                Vector3 up = ReadFloatVector(matrix[16..]);
                Vector3 forward = ReadFloatVector(matrix[32..]);
                Vector3 translation = ReadFloatVector(matrix[48..]);
                result[part] = new Matrix4x4(right.X, right.Y, right.Z, 0, up.X, up.Y, up.Z, 0,
                    forward.X, forward.Y, forward.Z, 0, translation.X, translation.Y, translation.Z, 1);
            }
            return result;
        }

        private static Vector3 ReadFloatVector(ReadOnlySpan<byte> inBytes)
        {
            Vector3 vector = new(ReadFloat(inBytes), ReadFloat(inBytes[4..]), ReadFloat(inBytes[8..]));
            if (!float.IsFinite(vector.X) || !float.IsFinite(vector.Y) || !float.IsFinite(vector.Z))
            {
                throw new InvalidDataException("The MeshSet has a non-finite vertex or transform vector.");
            }
            return vector;
        }

        private static ReadOnlySpan<byte> ReadRange(ReadOnlySpan<byte> inData, long inOffset, long inLength)
        {
            if (inOffset < 0 || inLength < 0 || inOffset > inData.Length || inLength > inData.Length - inOffset)
            {
                throw new InvalidDataException("A MeshSet buffer extends beyond its source.");
            }
            return inData.Slice((int)inOffset, (int)inLength);
        }

        private static uint ReadUInt(ReadOnlySpan<byte> inBytes) => BinaryPrimitives.ReadUInt32LittleEndian(inBytes);

        private static long ReadLong(ReadOnlySpan<byte> inBytes) => BinaryPrimitives.ReadInt64LittleEndian(inBytes);

        private static float ReadFloat(ReadOnlySpan<byte> inBytes) => BinaryPrimitives.ReadSingleLittleEndian(inBytes);

        private static float ReadHalf(ReadOnlySpan<byte> inBytes) => (float)BinaryPrimitives.ReadHalfLittleEndian(inBytes);

        private sealed record Lod(long SectionOffset, MeshSubsetCategoryFlags[] Categories, Guid Chunk,
            long InlineOffset, uint VertexSize, uint IndexSize, int IndexWidth, bool IsSkinned, bool IsComposite, Matrix4x4[] PartTransforms);

        private static void ValidateDeclaration(ReadOnlySpan<byte> inDeclaration, int inMaxStreams = 4)
        {
            int counts = 64 + inMaxStreams * 2;
            if (inDeclaration[counts] > 16 || inDeclaration[counts + 1] > inMaxStreams)
            {
                throw new InvalidDataException("The MeshSet section declaration exceeds its vertex elements or streams.");
            }
        }

        private readonly ref struct VertexLayout
        {
            private readonly ReadOnlySpan<byte> m_declaration;
            private readonly ReadOnlySpan<byte> m_vertices;
            private readonly long m_vertexOffset;
            private readonly uint m_vertexCount;
            private readonly int m_counts;

            public VertexLayout(ReadOnlySpan<byte> inDeclaration, ReadOnlySpan<byte> inVertices, long inVertexOffset, uint inVertexCount, int inMaxStreams)
            {
                ValidateDeclaration(inDeclaration, inMaxStreams);
                m_counts = 64 + inMaxStreams * 2;
                m_declaration = inDeclaration;
                m_vertices = inVertices;
                m_vertexOffset = inVertexOffset;
                m_vertexCount = inVertexCount;
            }

            public Vector3[] ReadPositions()
            {
                int element = FindElement(c_position);
                if (element < 0)
                {
                    throw new InvalidDataException("A MeshSet triangle section has no position element.");
                }
                return ReadPositions(element);
            }

            public int[] ReadCompositePartIndices()
            {
                int element = FindElement(c_boneIndices);
                int[] indices = new int[(int)m_vertexCount];
                if (element < 0)
                {
                    return indices;
                }

                int width = GetBoneIndexWidth(element);
                ReadOnlySpan<byte> data = ReadElementStream(element, width, out int stride);
                for (int vertex = 0; vertex < indices.Length; vertex++)
                {
                    ReadOnlySpan<byte> packed = data[(vertex * stride)..];
                    indices[vertex] = width == 4 ? packed[3] : BinaryPrimitives.ReadUInt16LittleEndian(packed[6..]);
                }
                return indices;
            }

            private int GetBoneIndexWidth(int inElement)
            {
                VertexElementFormat format = (VertexElementFormat)m_declaration[inElement + 1];
                int width = BoneIndexWidth(format);
                return width != 0 ? width : throw new NotSupportedException($"MeshSet bone indices use unsupported format {(byte)format}.");
            }

            private int FindElement(byte inUsage)
            {
                for (int element = 0; element < m_declaration[m_counts] * 4; element += 4)
                {
                    if (m_declaration[element] == inUsage)
                    {
                        return element;
                    }
                }
                return -1;
            }

            private Vector3[] ReadPositions(int inElement)
            {
                VertexElementFormat format = (VertexElementFormat)m_declaration[inElement + 1];
                int width = format switch
                {
                    VertexElementFormat.Float3 => 12,
                    VertexElementFormat.Float4 => 16,
                    VertexElementFormat.Half3 => 6,
                    VertexElementFormat.Half4 => 8,
                    _ => 0
                };
                if (width == 0)
                {
                    throw new NotSupportedException($"MeshSet position format {(byte)format} is unsupported.");
                }
                bool isFloat = format is VertexElementFormat.Float3 or VertexElementFormat.Float4;
                ReadOnlySpan<byte> data = ReadElementStream(inElement, width, out int stride);
                Vector3[] vectors = new Vector3[(int)m_vertexCount];
                for (int vertex = 0; vertex < vectors.Length; vertex++)
                {
                    ReadOnlySpan<byte> value = data[(vertex * stride)..];
                    Vector3 vector = isFloat ? new Vector3(ReadFloat(value), ReadFloat(value[4..]), ReadFloat(value[8..]))
                        : new Vector3(ReadHalf(value), ReadHalf(value[2..]), ReadHalf(value[4..]));
                    if (!float.IsFinite(vector.X) || !float.IsFinite(vector.Y) || !float.IsFinite(vector.Z))
                    {
                        throw new InvalidDataException("The MeshSet has a non-finite vertex vector.");
                    }
                    vectors[vertex] = vector;
                }
                return vectors;
            }

            private ReadOnlySpan<byte> ReadElementStream(int inElement, int inWidth, out int outStride)
            {
                int field = m_declaration[inElement + 2];
                int stream = m_declaration[inElement + 3];
                if (stream >= m_declaration[m_counts + 1])
                {
                    throw new InvalidDataException("A MeshSet element references an unavailable vertex stream.");
                }

                long streamOffset = m_vertexOffset;
                for (int previous = 0; previous < stream; previous++)
                {
                    streamOffset += (long)m_vertexCount * m_declaration[64 + previous * 2];
                }
                outStride = m_declaration[64 + stream * 2];
                if (field + inWidth > outStride)
                {
                    throw new InvalidDataException("A MeshSet element does not fit its vertex stride.");
                }
                return ReadRange(m_vertices, streamOffset, (long)m_vertexCount * outStride)[field..];
            }
        }

        #region Imported sections

        internal GeometryReplacement ImportRigidFbx(string inPath, CancellationToken inToken, Func<Guid, byte[]> inReadChunk)
        {
            if (!IsRigid)
            {
                throw new NotSupportedException("FBX import is currently available for rigid MeshSets.");
            }
            return ReplaceGeometry(MapImportedLods(MeshFbxImport.ReadRigidSections(inPath, inToken), inToken, inReadChunk), null, inToken);
        }

        internal GeometryReplacement ImportSkinnedFbx(string inPath, MeshSkeleton inSkeleton, CancellationToken inToken,
            Func<Guid, byte[]> inReadChunk)
        {
            if (!m_lods.All(lod => lod.IsSkinned))
            {
                throw new NotSupportedException("Skinned FBX import requires a skinned MeshSet.");
            }
            return ReplaceGeometry(MapImportedLods(MeshFbxImport.ReadSkinnedSections(inPath, inSkeleton, inToken, inAllowProceduralBones: true), inToken, inReadChunk), inSkeleton, inToken);
        }

        internal GeometryReplacement ImportCompositeFbx(string inPath, CancellationToken inToken, Func<Guid, byte[]> inReadChunk)
        {
            if (!CanImportComposite)
            {
                throw new NotSupportedException("This MeshSet does not support composite FBX import.");
            }
            IReadOnlyList<MeshFbxImport.Section> sections = MeshFbxImport.ReadCompositeSections(inPath, m_lods[0].PartTransforms,
                out Matrix4x4[] transforms, inToken);
            MeshGeometry[] lods = MapImportedLods(sections, inToken, inReadChunk);
            for (int lod = 0; lod < lods.Length; lod++)
            {
                lods[lod] = lods[lod] with { PartTransforms = transforms };
            }
            return ReplaceGeometry(lods, null, inToken);
        }

        private MeshGeometry[] MapImportedLods(IEnumerable<MeshFbxImport.Section> inSections, CancellationToken inToken,
            Func<Guid, byte[]> inReadChunk)
        {
            ILookup<int, MeshFbxImport.Section> imported = inSections.ToLookup(section => section.Lod);
            MeshGeometry[] lods = new MeshGeometry[m_lods.Length];
            for (int lod = 0; lod < lods.Length; lod++)
            {
                inToken.ThrowIfCancellationRequested();
                if (!imported.Contains(lod))
                {
                    throw new InvalidDataException($"The FBX file is missing LOD {lod}.");
                }
                lods[lod] = MapPassSections(lod, imported[lod], inReadChunk, inToken);
            }
            return lods;
        }

        private MeshGeometry.Section ToSlot(Lod inLod, MeshGeometry.Section inSource, MeshFbxImport.Skin? inWeights, MeshGeometry.Section inSlot,
            CancellationToken inToken) => inSource with
        {
            Index = inSlot.Index,
            Name = inSlot.Name,
            MaterialId = inSlot.MaterialId,
            Categories = inSlot.Categories,
            Skin = inLod.IsSkinned ? BindSkin(inLod, inSlot, inWeights, inToken) : null
        };

        private MeshGeometry.SkinBinding? BindSkin(Lod inLod, MeshGeometry.Section inSlot, MeshFbxImport.Skin? inWeights, CancellationToken inToken)
        {
            ReadOnlySpan<byte> header = m_resource.AsSpan((int)inLod.SectionOffset + inSlot.Index * c_sectionSize, c_sectionSize);
            ReadOnlySpan<byte> declaration = header[c_declarationOffset..];
            ValidateDeclaration(declaration, c_maxVertexStreams);
            int counts = 64 + c_maxVertexStreams * 2;
            int slots = 0;
            for (int offset = 0; offset < declaration[counts] * 4; offset += 4)
            {
                slots = declaration[offset] switch
                {
                    c_boneIndices or c_boneWeights => Math.Max(slots, 4),
                    c_boneIndices2 or c_boneWeights2 => 8,
                    _ => slots
                };
            }
            if (slots == 0)
            {
                return null;
            }
            if (inWeights is null)
            {
                throw new InvalidDataException($"The FBX section for '{inSlot.Name}' requires skin weights.");
            }
            return inWeights.BuildBinding(slots, header[c_sectionCountOffset + 18], inToken);
        }

        private static MeshGeometry.Section CombineSections(IReadOnlyList<MeshGeometry.Section> inSections)
        {
            if (inSections.Count == 1)
            {
                return inSections[0];
            }
            List<int> indices = new();
            int offset = 0;
            foreach (MeshGeometry.Section section in inSections)
            {
                foreach (int index in section.Indices)
                {
                    indices.Add(checked(index + offset));
                }
                offset = checked(offset + section.Positions.Length);
            }
            return inSections[0] with
            {
                Positions = inSections.SelectMany(section => section.Positions).ToArray(),
                Indices = indices.ToArray(),
                Normals = inSections.SelectMany(section => section.Normals!).ToArray(),
                Tangents = inSections.SelectMany(section => section.Tangents!).ToArray(),
                Bitangents = inSections.SelectMany(section => section.Bitangents!).ToArray(),
                CompositePartIndices = inSections[0].CompositePartIndices is null ? null
                    : inSections.SelectMany(section => section.CompositePartIndices!).ToArray(),
                TextureCoordinates = CombineChannels(inSections, section => section.TextureCoordinates),
                VertexColors = CombineChannels(inSections, section => section.VertexColors)
            };
        }

        private static Dictionary<int, T[]> CombineChannels<T>(IReadOnlyList<MeshGeometry.Section> inSections,
            Func<MeshGeometry.Section, IReadOnlyDictionary<int, T[]>> inChannels) =>
            inSections.SelectMany(section => inChannels(section).Keys).Distinct().ToDictionary(channel => channel,
                channel => inSections.SelectMany(section => inChannels(section).GetValueOrDefault(channel)
                    ?? new T[section.Positions.Length]).ToArray());

        private static MeshGeometry.Section BuildTangentFrame(MeshGeometry.Section inSection, CancellationToken inToken)
        {
            if (inSection.Normals is not null && inSection.Tangents is not null && inSection.Bitangents is not null)
            {
                return inSection;
            }
            int count = inSection.Positions.Length;
            Vector3[] faceNormals = new Vector3[count];
            Vector3[] uvTangents = new Vector3[count];
            Vector3[] uvBitangents = new Vector3[count];
            inSection.TextureCoordinates.TryGetValue(0, out Vector2[]? uv);
            for (int start = 0; start < inSection.Indices.Length; start += 3)
            {
                if ((start & 4095) == 0)
                {
                    inToken.ThrowIfCancellationRequested();
                }
                int a = inSection.Indices[start];
                int b = inSection.Indices[start + 1];
                int c = inSection.Indices[start + 2];
                Vector3 edge1 = inSection.Positions[b] - inSection.Positions[a];
                Vector3 edge2 = inSection.Positions[c] - inSection.Positions[a];
                Vector3 normal = Vector3.Cross(edge1, edge2);
                AddTriangle(faceNormals, a, b, c, normal);
                if (uv is not null)
                {
                    Vector2 delta1 = uv[b] - uv[a];
                    Vector2 delta2 = uv[c] - uv[a];
                    float determinant = delta1.X * delta2.Y - delta1.Y * delta2.X;
                    if (MathF.Abs(determinant) > 1e-12f)
                    {
                        AddTriangle(uvTangents, a, b, c, (edge1 * delta2.Y - edge2 * delta1.Y) / determinant);
                        AddTriangle(uvBitangents, a, b, c, (edge2 * delta1.X - edge1 * delta2.X) / determinant);
                    }
                }
            }

            Vector3[] normals = new Vector3[count];
            Vector3[] tangents = new Vector3[count];
            Vector3[] bitangents = new Vector3[count];
            for (int index = 0; index < count; index++)
            {
                if ((index & 4095) == 0)
                {
                    inToken.ThrowIfCancellationRequested();
                }
                Vector3 normal = UnitOr(inSection.Normals?[index] ?? faceNormals[index], Vector3.UnitZ);
                Vector3 tangent = inSection.Tangents?[index] ?? uvTangents[index];
                Vector3 axis = MathF.Abs(normal.X) < 0.9f ? Vector3.UnitX : Vector3.UnitY;
                tangent = UnitOr(tangent - normal * Vector3.Dot(normal, tangent), Vector3.Normalize(axis - normal * Vector3.Dot(normal, axis)));
                Vector3 perpendicular = Vector3.Cross(normal, tangent);
                Vector3 bitangent = inSection.Bitangents?[index] ?? uvBitangents[index];
                normals[index] = normal;
                tangents[index] = tangent;
                bitangents[index] = Vector3.Dot(perpendicular, bitangent) < 0 ? -perpendicular : perpendicular;
            }
            return inSection with { Normals = normals, Tangents = tangents, Bitangents = bitangents };
        }

        private static void AddTriangle(Vector3[] inValues, int inA, int inB, int inC, Vector3 inValue)
        {
            inValues[inA] += inValue;
            inValues[inB] += inValue;
            inValues[inC] += inValue;
        }

        private static Vector3 UnitOr(Vector3 inValue, Vector3 inDefault)
        {
            float length = inValue.LengthSquared();
            return float.IsFinite(length) && length > 1e-20f ? inValue / MathF.Sqrt(length) : inDefault;
        }

        #endregion

        #region Depth and shadow passes

        private const MeshSubsetCategoryFlags c_colorPasses = MeshSubsetCategoryFlags.MeshSubsetCategoryFlags_Opaque | MeshSubsetCategoryFlags.MeshSubsetCategoryFlags_Transparent | MeshSubsetCategoryFlags.MeshSubsetCategoryFlags_TransparentDecal;
        private const MeshSubsetCategoryFlags c_auxiliaryPasses = MeshSubsetCategoryFlags.MeshSubsetCategoryFlags_ZOnly | MeshSubsetCategoryFlags.MeshSubsetCategoryFlags_Shadow;

        private MeshGeometry MapPassSections(int inLevel, IEnumerable<MeshFbxImport.Section> inImported,
            Func<Guid, byte[]> inReadChunk, CancellationToken inToken)
        {
            Lod lod = m_lods[inLevel];
            ReadOnlySpan<byte> data = ReadLodData(lod, inReadChunk);
            ReadOnlySpan<byte> vertices = ReadRange(data, 0, lod.VertexSize);
            ReadOnlySpan<byte> indices = ReadRange(data, lod.VertexSize, lod.IndexSize);
            List<MeshGeometry.Section> original = ReadPassSections(lod, vertices, indices, inToken);
            MeshGeometry.Section[] visible = original.Where(section => (section.Categories & c_colorPasses) != 0).ToArray();
            Dictionary<int, MeshFbxImport.Section> mapped = new();
            Queue<MeshFbxImport.Section> unmatched = new();
            foreach (MeshFbxImport.Section imported in inImported)
            {
                MeshFbxImport.Section source = imported with { Geometry = BuildTangentFrame(imported.Geometry, inToken) };
                MeshGeometry.Section? slot = Array.Find(visible, section => section.Name == source.Geometry.Name && !mapped.ContainsKey(section.Index));
                if (slot is null)
                {
                    unmatched.Enqueue(source);
                }
                else
                {
                    mapped.Add(slot.Index, source);
                }
            }
            foreach (MeshGeometry.Section slot in visible)
            {
                if (!mapped.ContainsKey(slot.Index) && unmatched.TryDequeue(out MeshFbxImport.Section? source))
                {
                    mapped.Add(slot.Index, source);
                }
            }
            if (mapped.Count == 0 || unmatched.Count > 0)
            {
                throw new InvalidDataException($"The FBX sections do not fit MeshSet LOD {inLevel}.");
            }

            List<MeshGeometry.Section> result = new();
            foreach (MeshGeometry.Section slot in visible)
            {
                if (mapped.TryGetValue(slot.Index, out MeshFbxImport.Section? source))
                {
                    result.Add(ToSlot(lod, source.Geometry, source.Weights, slot, inToken));
                }
            }

            (MeshGeometry.Section Section, Dictionary<PassTriangle, int> Triangles)[]? triangles = null;
            foreach (MeshGeometry.Section pass in original.Where(section => (section.Categories & c_colorPasses) == 0
                && (section.Categories & c_auxiliaryPasses) != 0 && section.Indices.Length != 0))
            {
                if ((pass.Categories & MeshSubsetCategoryFlags.MeshSubsetCategoryFlags_Shadow) != 0 && !visible.Any(section => section.MaterialId == pass.MaterialId))
                {
                    result.Add(PreserveOriginalPass(lod, pass, vertices));
                    continue;
                }

                triangles ??= visible.OrderByDescending(section => section.Indices.Length)
                    .Select(section => (Section: section, Triangles: CountPassTriangles(section, inToken))).ToArray();
                Dictionary<PassTriangle, int> remaining = CountPassTriangles(pass, inToken);
                HashSet<int> matched = new();
                foreach (var (section, sourceTriangles) in triangles)
                {
                    inToken.ThrowIfCancellationRequested();
                    if (sourceTriangles.Count > 0 && sourceTriangles.All(pair => remaining.GetValueOrDefault(pair.Key) >= pair.Value))
                    {
                        ConsumePassTriangles(remaining, sourceTriangles);
                        matched.Add(section.Index);
                    }
                }
                if (remaining.Count > 0 && (pass.Categories & MeshSubsetCategoryFlags.MeshSubsetCategoryFlags_ZOnly) != 0 && HasHalfPositions(lod, pass.Index))
                {
                    int remainingCount = remaining.Values.Sum();
                    foreach (var (section, sourceTriangles) in triangles)
                    {
                        int triangleCount = section.Indices.Length / 3;
                        if (triangleCount > 0 && triangleCount <= remainingCount && !matched.Contains(section.Index)
                            && HasHalfPositions(lod, section.Index) && TryMatchQuantizedTriangles(remaining, sourceTriangles, inToken))
                        {
                            matched.Add(section.Index);
                            remainingCount -= triangleCount;
                        }
                    }
                }
                if (remaining.Count == 0)
                {
                    MeshFbxImport.Section[] contributors = triangles.Where(pair => matched.Contains(pair.Section.Index)
                        && mapped.ContainsKey(pair.Section.Index)).Select(pair => mapped[pair.Section.Index]).ToArray();
                    if (contributors.Length != 0)
                    {
                        MeshFbxImport.Skin? weights = lod.IsSkinned ? new MeshFbxImport.Skin(contributors.SelectMany(section =>
                            section.Weights?.Vertices ?? Enumerable.Repeat(Array.Empty<MeshFbxImport.Weight>(), section.Geometry.Positions.Length)).ToArray()) : null;
                        result.Add(ToSlot(lod, CombineSections(contributors.Select(source => source.Geometry).ToArray()), weights, pass, inToken));
                    }
                }
                else if ((pass.Categories & MeshSubsetCategoryFlags.MeshSubsetCategoryFlags_ZOnly) == 0)
                {
                    // A separate artist-authored shadow mesh can have different topology.
                    result.Add(PreserveOriginalPass(lod, pass, vertices));
                }
                else
                {
                    throw new NotSupportedException($"LOD {inLevel} depth subset {pass.Index} could not be matched to the original color geometry.");
                }
            }
            foreach (MeshGeometry.Section section in original.Where(section => section.Categories == 0))
            {
                result.Add(PreserveOriginalPass(lod, section, vertices));
            }
            return new MeshGeometry(result);
        }

        private bool HasHalfPositions(Lod inLod, int inSection)
        {
            ReadOnlySpan<byte> declaration = m_resource.AsSpan((int)inLod.SectionOffset + inSection * c_sectionSize + c_declarationOffset);
            for (int element = 0; element < 64; element += 4)
            {
                if (declaration[element] == c_position)
                {
                    return (VertexElementFormat)declaration[element + 1] is VertexElementFormat.Half3 or VertexElementFormat.Half4;
                }
            }
            return false;
        }

        private MeshGeometry.Section PreserveOriginalPass(Lod inLod, MeshGeometry.Section inPass, ReadOnlySpan<byte> inVertices)
        {
            ReadOnlySpan<byte> header = m_resource.AsSpan((int)inLod.SectionOffset + inPass.Index * c_sectionSize, c_sectionSize);
            ReadOnlySpan<byte> declaration = header[c_declarationOffset..];
            int stride = 0;
            for (int stream = 0; stream < declaration[64 + c_maxVertexStreams * 2 + 1]; stream++)
            {
                stride += declaration[64 + stream * 2];
            }
            return inPass with
            {
                PreservedVertices = ReadRange(inVertices, ReadUInt(header[(c_sectionCountOffset + 8)..]),
                    (long)inPass.Positions.Length * stride).ToArray()
            };
        }

        private static (byte[] Vertices, int[] Indices, int VertexCount) WeldPass(ReadOnlySpan<byte> inDeclaration, int inMaxStreams,
            byte[] inVertices, int[] inIndices, int inVertexCount, CancellationToken inToken)
        {
            int streamCount = inDeclaration[65 + inMaxStreams * 2];
            (int Offset, int Stride)[] streams = new (int, int)[streamCount];
            int offset = 0;
            for (int index = 0; index < streams.Length; index++)
            {
                int stride = inDeclaration[64 + index * 2];
                streams[index] = (offset, stride);
                offset += stride * inVertexCount;
            }

            ReadOnlySpan<byte> ReadVertex(int inVertex, int inOffset, int inStride) =>
                inVertices.AsSpan(inOffset + inVertex * inStride, inStride);

            bool EqualsVertex(int inLeft, int inRight)
            {
                foreach ((int streamOffset, int stride) in streams)
                {
                    if (!ReadVertex(inLeft, streamOffset, stride).SequenceEqual(ReadVertex(inRight, streamOffset, stride)))
                    {
                        return false;
                    }
                }
                return true;
            }

            int HashVertex(int inVertex)
            {
                HashCode hash = new();
                foreach ((int streamOffset, int stride) in streams)
                {
                    hash.AddBytes(ReadVertex(inVertex, streamOffset, stride));
                }
                return hash.ToHashCode();
            }

            Dictionary<int, int> unique = new(EqualityComparer<int>.Create(EqualsVertex, HashVertex));
            int[] remap = new int[inVertexCount];
            for (int vertex = 0; vertex < inVertexCount; vertex++)
            {
                if ((vertex & 4095) == 0)
                {
                    inToken.ThrowIfCancellationRequested();
                }
                ref int index = ref CollectionsMarshal.GetValueRefOrAddDefault(unique, vertex, out bool exists);
                if (!exists)
                {
                    index = unique.Count - 1;
                }
                remap[vertex] = index;
            }
            if (unique.Count == inVertexCount)
            {
                return (inVertices, inIndices, inVertexCount);
            }

            int[] indices = new int[inIndices.Length];
            for (int index = 0; index < inIndices.Length; index++)
            {
                if ((index & 4095) == 0)
                {
                    inToken.ThrowIfCancellationRequested();
                }
                int vertex = inIndices[index];
                if ((uint)vertex >= (uint)inVertexCount)
                {
                    throw new InvalidDataException("A replacement section index exceeds its vertex count.");
                }
                indices[index] = remap[vertex];
            }
            byte[] packed = new byte[checked(inVertices.Length / inVertexCount * unique.Count)];
            offset = 0;
            foreach ((int streamOffset, int stride) in streams)
            {
                foreach ((int source, int destination) in unique)
                {
                    ReadVertex(source, streamOffset, stride).CopyTo(packed.AsSpan(offset + destination * stride, stride));
                }
                offset += unique.Count * stride;
            }
            return (packed, indices, unique.Count);
        }

        private readonly record struct PassVertex(Vector3 Position, int Part);
        private readonly record struct PassTriangle(PassVertex A, PassVertex B, PassVertex C);

        private static Dictionary<PassTriangle, int> CountPassTriangles(MeshGeometry.Section inSection, CancellationToken inToken)
        {
            Dictionary<PassTriangle, int> triangles = new();
            PassVertex ReadVertex(int inIndex)
            {
                int vertex = inSection.Indices[inIndex];
                return new PassVertex(inSection.Positions[vertex], inSection.CompositePartIndices?[vertex] ?? -1);
            }
            for (int index = 0; index < inSection.Indices.Length; index += 3)
            {
                if ((index & 4095) == 0)
                {
                    inToken.ThrowIfCancellationRequested();
                }
                PassTriangle triangle = SortPassTriangle(ReadVertex(index), ReadVertex(index + 1), ReadVertex(index + 2));
                CollectionsMarshal.GetValueRefOrAddDefault(triangles, triangle, out _)++;
            }
            return triangles;
        }

        private static void ConsumePassTriangles(Dictionary<PassTriangle, int> ioRemaining, Dictionary<PassTriangle, int> inConsumed)
        {
            foreach ((PassTriangle triangle, int count) in inConsumed)
            {
                int left = ioRemaining[triangle] - count;
                if (left == 0)
                {
                    ioRemaining.Remove(triangle);
                }
                else
                {
                    ioRemaining[triangle] = left;
                }
            }
        }

        private static bool TryMatchQuantizedTriangles(Dictionary<PassTriangle, int> ioRemaining,
            Dictionary<PassTriangle, int> inSource, CancellationToken inToken)
        {
            Dictionary<PassTriangle, int> consumed = new();
            foreach ((PassTriangle triangle, int count) in inSource)
            {
                int exact = Math.Min(ioRemaining.GetValueOrDefault(triangle), count);
                if (exact > 0)
                {
                    consumed.Add(triangle, exact);
                }
            }

            // Each vertex may differ by one half-precision step on one coordinate. Require a unique triangle match.
            foreach ((PassTriangle triangle, int count) in inSource)
            {
                inToken.ThrowIfCancellationRequested();
                int missing = count - Math.Min(ioRemaining.GetValueOrDefault(triangle), count);
                if (missing == 0)
                {
                    continue;
                }

                PassTriangle? match = FindQuantizedMatch(triangle, ioRemaining, consumed);
                if (match is not { } replacement || ioRemaining[replacement] - consumed.GetValueOrDefault(replacement) < missing)
                {
                    return false;
                }
                consumed[replacement] = consumed.GetValueOrDefault(replacement) + missing;
            }

            ConsumePassTriangles(ioRemaining, consumed);
            return true;
        }

        private static PassTriangle? FindQuantizedMatch(PassTriangle inTriangle, Dictionary<PassTriangle, int> inRemaining,
            Dictionary<PassTriangle, int> inConsumed)
        {
            Span<PassVertex> first = stackalloc PassVertex[7];
            Span<PassVertex> second = stackalloc PassVertex[7];
            Span<PassVertex> third = stackalloc PassVertex[7];
            int firstCount = GetAdjacentPassVertices(inTriangle.A, first);
            int secondCount = GetAdjacentPassVertices(inTriangle.B, second);
            int thirdCount = GetAdjacentPassVertices(inTriangle.C, third);

            PassTriangle? match = null;
            foreach (PassVertex a in first[..firstCount])
            {
                foreach (PassVertex b in second[..secondCount])
                {
                    foreach (PassVertex c in third[..thirdCount])
                    {
                        PassTriangle candidate = SortPassTriangle(a, b, c);
                        if (inRemaining.GetValueOrDefault(candidate) <= inConsumed.GetValueOrDefault(candidate))
                        {
                            continue;
                        }
                        if (match is { } existing && existing != candidate)
                        {
                            return null;
                        }
                        match = candidate;
                    }
                }
            }
            return match;
        }

        private static int GetAdjacentPassVertices(PassVertex inVertex, Span<PassVertex> outVertices)
        {
            outVertices[0] = inVertex;
            int count = 1;
            for (int axis = 0; axis < 3; axis++)
            {
                Half coordinate = (Half)inVertex.Position[axis];
                for (int direction = -1; direction <= 1; direction += 2)
                {
                    Half adjacent = direction < 0 ? Half.BitDecrement(coordinate) : Half.BitIncrement(coordinate);
                    if (Half.IsFinite(adjacent))
                    {
                        Vector3 position = inVertex.Position;
                        position[axis] = (float)adjacent;
                        outVertices[count++] = inVertex with { Position = position };
                    }
                }
            }
            return count;
        }

        private static PassTriangle SortPassTriangle(PassVertex inA, PassVertex inB, PassVertex inC)
        {
            if (ComparePassVertices(inA, inB) > 0)
            {
                (inA, inB) = (inB, inA);
            }
            if (ComparePassVertices(inB, inC) > 0)
            {
                (inB, inC) = (inC, inB);
            }
            if (ComparePassVertices(inA, inB) > 0)
            {
                (inA, inB) = (inB, inA);
            }
            return new PassTriangle(inA, inB, inC);
        }

        private static int ComparePassVertices(PassVertex inLeft, PassVertex inRight)
        {
            int part = inLeft.Part.CompareTo(inRight.Part);
            if (part != 0)
            {
                return part;
            }
            int x = inLeft.Position.X.CompareTo(inRight.Position.X);
            if (x != 0)
            {
                return x;
            }
            int y = inLeft.Position.Y.CompareTo(inRight.Position.Y);
            return y != 0 ? y : inLeft.Position.Z.CompareTo(inRight.Position.Z);
        }

        private static void WriteMeshBounds(Span<byte> inHeader, IReadOnlyList<MeshGeometry> inLods)
        {
            Vector3 min = new(float.PositiveInfinity);
            Vector3 max = new(float.NegativeInfinity);
            foreach (MeshGeometry lod in inLods)
            {
                foreach (MeshGeometry.Section section in lod.Sections)
                {
                    for (int vertex = 0; vertex < section.Positions.Length; vertex++)
                    {
                        Vector3 position = section.Positions[vertex];
                        if (section.CompositePartIndices is { } parts)
                        {
                            int part = parts[vertex];
                            if ((uint)part >= (uint)lod.PartTransforms.Count)
                            {
                                throw new InvalidDataException("A vertex references an unavailable composite part.");
                            }
                            position = Vector3.Transform(position, lod.PartTransforms[part]);
                        }
                        min = Vector3.Min(min, position);
                        max = Vector3.Max(max, position);
                    }
                }
            }
            if (float.IsFinite(min.X))
            {
                WriteBounds(inHeader, min, max);
            }
        }

        private static void WriteBounds(Span<byte> inHeader, Vector3 inMin, Vector3 inMax)
        {
            WriteUInt(inHeader, BitConverter.SingleToUInt32Bits(inMin.X));
            WriteUInt(inHeader[4..], BitConverter.SingleToUInt32Bits(inMin.Y));
            WriteUInt(inHeader[8..], BitConverter.SingleToUInt32Bits(inMin.Z));
            WriteUInt(inHeader[16..], BitConverter.SingleToUInt32Bits(inMax.X));
            WriteUInt(inHeader[20..], BitConverter.SingleToUInt32Bits(inMax.Y));
            WriteUInt(inHeader[24..], BitConverter.SingleToUInt32Bits(inMax.Z));
        }

        #endregion

        #region Geometry buffers

        internal sealed record GeometryReplacement(byte[] Resource, byte[] Metadata, IReadOnlyDictionary<Guid, byte[]> Chunks);

        private GeometryReplacement ReplaceGeometry(IReadOnlyList<MeshGeometry> inLods, MeshSkeleton? inSkeleton, CancellationToken inToken)
        {
            if (inLods.Count != m_lods.Length)
            {
                throw new InvalidDataException($"The replacement needs all {m_lods.Length} MeshSet LODs.");
            }

            byte[] metadata = (byte[])m_metadata.Clone();
            int oldInlineSize = (int)ReadUInt(metadata.AsSpan(4));
            bool isComposite = CanImportComposite;
            MeshMetadata? relocatable = inSkeleton is not null || isComposite ? new MeshMetadata(m_resource, metadata) : null;
            int headerSize = oldInlineSize == 0 ? m_resource.Length : (int)ReadUInt(metadata);
            byte[] header = relocatable?.Header ?? m_resource.AsSpan(0, headerSize).ToArray();
            if (isComposite)
            {
                relocatable!.WriteCompositeRoot(inLods, inToken);
            }
            else
            {
                relocatable?.WriteNeighborvilleCullBoxes(inLods, inToken);
            }
            WriteMeshBounds(header, inLods);
            Dictionary<Guid, byte[]> chunks = new();
            using (MemoryStream inlineData = new())
            {
                for (int index = 0; index < m_lods.Length; index++)
                {
                    inToken.ThrowIfCancellationRequested();
                    Lod lod = m_lods[index];
                    int lodOffset = checked((int)ReadLong(header.AsSpan(32 + index * sizeof(long))));
                    Span<byte> lodHeader = header.AsSpan(lodOffset);
                    MeshGeometry geometry = inSkeleton is not null && lod.IsSkinned
                        ? BuildNeighborvilleSkinPalette(lodHeader, inLods[index], inSkeleton, inToken)
                        : inLods[index];
                    byte[] payload = WriteLod(lodHeader, header, lod, geometry, inSkeleton is null ? null : relocatable, inToken);
                    if (isComposite)
                    {
                        relocatable!.WriteCompositeLod(lodOffset, lod, geometry, inToken);
                    }
                    else if (inSkeleton is not null)
                    {
                        relocatable!.WriteSkinLod(lodOffset, lod);
                    }
                    if (lod.Chunk == Guid.Empty)
                    {
                        WriteUInt(lodHeader[c_inlineOffset..], (uint)inlineData.Length);
                        inlineData.Write(payload);
                    }
                    else if (!chunks.TryAdd(lod.Chunk, payload) && !payload.AsSpan().SequenceEqual(chunks[lod.Chunk]))
                    {
                        throw new InvalidDataException($"LODs sharing CHUNK {lod.Chunk} require identical geometry buffers.");
                    }
                }
                inToken.ThrowIfCancellationRequested();
                if (relocatable is not null)
                {
                    return new GeometryReplacement(relocatable.Finish(metadata, inlineData.GetBuffer().AsSpan(0, (int)inlineData.Length)), metadata, chunks);
                }
                if (oldInlineSize == 0)
                {
                    return new GeometryReplacement(header, metadata, chunks);
                }

                ReadOnlySpan<byte> relocations = m_resource.AsSpan(headerSize + oldInlineSize);
                byte[] resource = new byte[checked(header.Length + (int)inlineData.Length + relocations.Length)];
                header.CopyTo(resource.AsSpan());
                inlineData.GetBuffer().AsSpan(0, (int)inlineData.Length).CopyTo(resource.AsSpan(header.Length));
                relocations.CopyTo(resource.AsSpan(header.Length + (int)inlineData.Length));
                WriteUInt(metadata.AsSpan(4), (uint)inlineData.Length);
                return new GeometryReplacement(resource, metadata, chunks);
            }
        }

        private static int AlignGeometry(long inLength) => checked((int)((inLength + 15) & ~15L));

        private static void WriteUInt(Span<byte> inTarget, uint inValue) => BinaryPrimitives.WriteUInt32LittleEndian(inTarget, inValue);

        private static void SetSectionCounts(Span<byte> inHeader, int inVertexCount, int inIndexCount, long inVertexOffset, long inStartIndex)
        {
            WriteUInt(inHeader, (uint)(inIndexCount / 3));
            WriteUInt(inHeader[4..], checked((uint)inStartIndex));
            WriteUInt(inHeader[8..], checked((uint)inVertexOffset));
            WriteUInt(inHeader[12..], (uint)inVertexCount);
        }

        private byte[] WriteLod(Span<byte> inLodHeader, byte[] inHeader, Lod inLod, MeshGeometry inGeometry, MeshMetadata? inSkin,
            CancellationToken inToken)
        {
            Dictionary<int, MeshGeometry.Section> sections = new();
            foreach (MeshGeometry.Section section in inGeometry.Sections)
            {
                if (section.Index < 0 || section.Index >= inLod.Categories.Length || !sections.TryAdd(section.Index, section))
                {
                    throw new InvalidDataException($"Invalid or repeated MeshSet section index {section.Index}.");
                }
            }

            int countOffset = c_sectionCountOffset;
            int indexWidth = sections.Values.Any(section => section.Positions.Length > ushort.MaxValue) ? sizeof(uint) : sizeof(ushort);
            using (MemoryStream vertices = new())
            using (MemoryStream indices = new())
            using (BinaryWriter indexWriter = new(indices))
            {
                for (int index = 0; index < inLod.Categories.Length; index++)
                {
                    inToken.ThrowIfCancellationRequested();
                    int sectionOffset = checked((int)inLod.SectionOffset + index * c_sectionSize);
                    Span<byte> source = inHeader.AsSpan(sectionOffset, c_sectionSize);
                    if (!sections.TryGetValue(index, out MeshGeometry.Section? section) || section.Indices.Length == 0)
                    {
                        SetSectionCounts(source[countOffset..], 0, 0, 0, 0);
                        inSkin?.WritePalette(sectionOffset + c_sectionPaletteCountOffset, []);
                        continue;
                    }
                    if (source[countOffset + 17] != 3 || section.Indices.Length % 3 != 0)
                    {
                        throw new InvalidDataException("Replacement sections require triangle lists.");
                    }

                    ReadOnlySpan<byte> packed = section.PreservedVertices.Span;
                    int vertexCount = section.Positions.Length;
                    int[] triangles = section.Indices;
                    if (packed.IsEmpty)
                    {
                        bool isSingleBone = source[countOffset + 18] == 1;
                        byte[] written = WriteVertices(source[c_declarationOffset..], section, c_maxVertexStreams, isSingleBone, inToken);
                        if ((section.Categories & c_auxiliaryPasses) != 0 && (section.Categories & c_colorPasses) == 0)
                        {
                            (written, triangles, vertexCount) = WeldPass(source[c_declarationOffset..], c_maxVertexStreams, written, triangles, vertexCount, inToken);
                        }
                        packed = written;
                        inSkin?.WritePalette(sectionOffset + c_sectionPaletteCountOffset, section.Skin?.BonePalette ?? []);
                    }
                    SetSectionCounts(source[countOffset..], vertexCount, triangles.Length,
                        vertices.Length, indices.Length / indexWidth);
                    vertices.Write(packed);
                    for (int position = 0; position < triangles.Length; position++)
                    {
                        if ((position & 4095) == 0)
                        {
                            inToken.ThrowIfCancellationRequested();
                        }
                        int vertex = triangles[position];
                        if ((uint)vertex >= (uint)vertexCount)
                        {
                            throw new InvalidDataException("A replacement section index exceeds its vertex count.");
                        }
                        if (indexWidth == sizeof(uint))
                        {
                            indexWriter.Write((uint)vertex);
                        }
                        else
                        {
                            indexWriter.Write((ushort)vertex);
                        }
                    }
                    if ((indices.Length & 3) != 0)
                    {
                        indexWriter.Write((ushort)0);
                    }
                }
                if (indices.Length == 0)
                {
                    throw new InvalidDataException("Each replacement LOD must contain triangles.");
                }

                int paddedVertices = AlignGeometry(vertices.Length);
                int paddedIndices = AlignGeometry(indices.Length);
                byte[] payload = new byte[checked(paddedVertices + paddedIndices)];
                vertices.GetBuffer().AsSpan(0, (int)vertices.Length).CopyTo(payload);
                indices.GetBuffer().AsSpan(0, (int)indices.Length).CopyTo(payload.AsSpan(paddedVertices));
                WriteUInt(inLodHeader[c_indexFormatOffset..], indexWidth == sizeof(ushort) ? 33u : 46u);
                WriteUInt(inLodHeader[(c_indexFormatOffset + 4)..], (uint)indices.Length);
                WriteUInt(inLodHeader[(c_indexFormatOffset + 8)..], (uint)paddedVertices);
                return payload;
            }
        }

        private static byte[] WriteVertices(ReadOnlySpan<byte> inDeclaration, MeshGeometry.Section inSection, int inMaxStreams,
            bool inIsSingleBone, CancellationToken inToken)
        {
            ValidateDeclaration(inDeclaration, inMaxStreams);
            int counts = 64 + inMaxStreams * 2;
            int vertexCount = inSection.Positions.Length;
            int streamCount = inDeclaration[counts + 1];
            Span<int> offsets = stackalloc int[streamCount];
            int length = 0;
            for (int stream = 0; stream < streamCount; stream++)
            {
                offsets[stream] = length;
                length = checked(length + inDeclaration[64 + stream * 2] * vertexCount);
            }

            byte[] data = new byte[length];
            bool hasPosition = false;
            bool hasPartIndices = false;
            for (int element = 0; element < inDeclaration[counts] * 4; element += 4)
            {
                inToken.ThrowIfCancellationRequested();
                byte usage = inDeclaration[element];
                if (usage == 0)
                {
                    continue;
                }
                VertexElementFormat format = (VertexElementFormat)inDeclaration[element + 1];
                int field = inDeclaration[element + 2];
                int stream = inDeclaration[element + 3];
                if (stream >= streamCount || inDeclaration[65 + stream * 2] != 0)
                {
                    throw new InvalidDataException("The replacement requires per-vertex streams.");
                }
                int stride = inDeclaration[64 + stream * 2];
                int width = GetWritableWidth(usage, format);
                hasPosition |= usage == c_position;
                hasPartIndices |= usage == c_boneIndices;
                if (field + width > stride)
                {
                    throw new InvalidDataException("A MeshSet element does not fit its vertex stride.");
                }
                for (int vertex = 0; vertex < vertexCount; vertex++)
                {
                    if ((vertex & 4095) == 0)
                    {
                        inToken.ThrowIfCancellationRequested();
                    }
                    Span<byte> target = data.AsSpan(offsets[stream] + field + stride * vertex, width);
                    if (usage is >= c_boneIndices and <= c_boneWeights2)
                    {
                        if (inSection.CompositePartIndices is { } parts)
                        {
                            WriteCompositeVertexPart(target, usage, parts[vertex]);
                        }
                        else
                        {
                            WriteBoneElement(target, inSection, usage, vertex, inIsSingleBone);
                        }
                    }
                    else if (usage == c_radiosityTexCoord)
                    {
                        WriteRadiosityCoordinate(target, inSection, vertex);
                    }
                    else
                    {
                        WriteVertexValue(target, format, ReadVertexValue(inSection, usage, format, vertex));
                    }
                }
            }
            if (!hasPosition)
            {
                throw new InvalidDataException("A replacement MeshSet section has no position element.");
            }
            if (!hasPartIndices && inSection.CompositePartIndices?.Any(part => part != 0) == true)
            {
                throw new InvalidDataException("The section cannot store a nonzero composite part index.");
            }
            return data;
        }

        private static void WriteRadiosityCoordinate(Span<byte> outTarget, MeshGeometry.Section inSection, int inVertex)
        {
            // initialize newly generated auxiliary passes the same way as the Enlighten cook
            if ((inSection.Categories & c_colorPasses) == 0)
            {
                outTarget.Clear();
                return;
            }
            if (inSection.RadiosityCoordinates is not { } coordinates || coordinates.Length != inSection.Positions.Length)
            {
                throw new InvalidDataException("The replacement requires baked radiosity for every vertex. Retain the RadiosityTexCoord and RadiosityChartId FBX layers.");
            }
            MeshGeometry.RadiosityCoordinate coordinate = coordinates[inVertex];
            if (!float.IsFinite(coordinate.UV.X) || !float.IsFinite(coordinate.UV.Y))
            {
                throw new InvalidDataException("The replacement has a non-finite radiosity texture coordinate.");
            }
            BinaryPrimitives.WriteSingleLittleEndian(outTarget, coordinate.UV.X);
            BinaryPrimitives.WriteSingleLittleEndian(outTarget[4..], coordinate.UV.Y);
            WriteUInt(outTarget[8..], coordinate.ChartId);
        }

        private static int GetWritableWidth(byte inUsage, VertexElementFormat inFormat)
        {
            int width = inUsage switch
            {
                c_boneIndices or c_boneIndices2 => BoneIndexWidth(inFormat),
                c_boneWeights or c_boneWeights2 => IsByteVertexFormat(inFormat) ? 4 : 0,
                c_position or c_normal or c_tangent or c_bitangent => inFormat switch
                {
                    VertexElementFormat.Float3 => 12, VertexElementFormat.Float4 => 16, VertexElementFormat.Half3 => 6, VertexElementFormat.Half4 => 8, _ => 0
                },
                c_radiosityTexCoord when inFormat == VertexElementFormat.Float3 => 12,
                c_bitangentSign => inFormat switch
                {
                    VertexElementFormat.Float => 4, VertexElementFormat.Half => 2, VertexElementFormat.Float4 => 16, VertexElementFormat.Half4 => 8, _ => 0
                },
                >= c_color0 and <= c_color1 => inFormat switch
                {
                    VertexElementFormat.Byte4 or VertexElementFormat.Byte4N or VertexElementFormat.UByte4 or VertexElementFormat.UByte4N => 4,
                    VertexElementFormat.Half4 => 8, VertexElementFormat.Float4 => 16, _ => 0
                },
                >= c_texCoord0 and <= c_texCoord7 => inFormat switch
                {
                    VertexElementFormat.Half2 => 4, VertexElementFormat.Float2 => 8, _ => 0
                },
                _ => 0
            };
            return width != 0 ? width : throw new NotSupportedException($"Writing MeshSet element {(VertexElementUsage)inUsage} as {inFormat} is unsupported.");
        }

        private static Vector4 ReadVertexValue(MeshGeometry.Section inSection, byte inUsage, VertexElementFormat inFormat, int inVertex)
        {
            return inUsage switch
            {
                c_position => new Vector4(inSection.Positions[inVertex], 1),
                c_normal => new Vector4(ReadChannel(inSection.Normals, inSection.Positions.Length, inVertex, "normal"), 1),
                c_tangent => new Vector4(ReadChannel(inSection.Tangents, inSection.Positions.Length, inVertex, "tangent"), 0),
                c_bitangent => new Vector4(ReadChannel(inSection.Bitangents, inSection.Positions.Length, inVertex, "bitangent"), 0),
                c_bitangentSign => ReadBitangentSign(inSection, inFormat, inVertex),
                >= c_texCoord0 and <= c_texCoord7 => new Vector4(
                    inSection.TextureCoordinates.TryGetValue(inUsage - c_texCoord0, out Vector2[]? uv)
                        ? ReadChannel(uv, inSection.Positions.Length, inVertex, $"UV {inUsage - c_texCoord0}") : Vector2.Zero, 0, 0),
                _ => inSection.VertexColors.TryGetValue(inUsage - c_color0, out Vector4[]? colors)
                    ? ReadChannel(colors, inSection.Positions.Length, inVertex, $"color {inUsage - c_color0}") : Vector4.Zero
            };
        }

        private static T ReadChannel<T>(T[]? inValues, int inVertexCount, int inVertex, string inName) =>
            inValues?.Length == inVertexCount ? inValues[inVertex]
            : throw new InvalidDataException($"The replacement requires the {inName} channel for every vertex.");

        private static Vector4 ReadBitangentSign(MeshGeometry.Section inSection, VertexElementFormat inFormat, int inVertex)
        {
            int count = inSection.Positions.Length;
            Vector3 normal = ReadChannel(inSection.Normals, count, inVertex, "normal");
            Vector3 tangent = ReadChannel(inSection.Tangents, count, inVertex, "tangent");
            Vector3 bitangent = ReadChannel(inSection.Bitangents, count, inVertex, "bitangent");
            float handedness = Vector3.Dot(Vector3.Cross(normal, tangent), bitangent);
            if (!float.IsFinite(handedness))
            {
                throw new InvalidDataException("A replacement tangent basis is non-finite.");
            }
            float sign = MathF.Sign(handedness);
            // Neighborville negates the packed tangent in its vertex shader before reconstructing the bitangent.
            return inFormat is VertexElementFormat.Float or VertexElementFormat.Half
                ? new Vector4(sign, 0, 0, 0)
                : new Vector4(-tangent, sign);
        }

        private static void WriteVertexValue(Span<byte> inTarget, VertexElementFormat inFormat, Vector4 inValue)
        {
            if (IsByteVertexFormat(inFormat))
            {
                for (int component = 0; component < 4; component++)
                {
                    float value = inValue[component];
                    if (!float.IsFinite(value))
                    {
                        throw new InvalidDataException("A replacement vertex color is non-finite.");
                    }
                    inTarget[component] = (byte)MathF.Round(Math.Clamp(value, 0, 1) * byte.MaxValue);
                }
                return;
            }

            bool isHalf = inFormat is >= VertexElementFormat.Half and <= VertexElementFormat.Half4;
            int width = isHalf ? sizeof(ushort) : sizeof(float);
            for (int component = 0; component < inTarget.Length / width; component++)
            {
                float value = inValue[component];
                if (!float.IsFinite(value) || (isHalf && !Half.IsFinite((Half)value)))
                {
                    throw new InvalidDataException("A replacement vertex component exceeds its declared format.");
                }
                Span<byte> target = inTarget[(component * width)..];
                if (isHalf)
                {
                    BinaryPrimitives.WriteHalfLittleEndian(target, (Half)value);
                }
                else
                {
                    BinaryPrimitives.WriteSingleLittleEndian(target, value);
                }
            }
        }

        #endregion

        #region Skin indices and composite parts

        private static bool IsByteVertexFormat(VertexElementFormat inFormat) =>
            inFormat is VertexElementFormat.Byte4 or VertexElementFormat.Byte4N or VertexElementFormat.UByte4 or VertexElementFormat.UByte4N;

        private static int BoneIndexWidth(VertexElementFormat inFormat) => IsByteVertexFormat(inFormat) ? 4 : inFormat == VertexElementFormat.UShort4 ? 8 : 0;

        private MeshGeometry BuildNeighborvilleSkinPalette(ReadOnlySpan<byte> inLodHeader, MeshGeometry inLod, MeshSkeleton inSkeleton,
            CancellationToken inToken)
        {
            const int c_totalBones = 148;
            const int c_lodBoneCount = 152;
            const int c_lodBones = 156;
            int meshBoneCount = BinaryPrimitives.ReadUInt16LittleEndian(m_resource.AsSpan(c_totalBones));
            int boneCount = Math.Min(inSkeleton.Bones.Count, meshBoneCount);
            int originalCount = checked((int)ReadUInt(inLodHeader[c_lodBoneCount..]));
            ReadOnlySpan<byte> originalBones = ReadRange(m_resource, ReadLong(inLodHeader[c_lodBones..]), (long)originalCount * sizeof(uint));
            for (int index = 0; index < originalCount; index++)
            {
                uint bone = ReadUInt(originalBones[(index * sizeof(uint))..]);
                if (bone < 0x8000)
                {
                    boneCount = Math.Max(boneCount, (int)bone + 1);
                }
            }
            ushort[] identity = Enumerable.Range(0, boneCount).Select(index => (ushort)index).ToArray();
            MeshGeometry.Section[] sections = new MeshGeometry.Section[inLod.Sections.Count];
            for (int sectionIndex = 0; sectionIndex < sections.Length; sectionIndex++)
            {
                MeshGeometry.Section section = inLod.Sections[sectionIndex];
                sections[sectionIndex] = section;
                if (section.Skin is not { } skin || !section.PreservedVertices.IsEmpty)
                {
                    continue;
                }
                int firstProcedural = Array.FindIndex(skin.BonePalette, bone => (bone & 0x8000) != 0);
                ushort[] palette = firstProcedural < 0 ? identity : [.. identity, .. skin.BonePalette.AsSpan(firstProcedural)];
                MeshGeometry.BoneInfluence[] influences = new MeshGeometry.BoneInfluence[skin.Influences.Length];
                for (int index = 0; index < influences.Length; index++)
                {
                    if ((index & 4095) == 0)
                    {
                        inToken.ThrowIfCancellationRequested();
                    }
                    MeshGeometry.BoneInfluence influence = skin.Influences[index];
                    if (influence.Weight == 0)
                    {
                        continue;
                    }
                    ushort bone = skin.BonePalette[influence.PaletteIndex];
                    if ((bone & 0x8000) == 0 && bone >= boneCount)
                    {
                        throw new InvalidDataException($"Section '{section.Name}' references bone {bone} outside the MeshSet skeleton.");
                    }
                    // Neighborville stores regular indices in skeleton order and procedural indices as tagged values.
                    ushort indexInPalette = (bone & 0x8000) == 0 ? bone
                        : checked((ushort)(boneCount + influence.PaletteIndex - firstProcedural));
                    influences[index] = influence with { PaletteIndex = indexInPalette };
                }
                sections[sectionIndex] = section with { Skin = new MeshGeometry.SkinBinding(palette, influences, skin.SlotsPerVertex) };
            }
            return new MeshGeometry(sections) { PartTransforms = inLod.PartTransforms };
        }

        private static void WriteBoneElement(Span<byte> inTarget, MeshGeometry.Section inSection, byte inUsage, int inVertex,
            bool inIsSingleBone)
        {
            if (inSection.Skin is not { } skin || skin.Influences.Length != inSection.Positions.Length * (long)skin.SlotsPerVertex)
            {
                throw new InvalidDataException("The replacement requires skin influences for every vertex.");
            }
            int startSlot = inUsage is c_boneIndices2 or c_boneWeights2 ? 4 : 0;
            if (skin.SlotsPerVertex < startSlot + 4)
            {
                throw new InvalidDataException("The skin influence slots do not match the target vertex declaration.");
            }
            int vertexStart = inVertex * skin.SlotsPerVertex;
            ReadOnlySpan<MeshGeometry.BoneInfluence> influences = skin.Influences.AsSpan(vertexStart + startSlot, 4);
            for (int slot = 0; slot < influences.Length; slot++)
            {
                MeshGeometry.BoneInfluence influence = influences[slot];
                if (inUsage is c_boneWeights or c_boneWeights2)
                {
                    inTarget[slot] = influence.Weight;
                }
                else
                {
                    // single-bone sections repeat the joint from the last primary slot in every index slot
                    if (inIsSingleBone)
                    {
                        influence = skin.Influences[vertexStart + 3];
                    }
                    ushort index = influence.PaletteIndex;
                    if (influence.Weight != 0 && (skin.BonePalette[index] & 0x8000) != 0)
                    {
                        index = skin.BonePalette[index];
                    }
                    if (inTarget.Length == 8)
                    {
                        BinaryPrimitives.WriteUInt16LittleEndian(inTarget[(slot * sizeof(ushort))..], index);
                    }
                    else
                    {
                        inTarget[slot] = checked((byte)index);
                    }
                }
            }
        }

        private const int c_maxCompositeParts = 192;

        private static void WriteCompositeVertexPart(Span<byte> outTarget, byte inUsage, int inPart)
        {
            if (inUsage is c_boneWeights or c_boneWeights2)
            {
                outTarget.Clear();
                if (inUsage == c_boneWeights)
                {
                    outTarget[3] = byte.MaxValue;
                }
            }
            else if (outTarget.Length == 8)
            {
                for (int offset = 0; offset < outTarget.Length; offset += sizeof(ushort))
                {
                    BinaryPrimitives.WriteUInt16LittleEndian(outTarget[offset..], checked((ushort)inPart));
                }
            }
            else
            {
                outTarget.Fill(checked((byte)inPart));
            }
        }

        #endregion

        private sealed class MeshMetadata
        {
            internal byte[] Header { get; }

            private const int c_lodBoneCount = 152;
            private const int c_lodBones = 156;
            private readonly List<uint> m_relocations;
            private readonly ReadOnlyMemory<byte> m_suffix;
            private readonly List<byte> m_boneData = new();

            internal MeshMetadata(byte[] inResource, ReadOnlySpan<byte> inMetadata)
            {
                int headerSize = checked((int)ReadUInt(inMetadata));
                int inlineSize = checked((int)ReadUInt(inMetadata[4..]));
                int relocationSize = checked((int)ReadUInt(inMetadata[8..]));
                if (headerSize == 0 || relocationSize % sizeof(uint) != 0 || (long)headerSize + inlineSize + relocationSize > inResource.Length)
                {
                    throw new InvalidDataException("The MeshSet has an invalid relocation table.");
                }
                Header = inResource.AsSpan(0, headerSize).ToArray();
                ReadOnlySpan<byte> table = inResource.AsSpan(headerSize + inlineSize, relocationSize);
                m_relocations = new(relocationSize / sizeof(uint));
                for (int offset = 0; offset < table.Length; offset += sizeof(uint))
                {
                    uint field = ReadUInt(table[offset..]);
                    if (field > Header.Length - sizeof(long))
                    {
                        throw new InvalidDataException("A MeshSet relocation refers outside its resource header.");
                    }
                    m_relocations.Add(field);
                }
                m_suffix = inResource.AsMemory(headerSize + inlineSize + relocationSize);
            }

            internal void WritePalette(int inCountOffset, ReadOnlySpan<ushort> inPalette)
            {
                byte[] bytes = new byte[inPalette.Length * sizeof(ushort)];
                for (int index = 0; index < inPalette.Length; index++)
                {
                    BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(index * sizeof(ushort)), inPalette[index]);
                }
                Span<byte> count = Header.AsSpan(inCountOffset);
                WriteTable(inCountOffset + sizeof(uint), checked((int)ReadUInt(count) * sizeof(ushort)), bytes, sizeof(ushort));
                WriteUInt(count, (uint)inPalette.Length);
            }

            internal void WriteSkinLod(int inLodOffset, Lod inOriginal)
            {
                // The shipped LOD table is the sorted union of its subset palettes, including procedural tags.
                SortedSet<ushort> bones = new();
                ReadOnlySpan<byte> addedTables = CollectionsMarshal.AsSpan(m_boneData);
                for (int section = 0; section < inOriginal.Categories.Length; section++)
                {
                    int offset = checked((int)inOriginal.SectionOffset + section * c_sectionSize + c_sectionPaletteCountOffset);
                    uint count = ReadUInt(Header.AsSpan(offset));
                    if (count == 0)
                    {
                        continue;
                    }
                    long pointer = ReadLong(Header.AsSpan(offset + sizeof(uint)));
                    long size = (long)count * sizeof(ushort);
                    ReadOnlySpan<byte> palette = pointer < Header.Length
                        ? ReadRange(Header, pointer, size)
                        : ReadRange(addedTables, pointer - Header.Length, size);
                    for (int index = 0; index < palette.Length; index += sizeof(ushort))
                    {
                        bones.Add(BinaryPrimitives.ReadUInt16LittleEndian(palette[index..]));
                    }
                }

                int previousSize = checked((int)ReadUInt(Header.AsSpan(inLodOffset + c_lodBoneCount)) * sizeof(uint));
                byte[] bytes = new byte[bones.Count * sizeof(uint)];
                int boneOffset = 0;
                foreach (ushort bone in bones)
                {
                    WriteUInt(bytes.AsSpan(boneOffset), bone);
                    boneOffset += sizeof(uint);
                }
                WriteTable(inLodOffset + c_lodBones, previousSize, bytes, sizeof(uint));
                WriteUInt(Header.AsSpan(inLodOffset + c_lodBoneCount), (uint)bones.Count);
            }

            internal void WriteNeighborvilleCullBoxes(IReadOnlyList<MeshGeometry> inLods, CancellationToken inToken)
            {
                const int c_cullBoxCount = 150;
                const int c_cullBoneIndices = 152;
                const int c_cullBounds = 160;
                const int c_boundsSize = 32;
                int previousCount = BinaryPrimitives.ReadUInt16LittleEndian(Header.AsSpan(c_cullBoxCount));
                if (previousCount == 0)
                {
                    return;
                }

                int totalBones = BinaryPrimitives.ReadUInt16LittleEndian(Header.AsSpan(c_cullBoxCount - sizeof(ushort)));
                SortedDictionary<ushort, (Vector3 Min, Vector3 Max)> bounds = new();
                foreach (MeshGeometry lod in inLods)
                {
                    foreach (MeshGeometry.Section section in lod.Sections)
                    {
                        if (section.Skin is not { } skin)
                        {
                            continue;
                        }
                        for (int vertex = 0; vertex < section.Positions.Length; vertex++)
                        {
                            if ((vertex & 4095) == 0)
                            {
                                inToken.ThrowIfCancellationRequested();
                            }
                            Vector3 position = section.Positions[vertex];
                            foreach (MeshGeometry.BoneInfluence influence in skin.Influences.AsSpan(vertex * skin.SlotsPerVertex, skin.SlotsPerVertex))
                            {
                                if (influence.Weight == 0)
                                {
                                    continue;
                                }
                                ushort bone = skin.BonePalette[influence.PaletteIndex];
                                if ((bone & 0x8000) != 0)
                                {
                                    continue;
                                }
                                if (bone >= totalBones)
                                {
                                    throw new InvalidDataException("An imported bone falls outside the Battle for Neighborville MeshSet skeleton.");
                                }
                                bounds[bone] = bounds.TryGetValue(bone, out var box)
                                    ? (Vector3.Min(box.Min, position), Vector3.Max(box.Max, position))
                                    : (position, position);
                            }
                        }
                    }
                }

                if (bounds.Count == 0)
                {
                    throw new InvalidDataException("The imported MeshSet contains no weighted vertices for its culling bounds.");
                }
                byte[] indices = new byte[bounds.Count * sizeof(ushort)];
                byte[] boxes = new byte[bounds.Count * c_boundsSize];
                int index = 0;
                foreach ((ushort bone, (Vector3 min, Vector3 max)) in bounds)
                {
                    BinaryPrimitives.WriteUInt16LittleEndian(indices.AsSpan(index * sizeof(ushort)), bone);
                    WriteBounds(boxes.AsSpan(index * c_boundsSize), min, max);
                    index++;
                }
                WriteTable(c_cullBoneIndices, previousCount * sizeof(ushort), indices, sizeof(ushort));
                WriteTable(c_cullBounds, previousCount * c_boundsSize, boxes, 16);
                BinaryPrimitives.WriteUInt16LittleEndian(Header.AsSpan(c_cullBoxCount), checked((ushort)bounds.Count));
            }

            internal byte[] Finish(Span<byte> ioMetadata, ReadOnlySpan<byte> inInlineData)
            {
                int headerSize = AlignGeometry(checked(Header.Length + m_boneData.Count));
                int relocationSize = checked(m_relocations.Count * sizeof(uint));
                byte[] resource = new byte[checked(headerSize + inInlineData.Length + relocationSize + m_suffix.Length)];
                Header.CopyTo(resource, 0);
                m_boneData.CopyTo(resource, Header.Length);
                inInlineData.CopyTo(resource.AsSpan(headerSize));
                int start = headerSize + inInlineData.Length;
                for (int index = 0; index < m_relocations.Count; index++)
                {
                    WriteUInt(resource.AsSpan(start + index * sizeof(uint)), m_relocations[index]);
                }
                m_suffix.Span.CopyTo(resource.AsSpan(start + relocationSize));
                WriteUInt(ioMetadata, (uint)headerSize);
                WriteUInt(ioMetadata[4..], (uint)inInlineData.Length);
                WriteUInt(ioMetadata[8..], (uint)relocationSize);
                return resource;
            }

            private void WriteTable(int inFieldOffset, int inPreviousSize, ReadOnlySpan<byte> inData, int inAlignment)
            {
                Span<byte> field = Header.AsSpan(inFieldOffset, sizeof(long));
                if (inData.IsEmpty)
                {
                    field.Clear();
                    m_relocations.Remove((uint)inFieldOffset);
                    return;
                }

                long offset = ReadLong(field);
                if (offset <= 0 || offset > Header.Length - inPreviousSize || inPreviousSize != inData.Length
                    || !Header.AsSpan((int)offset, inPreviousSize).SequenceEqual(inData))
                {
                    while ((Header.Length + m_boneData.Count) % inAlignment != 0)
                    {
                        m_boneData.Add(0);
                    }
                    offset = checked(Header.Length + m_boneData.Count);
                    foreach (byte value in inData)
                    {
                        m_boneData.Add(value);
                    }
                    BinaryPrimitives.WriteInt64LittleEndian(field, offset);
                }
                if (!m_relocations.Contains((uint)inFieldOffset))
                {
                    m_relocations.Add((uint)inFieldOffset);
                }
            }

            #region Composite part tables

            private const int c_compositePartCount = 148;
            private const int c_compositeTransforms = 152;
            private const int c_compositeBounds = 160;
            private const int c_compositeLodMasks = 152;
            private const int c_compositeBoundsSize = 32;
            private const int c_compositeMaskSize = c_maxCompositeParts / 8;

            internal void WriteCompositeRoot(IReadOnlyList<MeshGeometry> inLods, CancellationToken inToken)
            {
                int partCount = BinaryPrimitives.ReadUInt16LittleEndian(Header.AsSpan(c_compositePartCount));
                WriteCompositeParts(inLods, partCount, c_compositeTransforms, c_compositeBounds, inToken);
            }

            private void WriteCompositeParts(IReadOnlyList<MeshGeometry> inLods, int inPartCount,
                int inTransformField, int inBoundsField, CancellationToken inToken)
            {
                IReadOnlyList<Matrix4x4> transforms = inLods[0].PartTransforms;
                int partCount = inPartCount;
                if (transforms.Count != partCount || transforms.Count is < 1 or > c_maxCompositeParts)
                {
                    throw new InvalidDataException("The composite mesh has an invalid number of parts.");
                }

                Vector3[] minima = new Vector3[partCount];
                Vector3[] maxima = new Vector3[partCount];
                Array.Fill(minima, new Vector3(float.PositiveInfinity));
                Array.Fill(maxima, new Vector3(float.NegativeInfinity));
                foreach (MeshGeometry lod in inLods)
                {
                    foreach (MeshGeometry.Section section in lod.Sections)
                    {
                        if (section.CompositePartIndices is not { } parts || parts.Length != section.Positions.Length)
                        {
                            throw new InvalidDataException("A composite section is missing part assignments.");
                        }
                        for (int vertex = 0; vertex < parts.Length; vertex++)
                        {
                            if ((vertex & 4095) == 0)
                            {
                                inToken.ThrowIfCancellationRequested();
                            }
                            int part = parts[vertex];
                            if ((uint)part >= (uint)partCount)
                            {
                                throw new InvalidDataException("A vertex references an unavailable composite part.");
                            }
                            Vector3 position = section.Positions[vertex];
                            minima[part] = Vector3.Min(minima[part], position);
                            maxima[part] = Vector3.Max(maxima[part], position);
                        }
                    }
                }

                byte[] boxes = new byte[partCount * c_compositeBoundsSize];
                bool hasTransforms = transforms.Any(transform => !transform.IsIdentity);
                byte[] transformBytes = hasTransforms ? new byte[partCount * c_partTransformSize] : [];
                for (int part = 0; part < partCount; part++)
                {
                    if (float.IsFinite(minima[part].X))
                    {
                        WriteBounds(boxes.AsSpan(part * c_compositeBoundsSize), minima[part], maxima[part]);
                    }
                    Matrix4x4 transform = transforms[part];
                    if (hasTransforms)
                    {
                        Span<byte> value = transformBytes.AsSpan(part * c_partTransformSize, c_partTransformSize);
                        WriteTransformRow(value, transform.M11, transform.M12, transform.M13);
                        WriteTransformRow(value[16..], transform.M21, transform.M22, transform.M23);
                        WriteTransformRow(value[32..], transform.M31, transform.M32, transform.M33);
                        WriteTransformRow(value[48..], transform.M41, transform.M42, transform.M43);
                    }
                }
                WriteTable(inTransformField, partCount * c_partTransformSize, transformBytes, 16);
                WriteTable(inBoundsField, boxes.Length, boxes, 16);
            }

            internal void WriteCompositeLod(int inLodOffset, Lod inOriginal, MeshGeometry inGeometry, CancellationToken inToken)
            {
                int maskField = inLodOffset + c_compositeLodMasks;
                int sectionSize = c_sectionSize;
                int sectionCount = inOriginal.Categories.Length;
                byte[] masks = new byte[sectionCount * c_compositeMaskSize];
                Dictionary<int, MeshGeometry.Section> sections = inGeometry.Sections.ToDictionary(section => section.Index);
                for (int index = 0; index < sectionCount; index++)
                {
                    sections.TryGetValue(index, out MeshGeometry.Section? section);
                    bool shouldPreserve = section is not null && !section.PreservedVertices.IsEmpty;
                    if (shouldPreserve && ReadLong(Header.AsSpan(maskField)) is > 0 and <= int.MaxValue)
                    {
                        int originalMask = checked((int)ReadLong(Header.AsSpan(maskField)));
                        ReadRange(Header, (long)originalMask + index * c_compositeMaskSize, c_compositeMaskSize)
                            .CopyTo(masks.AsSpan(index * c_compositeMaskSize));
                        continue;
                    }

                    ushort[] parts = section?.CompositePartIndices is { } partIndices
                        ? partIndices.Distinct().Order().Select(part => checked((ushort)part)).ToArray() : [];
                    foreach (ushort part in parts)
                    {
                        masks[index * c_compositeMaskSize + part / 8] |= (byte)(1 << (part % 8));
                    }
                    int countOffset = checked((int)inOriginal.SectionOffset + index * sectionSize + c_sectionPaletteCountOffset);
                    if (!shouldPreserve)
                    {
                        WritePalette(countOffset, parts);
                    }
                }
                WriteTable(maskField, masks.Length, masks, 16);
            }

            private static void WriteTransformRow(Span<byte> outTarget, float inX, float inY, float inZ)
            {
                if (!float.IsFinite(inX) || !float.IsFinite(inY) || !float.IsFinite(inZ))
                {
                    throw new InvalidDataException("A composite part has a non-finite transform.");
                }
                BinaryPrimitives.WriteSingleLittleEndian(outTarget, inX);
                BinaryPrimitives.WriteSingleLittleEndian(outTarget[4..], inY);
                BinaryPrimitives.WriteSingleLittleEndian(outTarget[8..], inZ);
            }

            #endregion
        }
    }

    #endregion
#nullable restore
}
