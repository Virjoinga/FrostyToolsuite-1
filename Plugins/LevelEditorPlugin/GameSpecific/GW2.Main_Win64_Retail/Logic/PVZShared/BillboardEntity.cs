using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "BillboardEntityData")]
	public class BillboardEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Billboard";

		public BillboardEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

