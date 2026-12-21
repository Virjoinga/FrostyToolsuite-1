using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZArtilleryStrikeGrenadeEntityData")]
	public class PVZArtilleryStrikeGrenadeEntity : GrenadeEntity
	{
		public new dynamic Data => data;

		public PVZArtilleryStrikeGrenadeEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

