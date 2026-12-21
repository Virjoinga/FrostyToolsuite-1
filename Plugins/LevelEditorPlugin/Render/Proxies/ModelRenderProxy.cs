using LevelEditorPlugin.Library;
using Frosty.Core;
using Frosty.Core.Screens;
using Frosty.Core.Viewport;
using FrostySdk;
using LevelEditorPlugin.Entities;
using System.Numerics;
using Vortice.Mathematics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using D3D11 = Vortice.Direct3D11;

namespace LevelEditorPlugin.Render.Proxies
{
    public class ModelRenderProxy : RenderProxy
    {
        protected MeshRenderable renderData;
        protected int lodIndex;

        private ShaderPermutation permutation;
        private D3D11.ID3D11Buffer pixelParameters;
        private List<D3D11.ID3D11ShaderResourceView> pixelTextures = new List<D3D11.ID3D11ShaderResourceView>();
        private MeshMaterial material;

        private static GeometryDeclarationDesc GeometryDecl = GeometryDeclarationDesc.Create(new GeometryDeclarationDesc.Element[]
        {
            new GeometryDeclarationDesc.Element
            {
                Usage = VertexElementUsage.Pos,
                Format = VertexElementFormat.Float3
            },
            new GeometryDeclarationDesc.Element
            {
                Usage = VertexElementUsage.Normal,
                Format = VertexElementFormat.Float3
            }
        });

        public ModelRenderProxy(RenderCreateState state, ISpatialEntity owner, MeshRenderable meshData)
            : base(owner)
        {
            renderData = meshData;

            RecalculateBoundingBox();

            material = new MeshMaterial();
            material.VectorParameters.Add(
                EbxHelper.Create("VectorShaderParameter", o0 =>
                {
                    o0.ParameterName = "Color";
                    o0.ParameterType = EbxHelper.Enum("ShaderParameterType", "ShaderParameterType_Vec4");
                    o0.Value = EbxHelper.Create("Vec4", o1 =>
                    {
                        o1.x = OwnerEntity.Owner.Layer.LayerColor.R;
                        o1.y = OwnerEntity.Owner.Layer.LayerColor.G;
                        o1.z = OwnerEntity.Owner.Layer.LayerColor.B;
                        o1.w = 1.0f;
                    });
                }));

            permutation = state.ShaderLibrary.GetUserShader("LevelShader", GeometryDecl);
            permutation.IsTwoSided = true;
            permutation.LoadShaders(state.Device);
            permutation.AssignParameters(state, material, ref pixelParameters, ref pixelTextures);
        }

        public ModelRenderProxy(RenderCreateState state, MeshProxyEntity owner)
            : this(state, owner, owner.Mesh.MeshData)
        {
        }

        public ModelRenderProxy(RenderCreateState state, StaticModelEntity owner)
            : this(state, owner, owner.Mesh.MeshData)
        {
        }

#if MASS_EFFECT
        public ModelRenderProxy(RenderCreateState state, BangerEntity owner)
            : this(state, owner, owner.Mesh.MeshData)
        {
        }
#endif

        public ModelRenderProxy(RenderCreateState state, ClothEntity owner)
            : this(state, owner, owner.Mesh.MeshData)
        {
        }

        public ModelRenderProxy(RenderCreateState state, VegetationTreeEntity owner)
            : this(state, owner, owner.Mesh.MeshData)
        {
        }

        public override void Render(D3D11.ID3D11DeviceContext context, MeshRenderPath renderPath)
        {
            if (renderPath == MeshRenderPath.Deferred)
            {
                permutation.SetState(context, renderPath);
                context.PSSetShaderResources(1, pixelTextures.ToArray());
                context.PSSetConstantBuffer(2, pixelParameters);
            }

            renderData.GetLod(lodIndex).Render(context, renderPath); 
        }

        public override bool ShouldRender(float distToCamera, float screenSize)
        {
            return OwnerEntity.IsVisible && screenSize > renderData.CullScreenArea;
        }

        public override MeshRenderInstance GetInstance(float distToCamera)
        {
            lodIndex = 0;
            for (lodIndex = 0; lodIndex < 5; lodIndex++)
            {
                if (distToCamera < renderData.LodDistances[lodIndex])
                {
                    break;
                }
            }

            return new MeshRenderInstance() { RenderMesh = this, Transform = Transform };
        }

        public override void SetSelected(RenderCreateState state, bool newSelected)
        {
            foreach (var lod in renderData.LODs)
            {
                foreach (var section in lod.Sections)
                {
                    section.IsSelected = newSelected;
                }
            }
        }

        public override void RecalculateBoundingBox()
        {
            BoundingBox = BoundingBox.Transform(renderData.Bounds, Transform);
        }

        public override void UpdateMaterial(RenderCreateState state)
        {
            renderData.UpdateMaterials(state);
        }

        public override void Dispose()
        {
            renderData.Dispose();
            permutation.Dispose();
            pixelParameters.Dispose();
            pixelTextures.Clear();
        }
    }
}