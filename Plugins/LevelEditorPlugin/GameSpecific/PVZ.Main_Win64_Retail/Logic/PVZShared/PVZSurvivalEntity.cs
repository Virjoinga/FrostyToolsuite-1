using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PVZSurvivalEntityData")]
	public class PVZSurvivalEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSurvival";

		public PVZSurvivalEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

