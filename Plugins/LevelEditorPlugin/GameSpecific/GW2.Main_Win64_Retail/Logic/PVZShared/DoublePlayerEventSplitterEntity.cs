using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "DoublePlayerEventSplitterEntityData")]
	public class DoublePlayerEventSplitterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DoublePlayerEventSplitter";
		public override dynamic Realm => Data.Realm;

		public DoublePlayerEventSplitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

