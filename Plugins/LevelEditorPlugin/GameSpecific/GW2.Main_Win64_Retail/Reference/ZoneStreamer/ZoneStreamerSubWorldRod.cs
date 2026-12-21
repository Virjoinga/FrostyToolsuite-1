using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ZoneStreamerSubWorldRod")]
	public class ZoneStreamerSubWorldRod : SubWorldReferenceObject
	{
		public new dynamic Data => data;

		public ZoneStreamerSubWorldRod(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

