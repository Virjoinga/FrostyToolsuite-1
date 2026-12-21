using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SyncedTransformEntityData")]
	public class SyncedTransformEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "SyncedTransform";

		public SyncedTransformEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

