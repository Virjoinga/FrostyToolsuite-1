using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZSaveSetValueEntityData")]
	public class PVZSaveSetValueEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSaveSetValue";

		public PVZSaveSetValueEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

