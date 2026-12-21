using Frosty.Core;
using Frosty.Core.Screens;
using Frosty.Core.Viewport;
using Frosty.Core.Viewport.DXUT;
using Frosty.Core.Windows;
using FrostySdk;
using LevelEditorPlugin.Entities;
using LevelEditorPlugin.Library.Image;
using LevelEditorPlugin.Managers;
using LevelEditorPlugin.Render;
using LevelEditorPlugin.Render.Proxies;
using System.Numerics;
using Vortice.Mathematics;
using Frosty.Core.Extensions;
using LevelEditorPlugin.Library;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using D3D11 = Vortice.Direct3D11;
using Key = System.Windows.Input.Key;

namespace LevelEditorPlugin.Screens
{
    public delegate void RenderAction(RenderCreateState state);

    public class LevelEditorCamera : FirstPersonCamera
    {
        public float FOV => fov;
        public float AspectRatio => aspectRatio;

        public Matrix4x4 WorldMatrix
        {
            get
            {
                return Matrix4x4.CreateFromYawPitchRoll(-cameraYawAngle, cameraPitchAngle, 0) * Matrix4x4.CreateTranslation(cameraWorldMatrix.Translation * new Vector3(-1, 1, 1));
            }
        }

        public LevelEditorCamera()
        {
            rotationScaler = 0.015f;
            moveScaler = 10.0f;
        }
    }

    public class GizmoRenderProxy : MeshRenderBase
    {
        public Matrix4x4 Transform { get; set; }
        public float Scale { get; protected set; }

        private ObjRenderable renderData;

        private ShaderPermutation permutation;
        private D3D11.ID3D11Buffer pixelParameters;
        private List<D3D11.ID3D11ShaderResourceView> pixelTextures = new List<D3D11.ID3D11ShaderResourceView>();
        private Matrix4x4 originalTransform;

