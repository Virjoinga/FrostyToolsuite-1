using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DebugTextEntityData")]
	public class DebugTextEntity : SpatialEntity
	{
		public new dynamic Data => data;
		public override dynamic Realm => Data.Realm;

		public DebugTextEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

