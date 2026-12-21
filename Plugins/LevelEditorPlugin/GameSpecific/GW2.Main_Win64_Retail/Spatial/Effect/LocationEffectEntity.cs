using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocationEffectEntityData")]
	public class LocationEffectEntity : ChildEffectEntity
	{
		public new dynamic Data => data;

		public LocationEffectEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

