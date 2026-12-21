using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "TestPointEntityData")]
	public class TestPointEntity : SpatialEntity
	{
		public new dynamic Data => data;

		public TestPointEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

