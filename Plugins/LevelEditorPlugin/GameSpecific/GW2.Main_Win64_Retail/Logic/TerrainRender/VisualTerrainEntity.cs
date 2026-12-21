using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "VisualTerrainEntityData")]
	public class VisualTerrainEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VisualTerrain";

		public VisualTerrainEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