        private List<ShaderParameter> materialParameters = new List<ShaderParameter>();
        private List<ShaderParameter> materialTextures = new List<ShaderParameter>();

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
            },
            new GeometryDeclarationDesc.Element
            {
                Usage = VertexElementUsage.TexCoord0,
                Format = VertexElementFormat.Float2
            }
        });

        public GizmoRenderProxy(RenderCreateState state, ObjRenderable meshData)
        {
            renderData = meshData;
            Transform = Matrix4x4.Identity;
            originalTransform = Transform;

            CreateMaterial(state);
        }

        public override void Render(D3D11.ID3D11DeviceContext context, MeshRenderPath renderPath)
        {
            Matrix4x4 cameraTransform = Screens.LevelEditorScreen.EditorCamera.WorldMatrix;
            
            float distToCamera = (Transform.Translation - cameraTransform.Translation).Length();
            Scale = Math.Max(distToCamera / 5.0f, 0.125f);

            Transform = Matrix4x4.CreateScale(Scale) * Matrix4x4.CreateTranslation(Transform.Translation);

            if (renderPath == MeshRenderPath.Forward)
            {
                permutation.SetState(context, renderPath);
                context.PSSetShaderResources(1, pixelTextures.ToArray());
                context.PSSetConstantBuffer(2, pixelParameters);

                renderData.Render(context, renderPath);
            }
        }

        public virtual MeshRenderInstance GetInstance(float distToCamera)
        {
            return new MeshRenderInstance() { RenderMesh = this, Transform = Transform };
        }

        public void UpdateSelectIndex(RenderCreateState state, int newSelectIndex)
        {
            materialParameters.Clear();
            materialParameters.Add(new ShaderParameter("SelectIndex", ShaderParameterType.Float4, new[] { (float)newSelectIndex, 0, 0, 0 }));
            permutation.AssignParameters(state, materialParameters, materialTextures, ref pixelParameters, ref pixelTextures);
        }

        private void CreateMaterial(RenderCreateState state)
        {
            materialTextures.Add(new ShaderParameter("Texture", ShaderParameterType.Tex2d, $"Resources/Textures/TranslateGizmo.dds"));
            materialTextures.Add(new ShaderParameter("SelectMask", ShaderParameterType.Tex2d, $"Resources/Textures/TranslateGizmoSelected.dds"));

            permutation = state.ShaderLibrary.GetUserShader("GizmoShader", GeometryDecl);
            permutation.IsTwoSided = true;
            permutation.LoadShaders(state.Device);
            permutation.AssignParameters(state, materialParameters, materialTextures, ref pixelParameters, ref pixelTextures);
        }

        public void Dispose()
        {
            renderData.Dispose();
            permutation.Dispose();
            pixelParameters?.Dispose();
            pixelTextures.Clear();
        }
    }

    public class Gizmo
    {
        public bool IsMoving => moved;
        public bool IsVisible { get; set; }
        public Matrix4x4 Transform
        {
            get => renderProxy.Transform;
            set 
            {
                if (renderProxy.Transform != value)
                {
                    renderProxy.Transform = value;
                }
            }
        }
        public BoundingBox BoundingBox { get; protected set; }

        protected bool moved;

        protected ObjRenderable meshData;
        protected string meshFilename;

        protected GizmoRenderProxy renderProxy;

        public Gizmo()
        {
            IsVisible = false;
        }

        public void CreateRenderProxy(RenderCreateState state)
        {
            meshData = LoadedMeshManager.Instance.LoadMesh(state, meshFilename);
            renderProxy = new GizmoRenderProxy(state, meshData);
        }

        public MeshRenderInstance GetInstance()
        {
            return renderProxy.GetInstance(0.0f);
        }

        public virtual bool HitTest(Ray hitTestRay)
        {
            return IsVisible && MathCompat.RayIntersectsBox(hitTestRay, BoundingBox);
        }

        public virtual void Update(RenderCreateState state)
        {
        }

        public virtual bool MouseDown(int x, int y, Ray rayCast, MouseButton button)
        {
            return false;
        }

        public virtual bool MouseMove(int x, int y, Ray rayCast)
        {
            return true;
        }

        public virtual bool MouseUp(int x, int y, Ray rayCast, MouseButton button)
        {
            return false;
        }

        public void Dispose()
        {
            renderProxy.Dispose();
            LoadedMeshManager.Instance.UnloadMesh(meshData);
        }
    }

    public class TranslateGizmo : Gizmo
    {
        public bool IsMoving => moved;

        private BoundingBox[] axisBoundingBoxes = new BoundingBox[3]
        {
            new BoundingBox(Vector3.Zero, new Vector3(0.25f, 0.25f, 1.0f)),
            new BoundingBox(Vector3.Zero, new Vector3(0.25f, 1.0f, 0.25f)),
            new BoundingBox(Vector3.Zero, new Vector3(1.0f, 0.25f, 0.25f)),
        };
        private int selectedAxis = -1;
        private bool leftMouseDown;
        private bool moved;

        private float offset;

        public TranslateGizmo()
        {
            meshFilename = "TranslateGizmo";
        }

        public override void Update(RenderCreateState state)
        {
            if (!IsVisible)
                return;

            BoundingBox = MathCompat.BoundingBoxFromSphere(new BoundingSphere(Transform.Translation, renderProxy.Scale * 0.5f));

            float smallAxisAmount = 0.0625f * renderProxy.Scale;
            float largeAxisAmount = 0.5f * renderProxy.Scale;
            Vector3 translation = Transform.Translation;

            axisBoundingBoxes[0] = new BoundingBox(new Vector3(-smallAxisAmount + translation.X, -smallAxisAmount + translation.Y, translation.Z), new Vector3(smallAxisAmount + translation.X, smallAxisAmount + translation.Y, largeAxisAmount + translation.Z));
            axisBoundingBoxes[1] = new BoundingBox(new Vector3(-smallAxisAmount + translation.X, translation.Y, -smallAxisAmount + translation.Z), new Vector3(smallAxisAmount + translation.X, largeAxisAmount + translation.Y, smallAxisAmount + translation.Z));
            axisBoundingBoxes[2] = new BoundingBox(new Vector3(-largeAxisAmount + translation.X, -smallAxisAmount + translation.Y, -smallAxisAmount + translation.Z), new Vector3(translation.X, smallAxisAmount + translation.Y, smallAxisAmount + translation.Z));

            renderProxy.UpdateSelectIndex(state, selectedAxis);
        }

        public override bool HitTest(Ray hitTestRay)
        {
            if (leftMouseDown)
                return true;

            if (base.HitTest(hitTestRay))
            {
                selectedAxis = -1;
                if (MathCompat.RayIntersectsBox(hitTestRay, axisBoundingBoxes[0])) { selectedAxis = 0; }
                else if (MathCompat.RayIntersectsBox(hitTestRay, axisBoundingBoxes[1])) { selectedAxis = 1; }
                else if (MathCompat.RayIntersectsBox(hitTestRay, axisBoundingBoxes[2])) { selectedAxis = 2; }

                if (selectedAxis != -1)
                {
                    System.Windows.Input.Mouse.OverrideCursor = System.Windows.Input.Cursors.SizeAll;
                    return true;
                }
                else
                {
                    System.Windows.Input.Mouse.OverrideCursor = null;
                }
            }

            return false;
        }

        public override bool MouseDown(int x, int y, Ray rayCast, MouseButton button)
        {
            if (button == MouseButton.Left && selectedAxis != -1)
            {
                leftMouseDown = true;

                if (selectedAxis == 0)
                {
                    Vector3 outPosition;
                    Plane axisPlane = MathCompat.PlaneFromPointNormal(Transform.Translation, Vector3.UnitX);
                    MathCompat.RayIntersectsPlane(rayCast, axisPlane, out outPosition);
                    offset = Transform.Translation.Z - outPosition.Z;
                }
                else if (selectedAxis == 1)
                {
                    Vector3 outPosition;
                    Plane axisPlane = MathCompat.PlaneFromPointNormal(Transform.Translation, Vector3.UnitZ);
                    MathCompat.RayIntersectsPlane(rayCast, axisPlane, out outPosition);
                    offset = Transform.Translation.Y - outPosition.Y;
                }
                else if (selectedAxis == 2)
                {
                    Vector3 outPosition;
                    Plane axisPlane = MathCompat.PlaneFromPointNormal(Transform.Translation, Vector3.UnitY);
                    MathCompat.RayIntersectsPlane(rayCast, axisPlane, out outPosition);
                    offset = Transform.Translation.X - outPosition.X;
                }

                return true;
            }

            return false;
        }

        public override bool MouseMove(int x, int y, Ray rayCast)
        {
            if (leftMouseDown)
            {
                moved = true;
                if (selectedAxis == 0)
                {
                    Matrix4x4 m = Transform;

                    Vector3 outPosition;
                    Plane axisPlane = MathCompat.PlaneFromPointNormal(m.Translation, Vector3.UnitX);
                    MathCompat.RayIntersectsPlane(rayCast, axisPlane, out outPosition);

                    m.Translation = new Vector3(Transform.Translation.X, Transform.Translation.Y, outPosition.Z + offset);
                    Transform = m;
                }
                else if (selectedAxis == 1)
                {
                    Matrix4x4 m = Transform;

                    Vector3 outPosition;
                    Plane axisPlane = MathCompat.PlaneFromPointNormal(m.Translation, Vector3.UnitZ);
                    MathCompat.RayIntersectsPlane(rayCast, axisPlane, out outPosition);

                    m.Translation = new Vector3(Transform.Translation.X, outPosition.Y + offset, Transform.Translation.Z);
                    Transform = m;
                }
                else if (selectedAxis == 2)
                {
                    Matrix4x4 m = Transform;

                    Vector3 outPosition;
                    Plane axisPlane = MathCompat.PlaneFromPointNormal(m.Translation, Vector3.UnitY);
                    MathCompat.RayIntersectsPlane(rayCast, axisPlane, out outPosition);

                    m.Translation = new Vector3(outPosition.X + offset, Transform.Translation.Y, Transform.Translation.Z);
                    Transform = m;
                }

                return true;
            }

            return false;
        }

        public override bool MouseUp(int x, int y, Ray rayCast, MouseButton button)
        {
            if (leftMouseDown)
            {
                bool gizmoMoved = moved;

                moved = false;
                leftMouseDown = false;
                selectedAxis = -1;
                System.Windows.Input.Mouse.OverrideCursor = null;

                return gizmoMoved;
            }

            return false;
        }
    }

    public class SelectedEntityChangedEventArgs : EventArgs
    {
        public Entity Entity { get; private set; }

        public SelectedEntityChangedEventArgs(Entity entity)
        {
            Entity = entity;
        }
    }

    public class OnKeyUpEventArgs : EventArgs
    {
        public Key Key { get; private set; }
        public Entity Entity { get; private set; }

        public OnKeyUpEventArgs(Key key, Entity entity)
        {
            Key = key;
            Entity = entity;
        }
    }

    public class SelectedEntityAddedEventArgs : EventArgs
    {
        public Entity Entity { get; private set; }

        public SelectedEntityAddedEventArgs(Entity entity)
        {
            Entity = entity;
        }
    }

    public class LevelEditorScreen : DeferredRenderScreen2
    {
        public bool ShowTaskWindow { get; set; }
        public float CameraSpeedMultiplier { get; set; } = 1.5f;

        // @hack: so that entities have access to the camera. Primarily for sprites
        public static LevelEditorCamera EditorCamera { get; private set; }

        private List<MeshRenderInstance> sprites = new List<MeshRenderInstance>();

        private Queue<RenderAction> renderTasks = new Queue<RenderAction>();
        private List<RenderProxy> proxies = new List<RenderProxy>();
        private Entity currentEntity;

        private TranslateGizmo translateGizmo;

        private BindableDepthTexture gizmoDepthTexture;

        public event EventHandler<SelectedEntityChangedEventArgs> SelectedEntityChanged;
        public event EventHandler<SelectedEntityAddedEventArgs> EntityAdded;
        public event EventHandler EntityRemoved;

        public event EventHandler<OnKeyUpEventArgs> OnKeyUp;

        public LevelEditorScreen(bool groundVisibleByDefault = false)
        {
            GroundVisible = groundVisibleByDefault;
            translateGizmo = new TranslateGizmo();

            renderTasks.Enqueue(state => 
            {
                translateGizmo.CreateRenderProxy(state);
            });
        }

        public void AddEntity(Entity entity, bool selectEntity = false)
        {
            renderTasks.Enqueue((RenderCreateState state) =>
            {
                List<RenderProxy> newProxies = new List<RenderProxy>();
                entity.CreateRenderProxy(newProxies, state);
                proxies.AddRange(newProxies);

                if (selectEntity)
                    SelectEntity(entity);
            });

            EntityAdded?.Invoke(this, new SelectedEntityAddedEventArgs(entity));
        }

        public void RemoveEntity(Entity entity)
        {
            renderTasks.Enqueue((RenderCreateState state) =>
            {
                proxies.RemoveAll(proxy => proxy.OwnerEntity.Owner == entity);
            });

            EntityRemoved?.Invoke(this, EventArgs.Empty);
        }

        public override void Update(double timestep)
        {
            base.Update(timestep);

            if (camera.IsBeingDragged())
            {
                CameraSpeedMultiplier += 0.0005f;
            }
            else
            {
                CameraSpeedMultiplier = 1.5f;
            }

            camera.SetMoveScaler((float)Math.Pow(CameraSpeedMultiplier, 5));

            translateGizmo.Update(RenderCreateState);
            if (!translateGizmo.IsMoving)
            {
                if (selectedProxies.Count > 0 && selectedProxies[0].OwnerEntity.RequiresTransformUpdate)
                {
                    translateGizmo.Transform = Matrix4x4.CreateTranslation((selectedProxies[0].OwnerEntity.Owner as ISpatialEntity).GetTransform().Translation);
                }
            }

            foreach (RenderProxy proxy in proxies)
                proxy.Update(RenderCreateState);
        }

        public void CaptureThumbnail(string path)
        {
            Render();

            {
                D3D11.ID3D11Texture2D texture = Viewport.ColorBuffer;
                D3D11.Texture2DDescription description = texture.Description;

                D3D11.ID3D11Texture2D textureCopy = Viewport.Device.CreateTexture2D(new D3D11.Texture2DDescription
                {
                    Width = description.Width,
                    Height = description.Height,
                    MipLevels = 1,
                    ArraySize = 1,
                    Format = description.Format,
                    Usage = D3D11.ResourceUsage.Staging,
                    SampleDescription = new Vortice.DXGI.SampleDescription(1, 0),
                    BindFlags = D3D11.BindFlags.None,
                    CPUAccessFlags = D3D11.CpuAccessFlags.Read,
                    MiscFlags = D3D11.ResourceOptionFlags.None
                });
                Viewport.Context.CopyResource(textureCopy, texture);

                int width = (int)description.Width;
                int height = (int)description.Height;
                D3D11.MappedSubresource mapped = Viewport.Context.Map(textureCopy, 0, D3D11.MapMode.Read, D3D11.MapFlags.None);

                byte[] buffer = new byte[width * height * 4];
                for (int i = 0; i < height; i++)
                {
                    System.Runtime.InteropServices.Marshal.Copy(mapped.DataPointer + (nint)(i * mapped.RowPitch), buffer, i * width * 4, width * 4);
                }
                for (int i = 3; i < buffer.Length; i += 4)
                {
                    buffer[i] = 0xFF;
                }

                ImageUtils.SaveToPNG(width, height, buffer, new FileStream(path, FileMode.Create));

                Viewport.Context.Unmap(textureCopy, 0);
                textureCopy.Dispose();
            }
        }

        public override void Render()
        {
            if (renderTasks.Count > 0)
            {
                if (ShowTaskWindow)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        FrostyTaskWindow.Show("Preparing scene", "", (task) =>
                        {
                            ProcessRenderTasks();
                            ShowTaskWindow = false;
                        });
                    });
                }
                else
                {
                    ProcessRenderTasks();
                }
            }

            gizmoDepthTexture.Clear(Viewport.Context, true, true, 1.0f, 0);
            base.Render();
        }

        public override void CreateSizeDependentBuffers()
        {
            base.CreateSizeDependentBuffers();

            D3D11.Texture2DDescription description = new D3D11.Texture2DDescription
            {
                ArraySize = 1,
                Format = Vortice.DXGI.Format.R24G8_Typeless,
                Width = (uint)Viewport.ViewportWidth,
                Height = (uint)Viewport.ViewportHeight,
                MipLevels = 1,
                SampleDescription = new Vortice.DXGI.SampleDescription(1, 0),
                Usage = D3D11.ResourceUsage.Default
            };
            D3D11.DepthStencilViewDescription dsViewDesc = new D3D11.DepthStencilViewDescription
            {
                ViewDimension = D3D11.DepthStencilViewDimension.Texture2D,
                Format = Vortice.DXGI.Format.D24_UNorm_S8_UInt,
                Texture2D = new D3D11.Texture2DDepthStencilView() { MipSlice = 0 }
            };
            gizmoDepthTexture = new BindableDepthTexture(Viewport.Device, description, false, dsViewDesc);
        }

        public override void DisposeSizeDependentBuffers()
        {
            base.DisposeSizeDependentBuffers();
            gizmoDepthTexture.Dispose();
        }

        public override void DisposeBuffers()
        {
            base.DisposeBuffers();

            translateGizmo.Dispose();

            foreach (RenderProxy proxy in proxies)
                proxy.Dispose();

            proxies.Clear();
            selectedProxies.Clear();
        }

        public override void CreateBuffers()
        {
            if (camera == null)
            {
                camera = new LevelEditorCamera();
                camera.SetViewParams(new Vector3(0, 0, 0), new Vector3(0, 0, 1));

                SetCamera();
            }

            base.CreateBuffers();

            ShadowsEnabled = false;
            HBAOEnabled = false;
        }

        // @hack: so that entities have access to the camera. Primarily for sprites
        public void SetCamera()
        {
            EditorCamera = camera as LevelEditorCamera;
        }

        List<RenderProxy> selectedProxies = new List<RenderProxy>();

        public void ClearSelection()
        {
            translateGizmo.IsVisible = false;
            renderTasks.Enqueue((state) =>
            {
                foreach (RenderProxy proxy in selectedProxies)
                    proxy.SetSelected(state, false);
                selectedProxies.Clear();
            });
        }

        public void SelectEntity(Entity entity)
        {
            ClearSelection();

            IEnumerable<RenderProxy> foundProxies = proxies.Where(rp => rp.OwnerEntity.Owner == entity);
            if (foundProxies.Count() == 0)
                return;

            translateGizmo.Transform = Matrix4x4.CreateTranslation((entity as ISpatialEntity).GetTransform().Translation);
            translateGizmo.IsVisible = true;

            renderTasks.Enqueue((state) =>
            {
                selectedProxies.AddRange(foundProxies);
                foreach (RenderProxy proxy in selectedProxies)
                    proxy.SetSelected(state, true);
            });

            SelectedEntityChanged?.Invoke(this, new SelectedEntityChangedEventArgs(entity));
        }

        public void CenterOnSelection()
        {
            if (selectedProxies.Count == 0)
                return;

            BoundingBox totalBbox = new BoundingBox();
            int index = 0;

            foreach (RenderProxy proxy in selectedProxies)
            {
                if (index == 0) totalBbox = proxy.BoundingBox;
                else totalBbox = MathCompat.MergeBoundingBoxes(totalBbox, proxy.BoundingBox);
                index++;
            }

            Vector3 center = totalBbox.Min + (totalBbox.Max - totalBbox.Min) * 0.5f;
            Vector3 offset = center + new Vector3(0, Math.Abs(totalBbox.Max.Y - totalBbox.Min.Y) / 1.25f, (totalBbox.Max - totalBbox.Min).Length() * 0.9f);
            if ((offset - center).LengthSquared() < 1e-6f)
                offset = center + new Vector3(0, 1, 1);

            (camera as FirstPersonCamera).SetViewParams(offset * new Vector3(-1, 1, 1), center * new Vector3(-1, 1, 1));
        }

        public void UpdateMeshMaterials(Entity entity)
        {
            renderTasks.Enqueue((state) =>
            {
                var proxy = proxies.FirstOrDefault(p => p.OwnerEntity.Owner == entity);
                if (proxy == null)
                    return;

                proxy.UpdateMaterial(state);
            });
        }

        protected override void RenderMeshes(MeshRenderPath renderPath, List<MeshRenderInstance> meshList)
        {
            if (renderPath == MeshRenderPath.Selection && selectedProxies.Count > 0)
            {
                List<MeshRenderInstance> selected = selectedProxies.Select(p => p.GetInstance(p.CurrentDistanceToCamera)).ToList();

                base.RenderMeshes(renderPath, selected);
                return;
            }

            base.RenderMeshes(renderPath, meshList);
        }

        public override List<MeshRenderInstance> CollectMeshInstances()
        {
            LevelEditorCamera currentCamera = (LevelEditorCamera)camera;
            Matrix4x4 worldMatrix = currentCamera.WorldMatrix;

            CameraFrustum cameraFrustum = CameraFrustum.FromCamera(worldMatrix.Translation, worldMatrix.Backward, -worldMatrix.Up, currentCamera.FOV, currentCamera.GetNearClip(), currentCamera.GetFarClip(), currentCamera.AspectRatio);
            List<MeshRenderInstance> instancesInView = new List<MeshRenderInstance>();
            
            sprites.Clear();
            foreach (RenderProxy proxy in proxies)
            {
                float dist = (proxy.Transform.Translation - worldMatrix.Translation).Length();
                float width = cameraFrustum.GetWidthAtDepth(dist);
                float height = cameraFrustum.GetHeightAtDepth(dist);

                BoundingSphere bSphere = BoundingSphere.CreateFromBoundingBox(proxy.BoundingBox);
                float wratio =  (bSphere.Radius * 2) / width;
                float hratio = (bSphere.Radius * 2) / height;
                float screenSize = (wratio > hratio) ? wratio : hratio;

                if (proxy.ShouldRender(dist, screenSize))
                {
                    ContainmentType containmentType = cameraFrustum.Contains(proxy.BoundingBox);
                    if (containmentType == ContainmentType.Contains || containmentType == ContainmentType.Intersects)
                    {
                        proxy.CurrentDistanceToCamera = dist;

                        if (proxy is SpriteRenderProxy) sprites.Add(proxy.GetInstance(dist));
                        else instancesInView.Add(proxy.GetInstance(dist));
                    }
                }
            }

            return instancesInView;
        }

        protected List<MeshRenderInstance> GetSortedVisibleList()
        {
            LevelEditorCamera currentCamera = (LevelEditorCamera)camera;
            Matrix4x4 worldMatrix = currentCamera.WorldMatrix;

            CameraFrustum cameraFrustum = CameraFrustum.FromCamera(worldMatrix.Translation, worldMatrix.Backward, -worldMatrix.Up, currentCamera.FOV, currentCamera.GetNearClip(), currentCamera.GetFarClip(), currentCamera.AspectRatio);
            List<MeshRenderInstance> instancesInView = new List<MeshRenderInstance>();

            foreach (RenderProxy proxy in proxies)
            {
                float dist = (proxy.Transform.Translation - worldMatrix.Translation).Length();
                float width = cameraFrustum.GetWidthAtDepth(dist);
                float height = cameraFrustum.GetHeightAtDepth(dist);

                BoundingSphere bSphere = BoundingSphere.CreateFromBoundingBox(proxy.BoundingBox);
                float wratio = (bSphere.Radius * 2) / width;
                float hratio = (bSphere.Radius * 2) / height;
                float screenSize = (wratio > hratio) ? wratio : hratio;

                if (proxy.ShouldRender(dist, screenSize))
                {
                    ContainmentType containmentType = cameraFrustum.Contains(proxy.BoundingBox);
                    if (containmentType == ContainmentType.Contains || containmentType == ContainmentType.Intersects)
                    {
                        proxy.CurrentDistanceToCamera = dist;
                        instancesInView.Add(proxy.GetInstance(dist));
                    }
                }
            }

            instancesInView.Sort((a, b) =>
            {
                return (a.RenderMesh as RenderProxy).CurrentDistanceToCamera.CompareTo((b.RenderMesh as RenderProxy).CurrentDistanceToCamera);
            });

            return instancesInView;
        }

        private struct MouseButtonData
        {
            public int X;
            public int Y;
            public MouseButton Button;
            public bool MouseDown;
        }
        private MouseButtonData mouseButtonData;

        public override void KeyUp(int key)
        {
            base.KeyUp(key);

            if (selectedProxies.Count == 0)
                return;

            OnKeyUp?.Invoke(this, new OnKeyUpEventArgs((Key)key, selectedProxies[0].OwnerEntity));
        }

        public override void MouseDown(int x, int y, MouseButton button)
        {
            if (camera == null || Viewport == null)
                return;

            if (translateGizmo.MouseDown(x, y, GetHitTestRay(x, y), button))
            {
                return;
            }

            if (button == MouseButton.Left)
            {
                if (!mouseButtonData.MouseDown)
                {
                    mouseButtonData = new MouseButtonData() { X = x, Y = y, Button = button, MouseDown = true };
                }
            }

            base.MouseDown(x, y, button == MouseButton.Left ? MouseButton.None : button);
        }

        public override void MouseUp(int x, int y, MouseButton button)
        {
            if (camera == null || Viewport == null)
                return;

            if (translateGizmo.MouseUp(x, y, GetHitTestRay(x, y), button))
            {
                Vector3 scale;
                Vector3 translation;
                Quaternion rotation;

                Matrix4x4 entityTransform = (selectedProxies[0].OwnerEntity.Owner as ISpatialEntity).GetLocalTransform();
                Matrix4x4.Decompose(entityTransform, out scale, out rotation, out translation);

                Matrix4x4 m = Matrix4x4.CreateScale(scale) * Matrix4x4.CreateFromQuaternion(rotation) * Matrix4x4.CreateTranslation(translateGizmo.Transform.Translation);
                (selectedProxies[0].OwnerEntity.Owner as ISpatialEntity).SetTransform(m, suppressUpdate: false);

                foreach (RenderProxy proxy in selectedProxies)
                    proxy.OwnerEntity.RequiresTransformUpdate = true;

                return;
            }

            base.MouseUp(x, y, button);
            if (mouseButtonData.MouseDown)
            {
                if (x == mouseButtonData.X && y == mouseButtonData.Y && button == mouseButtonData.Button)
                {
                    Ray ray = GetHitTestRay(x, y);

                    List<MeshRenderInstance> visibleInstances = GetSortedVisibleList();
                    List<Tuple<MeshRenderInstance, float>> hits = new List<Tuple<MeshRenderInstance, float>>();

                    foreach (MeshRenderInstance instance in visibleInstances)
                    {
                        RenderProxy instProxy = instance.RenderMesh as RenderProxy;
                        BoundingBox bbox = instProxy.BoundingBox;

                        Vector3 outPosition;
                        if (MathCompat.RayIntersectsBox(ray, bbox, out outPosition))
                        {
                            if (instProxy.HitTest(ray, out outPosition))
                            {
                                hits.Add(new Tuple<MeshRenderInstance, float>(instance, (outPosition - (camera as LevelEditorCamera).WorldMatrix.Translation).Length()));
                            }
                        }
                    }

                    RenderProxy proxy = null;
                    RenderProxy prevSelection = selectedProxies.FirstOrDefault();

                    if (hits.Count > 0)
                    {
                        hits.Sort((a, b) => { return a.Item2.CompareTo(b.Item2); });
                        proxy = hits[0].Item1.RenderMesh as RenderProxy;
                    }

                    Entity entityToSelect = (proxy != null)
                            ? proxy.OwnerEntity.Owner
                            : null;

                    SelectedEntityChanged?.Invoke(this, new SelectedEntityChangedEventArgs(entityToSelect));
                }
            }

            mouseButtonData.MouseDown = false;
        }

        public override void MouseMove(int x, int y)
        {
            base.MouseMove(x, y);

            if (camera == null || Viewport == null)
                return;

            if (!translateGizmo.MouseMove(x, y, GetHitTestRay(x, y)))
            {
                Ray ray = GetHitTestRay(x, y);
                if (translateGizmo.HitTest(ray))
                {
                    // do something
                }
            }
            else
            {
                Vector3 scale;
                Vector3 translation;
                Quaternion rotation;

                Matrix4x4 entityTransform = (selectedProxies[0].OwnerEntity.Owner as ISpatialEntity).GetLocalTransform();
                Matrix4x4.Decompose(entityTransform, out scale, out rotation, out translation);

                Matrix4x4 m = Matrix4x4.CreateScale(scale) * Matrix4x4.CreateFromQuaternion(rotation) * Matrix4x4.CreateTranslation(translateGizmo.Transform.Translation);
                (selectedProxies[0].OwnerEntity.Owner as ISpatialEntity).SetTransform(m, suppressUpdate: true);

                foreach (RenderProxy proxy in selectedProxies)
                    proxy.OwnerEntity.RequiresTransformUpdate = true;
            }
        }

        protected override void PostProcessEditorComposite()
        {
            base.PostProcessEditorComposite();

            sprites.Sort((a, b) =>
            {
                SpriteRenderProxy spriteA = a.RenderMesh as SpriteRenderProxy;
                SpriteRenderProxy spriteB = b.RenderMesh as SpriteRenderProxy;

                return spriteB.CurrentDistanceToCamera.CompareTo(spriteA.CurrentDistanceToCamera);
            });

            D3D11.ID3D11DepthStencilView oldDsv;
            D3D11.ID3D11RenderTargetView[] rts = new D3D11.ID3D11RenderTargetView[6];
            Viewport.Context.OMGetRenderTargets(6, rts, out oldDsv);

            // Regular elements
            Viewport.Context.OMSetRenderTargets(rts, Viewport.DepthBufferDSV);
            Viewport.Context.OMSetDepthStencilState(D3DUtils.CreateDepthStencilState(true, D3D11.DepthWriteMask.Zero, depthComparison: D3D11.ComparisonFunction.LessEqual));
            Viewport.Context.OMSetBlendState(D3DUtils.CreateBlendState(D3DUtils.CreateBlendStateRenderTarget(alphaBlend: true)));

            Viewport.Context.VSSetConstantBuffer(0, viewConstants.Buffer);

            Viewport.Context.PSSetConstantBuffer(0, viewConstants.Buffer);
            Viewport.Context.PSSetShaderResource(0, normalBasisCubemapTexture.SRV);
            Viewport.Context.PSSetSampler(0, D3DUtils.CreateSamplerState(D3D11.TextureAddressMode.Clamp, filter: D3D11.Filter.MinMagMipPoint));

            RenderMeshes(MeshRenderPath.Forward, sprites);

            // Foreground elements
            Viewport.Context.OMSetRenderTargets(rts, gizmoDepthTexture.DSV);
            Viewport.Context.OMSetDepthStencilState(D3DUtils.CreateDepthStencilState(true, depthComparison: D3D11.ComparisonFunction.LessEqual));
            Viewport.Context.OMSetBlendState(D3DUtils.CreateBlendState(D3DUtils.CreateBlendStateRenderTarget()));

            List<MeshRenderInstance> instances = new List<MeshRenderInstance>();
            if (translateGizmo.IsVisible)
                instances.Add(translateGizmo.GetInstance());

            RenderMeshes(MeshRenderPath.Forward, instances);

            Viewport.Context.OMSetRenderTargets(rts, oldDsv);
        }

        protected override void PostProcessSelectionOutline()
        {
            Viewport.Context.OMSetRenderTargets(this.selectionOutlineTexture.RTV, null);
            Viewport.Context.OMSetDepthStencilState(D3DUtils.CreateDepthStencilState(false, D3D11.DepthWriteMask.All));
            Viewport.Context.OMSetBlendState(D3DUtils.CreateBlendState(D3DUtils.CreateBlendStateRenderTarget()));
            Viewport.Context.RSSetState(D3DUtils.CreateRasterizerState(D3D11.CullMode.None));
            Viewport.Context.IASetIndexBuffer(null, Vortice.DXGI.Format.Unknown, 0);
            Viewport.Context.IASetVertexBuffer(0, null, 0);
            Viewport.Context.IASetInputLayout(null);
            Viewport.Context.VSSetShader(vsFullscreenQuad);
            Viewport.Context.VSSetConstantBuffer(0, commonConstants.Buffer);
            Viewport.Context.PSSetShader(psSelectionOutline);
            Viewport.Context.PSSetShaderResources(0, new D3D11.ID3D11ShaderResourceView[]
            {
                finalColorTexture.SRV,
                selectionDepthTexture.SRV
            });
            Viewport.Context.PSSetSampler(0, D3DUtils.CreateSamplerState(D3D11.TextureAddressMode.Clamp));
            Viewport.Context.Draw(6, 0);
        }

        private Ray GetHitTestRay(int x, int y)
        {
            Matrix4x4 viewProj = camera.GetViewProjMatrix();
            Ray pickRay = MathCompat.GetPickRay(x, y, 0, 0, Viewport.ViewportWidth, Viewport.ViewportHeight, camera.GetNearClip(), camera.GetFarClip(), viewProj);

            Vector3 position = pickRay.Position * new Vector3(-1, 1, 1);
            Vector3 direction = MathCompat.SafeNormalize(position - (camera.GetEyePt() * new Vector3(-1, 1, 1)));

            return new Ray(position, direction);
        }

        private void ProcessRenderTasks()
        {
            while (renderTasks.Count > 0)
            {
                RenderAction action = renderTasks.Dequeue();
                action.Invoke(RenderCreateState);
            }
        }
    }
}
