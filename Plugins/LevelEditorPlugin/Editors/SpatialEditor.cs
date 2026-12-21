using Frosty.Core;
using Frosty.Core.Controls;
using Frosty.Core.Windows;
using FrostySdk.Interfaces;
using LevelEditorPlugin.Controls;
using LevelEditorPlugin.Entities;
using LevelEditorPlugin.Layers;
using LevelEditorPlugin.Properties;
using LevelEditorPlugin.Screens;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows;

namespace LevelEditorPlugin.Editors
{
    public interface IEditorProvider
    {
        LevelEditorScreen Screen { get; }
        SceneLayer RootLayer { get; }

        void SelectLayer(Layers.SceneLayer newSelection);
        void SelectEntity(Entities.Entity newSelection);
        void CenterOnSelection();

        event EventHandler<SelectedEntityChangedEventArgs> SelectedEntityChanged;
        event EventHandler<SelectedLayerChangedEventArgs> SelectedLayerChanged;
    }

    public interface IWorldProvider
    {
        EntityWorld World { get; }
    }

    [TemplatePart(Name = "PART_ThumbnailBorder", Type = typeof(System.Windows.Shapes.Rectangle))]
    public class SpatialEditor : ToolbarAssetEditor, IEditorProvider
    {
        protected class LoadingStateInfo
        {
            public FrostyTaskWindow Task;
            public ILogger Logger;
        }
        protected static LoadingStateInfo currentLoadingState;

        public SceneLayer RootLayer => rootLayer;
        public SceneLayer SelectedLayer => selectedLayer;
        public LevelEditorScreen Screen => screen;
        public DockManager DockManager => dockManager;

        protected LevelEditorScreen screen;

        protected ReferenceObject editingWorld;
        protected SceneLayer rootLayer;
        protected EntityWorld world;

        protected Entities.Entity selectedEntity;
        protected SceneLayer selectedLayer;

        protected DockManager dockManager;

        protected System.Windows.Shapes.Rectangle thumbnailBorder;

        public event EventHandler<SelectedEntityChangedEventArgs> SelectedEntityChanged;
        public event EventHandler<SelectedLayerChangedEventArgs> SelectedLayerChanged;

        static SpatialEditor()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SpatialEditor), new FrameworkPropertyMetadata(typeof(SpatialEditor)));
        }

        public SpatialEditor(ILogger inLogger)
            : base(inLogger)
        {
            dockManager = new DockManager(this);

            Loaded += SpatialEditor_Loaded;
            Unloaded += SpatialEditor_Unloaded;
        }

        private void SpatialEditor_Unloaded(object sender, RoutedEventArgs e)
        {
            DockManager.HideFloatingWindows();
        }

        private void SpatialEditor_Loaded(object sender, RoutedEventArgs e)
        {
            DockManager.ShowFloatingWindows();
            screen.SetCamera();
        }

        public void SelectEntity(Entities.Entity newSelection)
        {
            if (newSelection != selectedEntity)
            {
                // Select the root world if nothing else is selected
                Entities.Entity tmpSelection = newSelection;
                if (tmpSelection == null)
                    tmpSelection = editingWorld;

                SelectedEntityChanged?.Invoke(this, new SelectedEntityChangedEventArgs(tmpSelection, selectedEntity));
                selectedEntity = newSelection;
            }

            screen.SelectEntity(selectedEntity);
        }

        public void ClearSelection()
        {
            selectedEntity = null;
            SelectedEntityChanged?.Invoke(this, new SelectedEntityChangedEventArgs(editingWorld, null));
        }

        public void CenterOnSelection()
        {
            screen.CenterOnSelection();
        }

        public void SelectLayer(SceneLayer newSelection)
        {
            if (newSelection != selectedLayer)
            {
                SceneLayer oldSelection = selectedLayer;
                selectedLayer = newSelection;

                SelectedLayerChanged?.Invoke(this, new SelectedLayerChangedEventArgs(newSelection, oldSelection));
            }
        }

        public void UpdateMeshMaterials(Entity entity)
        {
            screen.UpdateMeshMaterials(entity);
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            thumbnailBorder = GetTemplateChild("PART_ThumbnailBorder") as System.Windows.Shapes.Rectangle;
            PerformTemplateMagic();
        }

        public override void Closed()
        {
            DockManager.Shutdown();
            editingWorld.Destroy();

            base.Closed();
        }

        // @temp
        protected SceneLayer MakeFakeLayer()
        {
            string layerName = Path.GetFileName(editingWorld.Blueprint.Name);
            SceneLayer layer = new SceneLayer(editingWorld, layerName, new Vortice.Mathematics.Color4(0.0f, 0.5f, 0.0f, 1.0f));

            List<Entities.Entity> entities = (List<Entities.Entity>)editingWorld.GetType().GetField("entities", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(editingWorld);
            foreach (Entities.Entity entity in entities)
            {
                if (entity is ILayerEntity)
                {
                    ILayerEntity entityLayer = entity as ILayerEntity;
                    SceneLayer childLayer = entityLayer.GetLayer();
                    if (childLayer != null)
                        layer.ChildLayers.Add(childLayer);
                }
                else
                {
                    layer.AddEntity(entity);
                    entity.SetOwner(entity);
                }
            }

            return layer;
        }

        protected void ShowThumbnailSafeZone(bool show, FrostyViewport viewport)
        {
            thumbnailBorder.Visibility = (show) ? Visibility.Visible : Visibility.Collapsed;
            if (show)
            {
                double shortestSide = (viewport.ViewportHeight > viewport.ViewportWidth) ? viewport.ViewportWidth : viewport.ViewportHeight;
                thumbnailBorder.Width = shortestSide;
                thumbnailBorder.Height = shortestSide;
            }
        }

        protected void CaptureThumbnail(FrostyViewport viewport)
        {
            string thumbnailPath = $"{App.ProfileSettingsPath}/Thumbnails/{Asset.FileGuid}.png";
            FileInfo fi = new FileInfo(thumbnailPath);

            if (!Directory.Exists(fi.DirectoryName))
                Directory.CreateDirectory(fi.DirectoryName);

            double origWidth = viewport.ViewportWidth;
            double origHeight = viewport.ViewportHeight;

            viewport.SetPaused(true);
            Thread.Sleep(100);

            viewport.Width = 256;
            viewport.Height = 256;

            viewport.Measure(new Size(256, 256));
            viewport.Arrange(new Rect(0, 0, 256, 256));

            viewport.GetType().GetMethod("DisposeSizeDependentBuffers", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(viewport, null);
            viewport.GetType().GetMethod("CreateSizeDependentBuffers", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(viewport, null);

            screen.CaptureThumbnail(fi.FullName);

            viewport.Width = double.NaN;
            viewport.Height = double.NaN;

            viewport.Measure(new Size(origWidth, origHeight));
            viewport.Arrange(new Rect(0, 0, origWidth, origHeight));

            viewport.GetType().GetMethod("DisposeSizeDependentBuffers", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(viewport, null);
            viewport.GetType().GetMethod("CreateSizeDependentBuffers", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(viewport, null);
            viewport.SetPaused(false);

            App.Logger.Log("Thumbnail created");
        }

        public static void UpdateTask(string status = null, double? progress = null)
        {
            if (currentLoadingState != null)
            {
                currentLoadingState.Task.Update(status, progress);
            }
        }
    }
}
