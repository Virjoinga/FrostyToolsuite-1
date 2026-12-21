using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "FlareEntityData")]
	public class FlareEntity : GrenadeEntity
	{
		public new dynamic Data => data;

		public FlareEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

