using LevelEditorPlugin.Library;
using LevelEditorPlugin.Editors;
using System.Collections.Generic;
using FrostySdk.Ebx;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "EffectEntityData")]
	public class EffectEntity : SpatialEntity, IComponentEntity
	{
		public new dynamic Data => data;
		public IEnumerable<Entity> Components => components;

		protected List<Entity> components = new List<Entity>();

		public EffectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}

		public void SpawnComponents()
		{
            foreach (PointerRef objPointer in Data.Components)
            {
                if (objPointer.Type == FrostySdk.IO.PointerRefType.External)
                {
                    // make sure the external asset is already loaded and add a ref to it
                    //additionalAssets.Add(LoadedAssetManager.Instance.LoadAsset<Assets.Asset>(objPointer.External.FileGuid));
                    System.Diagnostics.Debug.Assert(false);
                }

                dynamic objectData = LevelEditorPlugin.Editors.Utils.GetObjectAs(objPointer, "GameObjectData");
                Entity component = CreateEntity(objectData);

                if (component != null)
                {
                    components.Add(component);
                    if (component is Component)
                    {
                        Component gameComponent = component as Component;
                        gameComponent.SpawnComponents();
                    }
                }
            }
        }

        public override void Destroy()
        {
			foreach (Entity component in components)
			{
				component.Destroy();
			}
            base.Destroy();
        }
    }
}

