using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BlueprintBundleStatusEntityData")]
	public class BlueprintBundleStatusEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "BlueprintBundleStatus";

		public BlueprintBundleStatusEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

