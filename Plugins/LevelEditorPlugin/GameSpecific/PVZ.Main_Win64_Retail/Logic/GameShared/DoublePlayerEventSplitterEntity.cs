using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DoublePlayerEventSplitterEntityData")]
	public class DoublePlayerEventSplitterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DoublePlayerEventSplitter";

		public DoublePlayerEventSplitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

