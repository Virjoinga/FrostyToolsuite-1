using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SunDropEntityData")]
	public class SunDropEntity : PVZGrenadeEntity
	{
		public new dynamic Data => data;

		public SunDropEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

