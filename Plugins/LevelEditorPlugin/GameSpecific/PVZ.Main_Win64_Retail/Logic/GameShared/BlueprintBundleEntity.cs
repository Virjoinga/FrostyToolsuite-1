using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "BlueprintBundleEntityData")]
	public class BlueprintBundleEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BlueprintBundle";

		public BlueprintBundleEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

