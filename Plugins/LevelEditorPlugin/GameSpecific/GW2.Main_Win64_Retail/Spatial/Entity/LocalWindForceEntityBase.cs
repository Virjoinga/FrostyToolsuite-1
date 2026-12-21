using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "LocalWindForceEntityBaseData")]
	public class LocalWindForceEntityBase : SpatialEntity
	{
		public new dynamic Data => data;

		public LocalWindForceEntityBase(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

