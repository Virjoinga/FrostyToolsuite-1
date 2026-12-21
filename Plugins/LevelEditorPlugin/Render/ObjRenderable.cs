using Frosty.Core.Viewport;
using FrostySdk;
using FrostySdk.IO;
using System.Numerics;
using Vortice.Mathematics;
using Vortice.Direct3D;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using D3D11 = Vortice.Direct3D11;

namespace LevelEditorPlugin.Render
{
    public class ObjRenderable
    {
        public BoundingBox Bounds { get; private set; }

        private D3D11.ID3D11Buffer indexBuffer;
        private Vortice.DXGI.Format indexBufferFormat = Vortice.DXGI.Format.R32_UInt;

        private D3D11.ID3D11Buffer vertexBuffer;
        private uint[] vertexStrides;
        private uint[] vertexOffsets;

        private int primitiveCount;
        private PrimitiveTopology primitiveType;
        private int vertexStride;

        public ObjRenderable(RenderCreateState state, string objName)
        {
            string relPath = $"Resources/Meshes/{objName}.bin";

            Stream fileStream = null;

            string fullPath = Path.Combine(Environment.CurrentDirectory, relPath);
            if (!File.Exists(fullPath))
            {
                var uri = new Uri($"pack://application:,,,/LevelEditorPlugin;component/Resources/Meshes/{objName}.bin", UriKind.Absolute);
                fileStream = Application.GetResourceStream(uri).Stream;
            }
            else
            {
                fileStream = new FileStream(relPath, FileMode.Open, FileAccess.Read);
            }

            using (NativeReader reader = new NativeReader(fileStream))
            {
                long vertexBufferSize = reader.ReadLong();
                vertexStride = reader.ReadInt();

                Vector3 minimum = new Vector3(
                    reader.ReadFloat(),
                    reader.ReadFloat(),
                    reader.ReadFloat()
                    );
                Vector3 maximum = new Vector3(
                    reader.ReadFloat(),
                    reader.ReadFloat(),
                    reader.ReadFloat()
                    );

                byte[] vertexBufferData = reader.ReadBytes((int)vertexBufferSize);
                byte[] indexBufferData = reader.ReadToEnd();

                Bounds = new BoundingBox(minimum, maximum);

                indexBuffer = state.Device.CreateBuffer(new ReadOnlySpan<byte>(indexBufferData), D3D11.BindFlags.IndexBuffer, D3D11.ResourceUsage.Default, D3D11.CpuAccessFlags.None, D3D11.ResourceOptionFlags.None, structureByteStride: 4);

                primitiveCount = (indexBufferData.Length / 4) / 3;
                primitiveType = PrimitiveTopology.TriangleList;

                vertexBuffer = state.Device.CreateBuffer(new ReadOnlySpan<byte>(vertexBufferData), D3D11.BindFlags.VertexBuffer, D3D11.ResourceUsage.Default, D3D11.CpuAccessFlags.None, D3D11.ResourceOptionFlags.None, structureByteStride: 0);
                vertexStrides = new uint[] { (uint)vertexStride };
                vertexOffsets = new uint[] { 0 };
            }
        }

        public void Dispose()
        {
            vertexBuffer.Dispose();
            indexBuffer.Dispose();
        }

        public void Render(D3D11.ID3D11DeviceContext context, MeshRenderPath path)
        {
            context.IASetIndexBuffer(indexBuffer, indexBufferFormat, 0);
            context.IASetPrimitiveTopology(primitiveType);
            context.IASetVertexBuffers(0, new[] { vertexBuffer }, vertexStrides, vertexOffsets);

            context.DrawIndexed((uint)(primitiveCount * 3), 0, 0);
        }
    }
}
