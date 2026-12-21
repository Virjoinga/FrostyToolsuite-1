using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZStatQueryEntityData")]
	public class PVZStatQueryEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZStatQuery";

		public PVZStatQueryEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

