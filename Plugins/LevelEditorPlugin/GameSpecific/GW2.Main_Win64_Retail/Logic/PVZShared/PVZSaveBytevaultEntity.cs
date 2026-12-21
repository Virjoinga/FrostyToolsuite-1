using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZSaveBytevaultEntityData")]
	public class PVZSaveBytevaultEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSaveBytevault";

		public PVZSaveBytevaultEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

