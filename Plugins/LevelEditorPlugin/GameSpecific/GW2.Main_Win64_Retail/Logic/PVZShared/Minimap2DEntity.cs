using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "Minimap2DEntityData")]
	public class Minimap2DEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Minimap2D";

		public Minimap2DEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

