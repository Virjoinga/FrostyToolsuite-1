using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BlueprintBundleCollectionEntityData")]
	public class BlueprintBundleCollectionEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BlueprintBundleCollection";

		public BlueprintBundleCollectionEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

